using Microsoft.Extensions.DependencyInjection;

namespace NostalgiaByte.Api.Authorization;

public static class ManufacturerAuthorization
{
    public const string PermissionClaim = "permission";

    public const string ReadPolicy = "manufacturer.read";
    public const string CreatePolicy = "manufacturer.create";
    public const string UpdatePolicy = "manufacturer.update";
    public const string DeletePolicy = "manufacturer.delete";

    public static IServiceCollection AddManufacturerAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(ReadPolicy, policy =>
                policy.RequireClaim(PermissionClaim, ReadPolicy));
            options.AddPolicy(CreatePolicy, policy =>
                policy.RequireClaim(PermissionClaim, CreatePolicy));
            options.AddPolicy(UpdatePolicy, policy =>
                policy.RequireClaim(PermissionClaim, UpdatePolicy));
            options.AddPolicy(DeletePolicy, policy =>
                policy.RequireClaim(PermissionClaim, DeletePolicy));
        });

        return services;
    }
}