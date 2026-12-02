using Microsoft.Extensions.DependencyInjection;

namespace NostalgiaByte.Api.Authorization;

public static class ManufacturerLocationAuthorization
{
    public const string PermissionClaim = "permission";

    public const string ReadPolicy = "manufacturerlocation.read";
    public const string CreatePolicy = "manufacturerlocation.create";
    public const string UpdatePolicy = "manufacturerlocation.update";
    public const string DeletePolicy = "manufacturerlocation.delete";

    public static IServiceCollection AddManufacturerLocationAuthorization(this IServiceCollection services)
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