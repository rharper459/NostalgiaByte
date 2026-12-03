using Microsoft.Extensions.DependencyInjection;

namespace NostalgiaByte.Api.Authorization;

public static class PermissionAuthorizationExtensions
{
    public const string PermissionClaim = "permission";

    public static IServiceCollection AddPermissionPolicies(
        this IServiceCollection services,
        params string[] policies)
    {
        services.AddAuthorization(options =>
        {
            foreach (var policyName in policies)
            {
                options.AddPolicy(policyName, policy =>
                    policy.RequireClaim(PermissionClaim, policyName));
            }
        });

        return services;
    }
}
