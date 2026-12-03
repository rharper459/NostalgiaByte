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

public sealed class ApiErrorPipelineTests : IAsyncLifetime
{
    private WebApplication app = null!;
    private HttpClient client = null!;

    [Fact]
    public async Task Get_WhenDomainValidationFails_ReturnsFieldError()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var path = "/validation";

        // Act: Invokes the method under test with the arranged parameters.
        var response = await client.GetAsync(path);

        // Assert: Verifies that the action of the method under test behaves as expected.
        var problem = await ReadProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.Equal("Name is required.", problem.GetProperty("errors").GetProperty("Name")[0].GetString());
    }

    [Fact]
    public async Task Get_WhenConsoleNameConflicts_ReturnsFieldConflict()
    {
        // Act
        var response = await client.GetAsync("/conflict");

        // Assert
        var problem = await ReadProblemAsync(response, HttpStatusCode.Conflict);
        Assert.Equal("console_name_exists", problem.GetProperty("code").GetString());
        Assert.Equal("An active console with this name already exists.", problem.GetProperty("errors").GetProperty("Name")[0].GetString());
    }

    [Theory]
    [InlineData("/primary-conflict")]
    [InlineData("/primary-race")]
    public async Task Get_WhenPrimaryLocationConflicts_ReturnsSameFieldConflict(string path)
    {
        // Act
        var response = await client.GetAsync(path);

        // Assert
        var problem = await ReadProblemAsync(response, HttpStatusCode.Conflict);
        Assert.Equal("primary_location_exists", problem.GetProperty("code").GetString());
        var errors = problem.GetProperty("errors");
        Assert.Single(errors.EnumerateObject());
        Assert.Equal("This manufacturer already has a current primary location.", Assert.Single(errors.GetProperty("IsPrimary").EnumerateArray()).GetString());
    }

    [Fact]
    public async Task Get_WhenResourceIsMissing_ReturnsNotFoundProblem()
    {
        // Act
        var response = await client.GetAsync("/missing");

        // Assert
        await ReadProblemAsync(response, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Get_WhenExceptionIsUnexpected_DoesNotExposeDetails()
    {
        // Act
        var response = await client.GetAsync("/unexpected");

        // Assert
        var problem = await ReadProblemAsync(response, HttpStatusCode.InternalServerError);
        Assert.DoesNotContain("private", problem.ToString());
        Assert.True(problem.TryGetProperty("traceId", out _));
    }

    [Theory]
    [InlineData("/unauthorized", HttpStatusCode.Unauthorized)]
    [InlineData("/forbidden", HttpStatusCode.Forbidden)]
    public async Task Get_WhenAccessIsDenied_ReturnsProblemDetails(string path, HttpStatusCode status)
    {
        // Act
        var response = await client.GetAsync(path);

        // Assert
        await ReadProblemAsync(response, status);
    }

    [Fact]
    public async Task Post_WithoutAntiforgeryToken_ReturnsBadRequest()
    {
        // Act
        var response = await client.PostAsync("/write", null);

        // Assert
        var problem = await ReadProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.Equal("antiforgery_invalid", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Post_WithAntiforgeryToken_AllowsWrite()
    {
        // Arrange
        await AddAntiforgeryTokenAsync();

        // Act
        var response = await client.PostAsync("/write", null);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Post_WithInvalidModel_ReturnsFieldError()
    {
        // Arrange
        await AddAntiforgeryTokenAsync();
        var request = new { name = "" };

        // Act
        var response = await client.PostAsJsonAsync("/model-validation", request);

        // Assert
        var problem = await ReadProblemAsync(response, HttpStatusCode.BadRequest);
        Assert.True(problem.GetProperty("errors").TryGetProperty("Name", out _));
    }

    public async Task InitializeAsync()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<ApiExceptionHandler>();
        builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");
        builder.Services.AddControllers().AddApplicationPart(typeof(ModelValidationProbeController).Assembly);
        app = builder.Build();
        app.UseApiErrorHandling();
        app.UseApiAntiforgery();
        app.MapGet("/validation", () => Fail(new DomainValidationException("Name", "Name is required.")));
        app.MapGet("/conflict", () => Fail(new ResourceConflictException("console_name_exists", "Name", "An active console with this name already exists.")));
        app.MapGet("/primary-conflict", () => Fail(new ResourceConflictException("primary_location_exists", "IsPrimary", "This manufacturer already has a current primary location.")));
        app.MapGet("/primary-race", () => Fail(new ResourceConflictException("primary_location_exists", "IsPrimary", "This manufacturer already has a current primary location.")));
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
        client = new HttpClient { BaseAddress = new Uri(address) };
    }

    public async Task DisposeAsync()
    {
        client?.Dispose();
        if (app is not null)
            await app.DisposeAsync();
    }

    private async Task AddAntiforgeryTokenAsync()
    {
        var token = await client.GetFromJsonAsync<JsonElement>("/csrf");
        client.DefaultRequestHeaders.Add("X-CSRF-TOKEN", token.GetProperty("token").GetString());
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