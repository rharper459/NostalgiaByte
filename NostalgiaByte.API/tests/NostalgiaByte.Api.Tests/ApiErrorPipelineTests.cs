using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using NostalgiaByte.Api.Exceptions;
using NostalgiaByte.Application.Exceptions;
using NostalgiaByte.DAL.Repositories;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Api.Tests;

public sealed class ApiErrorPipelineTests
{
    [Fact]
    public async Task Requests_ReturnConsistentProblemDetails()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<ApiExceptionHandler>();
        builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");
        builder.Services.AddControllers().AddApplicationPart(typeof(ModelValidationProbeController).Assembly);
        await using var app = builder.Build();
        app.UseApiErrorHandling();
        app.UseApiAntiforgery();
        app.MapGet("/validation", () => Fail(new DomainValidationException("Name", "Name is required.")));
        app.MapGet("/conflict", () => Fail(new PersistenceConflictException(PersistenceConflict.ConsoleName, new Exception("private"))));
        app.MapGet("/primary-conflict", () => Fail(new ResourceConflictException("primary_location_exists", "IsPrimary", "This manufacturer already has a current primary location.")));
        app.MapGet("/primary-race", () => Fail(new PersistenceConflictException(PersistenceConflict.PrimaryLocation, new Exception("private"))));
        app.MapGet("/missing", () => Fail(new ResourceNotFoundException("Record not found.")));
        app.MapGet("/unexpected", () => Fail(new InvalidOperationException("private")));
        app.MapGet("/unauthorized", () => Results.Unauthorized());
        app.MapGet("/forbidden", () => Results.StatusCode(StatusCodes.Status403Forbidden));
        app.MapGet("/csrf", (HttpContext context, IAntiforgery antiforgery) =>
            Results.Ok(new { token = antiforgery.GetAndStoreTokens(context).RequestToken }));
        app.MapPost("/write", () => Results.NoContent());
        app.MapControllers();
        await app.StartAsync();

        var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        using var client = new HttpClient { BaseAddress = new Uri(address) };
        var validation = await ReadProblemAsync(await client.GetAsync("/validation"), HttpStatusCode.BadRequest);
        Assert.Equal("Name is required.", validation.GetProperty("errors").GetProperty("Name")[0].GetString());
        var conflict = await ReadProblemAsync(await client.GetAsync("/conflict"), HttpStatusCode.Conflict);
        Assert.Equal("console_name_exists", conflict.GetProperty("code").GetString());
        Assert.Equal("An active console with this name already exists.", conflict.GetProperty("errors").GetProperty("Name")[0].GetString());
        var primary = await ReadProblemAsync(await client.GetAsync("/primary-conflict"), HttpStatusCode.Conflict);
        var primaryRace = await ReadProblemAsync(await client.GetAsync("/primary-race"), HttpStatusCode.Conflict);
        Assert.Equal(primary.GetProperty("code").GetString(), primaryRace.GetProperty("code").GetString());
        Assert.Equal(primary.GetProperty("errors").ToString(), primaryRace.GetProperty("errors").ToString());
        await ReadProblemAsync(await client.GetAsync("/missing"), HttpStatusCode.NotFound);
        var unexpected = await ReadProblemAsync(await client.GetAsync("/unexpected"), HttpStatusCode.InternalServerError);
        Assert.DoesNotContain("private", unexpected.ToString());
        Assert.True(unexpected.TryGetProperty("traceId", out _));
        await ReadProblemAsync(await client.GetAsync("/unauthorized"), HttpStatusCode.Unauthorized);
        await ReadProblemAsync(await client.GetAsync("/forbidden"), HttpStatusCode.Forbidden);
        var antiforgery = await ReadProblemAsync(await client.PostAsync("/write", null), HttpStatusCode.BadRequest);
        Assert.Equal("antiforgery_invalid", antiforgery.GetProperty("code").GetString());
        var token = await client.GetFromJsonAsync<JsonElement>("/csrf");
        client.DefaultRequestHeaders.Add("X-CSRF-TOKEN", token.GetProperty("token").GetString());
        var modelValidation = await ReadProblemAsync(await client.PostAsJsonAsync("/model-validation", new { name = "" }), HttpStatusCode.BadRequest);
        Assert.True(modelValidation.GetProperty("errors").TryGetProperty("Name", out _));
    }

    private static IResult Fail(Exception exception) => throw exception;

    private static async Task<JsonElement> ReadProblemAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }
}

[ApiController]
[Route("model-validation")]
public sealed class ModelValidationProbeController : ControllerBase
{
    [HttpPost]
    public IActionResult Create(ModelValidationProbe request) => NoContent();
}

public sealed class ModelValidationProbe
{
    [Required]
    public string Name { get; init; } = string.Empty;
}