using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NostalgiaByte.Application.Exceptions;
using NostalgiaByte.DAL.Repositories;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Api.Exceptions;

internal sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger, IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        if (context.RequestAborted.IsCancellationRequested || context.Response.HasStarted)
            return false;

        ProblemDetails problem;
        if (exception is DomainValidationException validation)
        {
            problem = new ValidationProblemDetails(new Dictionary<string, string[]> { [validation.Field] = [validation.Message] })
            {
                Status = StatusCodes.Status400BadRequest,
                Detail = validation.Message
            };
        }
        else if (exception is ResourceNotFoundException notFound)
        {
            problem = new ProblemDetails { Status = StatusCodes.Status404NotFound, Title = "Record not found", Detail = notFound.Message };
        }
        else if (exception is ManufacturerDeletionConflictException conflict)
        {
            problem = new ProblemDetails { Status = StatusCodes.Status409Conflict, Title = "Manufacturer has active consoles", Detail = conflict.Message };
            problem.Extensions["code"] = "manufacturer_has_active_consoles";
        }
        else if (exception is ResourceConflictException resourceConflict)
        {
            problem = CreateConflict(resourceConflict.Code, resourceConflict.Field, resourceConflict.Message);
        }
        else if (exception is PersistenceConflictException persistenceConflict && TryGetConflict(persistenceConflict.Conflict, out var code, out var field, out var message))
        {
            problem = CreateConflict(code, field, message);
        }
        else
        {
            logger.LogError(exception, "Unhandled request error. Trace ID: {TraceId}", context.TraceIdentifier);
            problem = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred."
            };
        }

        problem.Extensions["traceId"] = context.TraceIdentifier;
        context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        if (await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = problem
        }))
            return true;

        if (problem is ValidationProblemDetails validationProblem)
            await context.Response.WriteAsJsonAsync(validationProblem, options: null, contentType: "application/problem+json", cancellationToken: cancellationToken);
        else
            await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken: cancellationToken);
        return true;
    }

    private static ValidationProblemDetails CreateConflict(string code, string field, string message)
    {
        var problem = new ValidationProblemDetails(new Dictionary<string, string[]> { [field] = [message] })
        {
            Status = StatusCodes.Status409Conflict,
            Title = "The request conflicts with an existing record.",
            Detail = message
        };
        problem.Extensions["code"] = code;
        return problem;
    }

    private static bool TryGetConflict(PersistenceConflict conflict, out string code, out string field, out string message)
    {
        (code, field, message) = conflict switch
        {
            PersistenceConflict.ConsoleName => ("console_name_exists", "Name", "An active console with this name already exists."),
            PersistenceConflict.ManufacturerName => ("manufacturer_name_exists", "Name", "A manufacturer with this name already exists."),
            PersistenceConflict.PrimaryLocation => ("primary_location_exists", "IsPrimary", "This manufacturer already has a current primary location."),
            _ => ("", "", "")
        };
        return code.Length > 0;
    }
}