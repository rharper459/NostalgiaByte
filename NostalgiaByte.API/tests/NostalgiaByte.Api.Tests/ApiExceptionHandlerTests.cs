using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NostalgiaByte.Api.Exceptions;
using NostalgiaByte.Application.Exceptions;
using NostalgiaByte.DAL.Repositories;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Api.Tests;

public sealed class ApiExceptionHandlerTests
{
    [Theory]
    [InlineData(PersistenceConflict.ConsoleName, "console_name_exists", "Name")]
    [InlineData(PersistenceConflict.ManufacturerName, "manufacturer_name_exists", "Name")]
    [InlineData(PersistenceConflict.PrimaryLocation, "primary_location_exists", "IsPrimary")]
    public async Task Handle_KnownPersistenceConflict_ReturnsFieldConflict(PersistenceConflict conflict, string code, string field)
    {
        var (context, handler, captured) = CreateHandler();

        var handled = await handler.TryHandleAsync(context, new PersistenceConflictException(conflict, new Exception("database details")), default);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status409Conflict, context.Response.StatusCode);
        var problem = Assert.IsType<ValidationProblemDetails>(captured());
        Assert.Equal(code, problem.Extensions["code"]);
        Assert.Contains(field, problem.Errors.Keys);
        Assert.DoesNotContain("database details", problem.Detail);
    }

    [Fact]
    public async Task Handle_ValidationError_ReturnsFieldDetails()
    {
        var (context, handler, captured) = CreateHandler();

        await handler.TryHandleAsync(context, new DomainValidationException("Name", "Name is required."), default);

        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.Equal("Name is required.", Assert.IsType<ValidationProblemDetails>(captured()).Errors["Name"][0]);
    }

    [Fact]
    public async Task Handle_MissingRecord_ReturnsNotFound()
    {
        var (context, handler, captured) = CreateHandler();

        await handler.TryHandleAsync(context, new ResourceNotFoundException("Record not found."), default);

        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
        Assert.Equal("Record not found.", captured().Detail);
    }

    [Fact]
    public async Task Handle_UnexpectedError_DoesNotExposeExceptionDetails()
    {
        var (context, handler, captured) = CreateHandler();

        await handler.TryHandleAsync(context, new KeyNotFoundException("private details"), default);

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.Null(captured().Detail);
        Assert.Equal(context.TraceIdentifier, captured().Extensions["traceId"]);
    }

    [Fact]
    public async Task Handle_UnsupportedAcceptHeader_WritesValidationProblemFallback()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var service = new Mock<IProblemDetailsService>();
        service.Setup(writer => writer.TryWriteAsync(It.IsAny<ProblemDetailsContext>()))
            .Returns(new ValueTask<bool>(false));
        var handler = new ApiExceptionHandler(NullLogger<ApiExceptionHandler>.Instance, service.Object);

        Assert.True(await handler.TryHandleAsync(context, new DomainValidationException("Name", "Name is required."), default));

        context.Response.Body.Position = 0;
        using var document = await JsonDocument.ParseAsync(context.Response.Body);
        Assert.Equal("application/problem+json", context.Response.ContentType);
        Assert.Equal("Name is required.", document.RootElement.GetProperty("errors").GetProperty("Name")[0].GetString());
    }

    private static (DefaultHttpContext Context, ApiExceptionHandler Handler, Func<ProblemDetails> Captured) CreateHandler()
    {
        var context = new DefaultHttpContext();
        ProblemDetails? captured = null;
        var service = new Mock<IProblemDetailsService>();
        service.Setup(writer => writer.TryWriteAsync(It.IsAny<ProblemDetailsContext>()))
            .Callback<ProblemDetailsContext>(value => captured = value.ProblemDetails)
            .Returns(new ValueTask<bool>(true));
        return (context, new ApiExceptionHandler(NullLogger<ApiExceptionHandler>.Instance, service.Object), () => captured!);
    }
}