using Bogus;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NostalgiaByte.DAO;

namespace NostalgiaByte.Api.Seeders;

public sealed class UserSeeder(UserManager<ApplicationUser> userManager, IConfiguration configuration)
{
    public async Task SeedEditorAsync()
    {
        var (email, password) = GetDemoCredentials();
        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser is not null)
        {
            if (!await userManager.IsInRoleAsync(existingUser, IdentitySeeder.EditorRole))
                throw new InvalidOperationException("The configured demo user already exists without the Editor role; it was not modified.");
            return;
        }

        var user = new ApplicationUser
        {
            Email = email,
            UserName = email,
            Forename = "Demo",
            Surname = "Editor",
            EmailConfirmed = true
        };

        EnsureSuccess(await userManager.CreateAsync(user, password));
        EnsureSuccess(await userManager.AddToRoleAsync(user, IdentitySeeder.EditorRole));
    }

    public async Task SeedRandomUsersAsync(int count, CancellationToken cancellationToken = default)
    {
        var (_, password) = GetDemoCredentials();
        var existingCount = await userManager.Users.CountAsync(cancellationToken);
        var faker = new Faker<ApplicationUser>("en_GB")
            .RuleFor(user => user.Forename, faker => faker.Name.FirstName())
            .RuleFor(user => user.Surname, faker => faker.Name.LastName())
            .RuleFor(user => user.Email, _ => $"reader-{Guid.NewGuid():N}@example.invalid")
            .RuleFor(user => user.UserName, (_, user) => user.Email)
            .RuleFor(user => user.EmailConfirmed, true);

        foreach (var user in faker.Generate(Math.Max(0, count - existingCount)))
        {
            cancellationToken.ThrowIfCancellationRequested();
            EnsureSuccess(await userManager.CreateAsync(user, password));
            EnsureSuccess(await userManager.AddToRoleAsync(user, IdentitySeeder.ReaderRole));
        }
    }

    private (string Email, string Password) GetDemoCredentials()
    {
        var email = configuration["DemoUser:Email"];
        var password = configuration["DemoUser:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("DemoUser email and password must be configured for development seeding.");

        return (email, password);
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(error => error.Description)));
    }
}