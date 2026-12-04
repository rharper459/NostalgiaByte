using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NostalgiaByte.Application;
using NostalgiaByte.Application.Services;
using NostalgiaByte.DAL;

namespace NostalgiaByte.Api.Tests;

public sealed class ApplicationCompositionTests
{
    [Fact]
    public void CatalogServices_ResolveWithDataAccess()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:SqlServer"] = "Server=localhost;Database=ModelOnly;Integrated Security=true;TrustServerCertificate=true"
        }).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataAccess(configuration);
        services.AddApplication();

        // Act: Invokes the method under test with the arranged parameters.
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        using var scope = provider.CreateScope();

        // Assert: Verifies that the action of the method under test behaves as expected.
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IGameConsoleService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IManufacturerService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IManufacturerLocationService>());
    }

    [Fact]
    public void ApplicationAssembly_DoesNotReferenceApiOrDataAccess()
    {
        // Act
        var references = typeof(IGameConsoleService).Assembly.GetReferencedAssemblies().Select(reference => reference.Name);

        // Assert
        Assert.DoesNotContain("NostalgiaByte.Api", references);
        Assert.DoesNotContain("NostalgiaByte.DAL", references);
    }
}