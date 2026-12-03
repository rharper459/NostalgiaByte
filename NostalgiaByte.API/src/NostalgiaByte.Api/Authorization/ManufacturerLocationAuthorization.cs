using Microsoft.Extensions.DependencyInjection;

namespace NostalgiaByte.Api.Authorization;

public static class ManufacturerLocationAuthorization
{
    public const string PermissionClaim = PermissionAuthorizationExtensions.PermissionClaim;

    public const string ReadPolicy = "manufacturerlocation.read";
    public const string CreatePolicy = "manufacturerlocation.create";
    public const string UpdatePolicy = "manufacturerlocation.update";
    public const string DeletePolicy = "manufacturerlocation.delete";

    public static IServiceCollection AddManufacturerLocationAuthorization(this IServiceCollection services) =>
        services.AddPermissionPolicies(ReadPolicy, CreatePolicy, UpdatePolicy, DeletePolicy);
}