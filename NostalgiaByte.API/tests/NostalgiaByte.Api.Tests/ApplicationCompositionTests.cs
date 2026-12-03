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
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:SqlServer"] = "Server=localhost;Database=ModelOnly;Integrated Security=true;TrustServerCertificate=true"
        }).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataAccess(configuration);
        services.AddApplication();
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        using var scope = provider.CreateScope();

        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IGameConsoleService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IManufacturerService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IManufacturerLocationService>());
    }

    [Fact]
    public void ApplicationAssembly_DoesNotReferenceApiOrDataAccess()
    {
        var references = typeof(IGameConsoleService).Assembly.GetReferencedAssemblies().Select(reference => reference.Name);

        Assert.DoesNotContain("NostalgiaByte.Api", references);
        Assert.DoesNotContain("NostalgiaByte.DAL", references);
    }
}