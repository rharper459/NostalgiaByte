using Microsoft.Extensions.DependencyInjection;

namespace NostalgiaByte.Api.Authorization;

public static class GameConsoleAuthorization
{
    public const string PermissionClaim = "permission";

    public const string ReadPolicy = "gameconsole.read";
    public const string CreatePolicy = "gameconsole.create";
    public const string UpdatePolicy = "gameconsole.update";
    public const string DeletePolicy = "gameconsole.delete";

    public static IServiceCollection AddGameConsoleAuthorization(this IServiceCollection services)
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