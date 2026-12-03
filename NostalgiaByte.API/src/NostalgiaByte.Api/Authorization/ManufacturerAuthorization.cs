using Microsoft.Extensions.DependencyInjection;

namespace NostalgiaByte.Api.Authorization;

public static class ManufacturerAuthorization
{
    public const string PermissionClaim = PermissionAuthorizationExtensions.PermissionClaim;

    public const string ReadPolicy = "manufacturer.read";
    public const string CreatePolicy = "manufacturer.create";
    public const string UpdatePolicy = "manufacturer.update";
    public const string DeletePolicy = "manufacturer.delete";

    public static IServiceCollection AddManufacturerAuthorization(this IServiceCollection services) =>
        services.AddPermissionPolicies(ReadPolicy, CreatePolicy, UpdatePolicy, DeletePolicy);
}