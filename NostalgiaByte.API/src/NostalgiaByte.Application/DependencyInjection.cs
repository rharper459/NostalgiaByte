using Microsoft.Extensions.DependencyInjection;
using NostalgiaByte.Application.Services;

namespace NostalgiaByte.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IGameConsoleService, GameConsoleService>();
        services.AddScoped<IManufacturerService, ManufacturerService>();
        services.AddScoped<IManufacturerLocationService, ManufacturerLocationService>();
        return services;
    }
}