using Microsoft.Extensions.DependencyInjection;

namespace NostalgiaByte.Api.Authorization;

public static class GameConsoleAuthorization
{
    public const string PermissionClaim = PermissionAuthorizationExtensions.PermissionClaim;

    public const string ReadPolicy = "gameconsole.read";
    public const string CreatePolicy = "gameconsole.create";
    public const string UpdatePolicy = "gameconsole.update";
    public const string DeletePolicy = "gameconsole.delete";

    public static IServiceCollection AddGameConsoleAuthorization(this IServiceCollection services) =>
        services.AddPermissionPolicies(ReadPolicy, CreatePolicy, UpdatePolicy, DeletePolicy);
}