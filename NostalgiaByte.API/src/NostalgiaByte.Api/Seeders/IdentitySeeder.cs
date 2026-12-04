using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using NostalgiaByte.Api.Authorization;

namespace NostalgiaByte.Api.Seeders;

public sealed class IdentitySeeder(RoleManager<IdentityRole> roleManager)
{
    public const string EditorRole = "Editor";
    public const string ReaderRole = "Reader";

    public async Task SeedRolesAsync()
    {
        foreach (var roleName in new[] { EditorRole, ReaderRole })
        {
            if (!await roleManager.RoleExistsAsync(roleName))
                EnsureSuccess(await roleManager.CreateAsync(new IdentityRole(roleName)));
        }

        var editor = await roleManager.FindByNameAsync(EditorRole)
            ?? throw new InvalidOperationException("Editor role not found.");
        var existingClaims = await roleManager.GetClaimsAsync(editor);
        string[] permissions =
        [
            GameConsoleAuthorization.CreatePolicy, GameConsoleAuthorization.UpdatePolicy, GameConsoleAuthorization.DeletePolicy,
            ManufacturerAuthorization.CreatePolicy, ManufacturerAuthorization.UpdatePolicy, ManufacturerAuthorization.DeletePolicy,
            ManufacturerLocationAuthorization.CreatePolicy, ManufacturerLocationAuthorization.UpdatePolicy, ManufacturerLocationAuthorization.DeletePolicy
        ];

        foreach (var permission in permissions)
        {
            if (!existingClaims.Any(claim => claim.Type == "permission" && claim.Value == permission))
                EnsureSuccess(await roleManager.AddClaimAsync(editor, new Claim("permission", permission)));
        }
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
    }
}