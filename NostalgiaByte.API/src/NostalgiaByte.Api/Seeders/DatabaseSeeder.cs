using Microsoft.EntityFrameworkCore;
using NostalgiaByte.DAL.Data;

namespace NostalgiaByte.Api.Seeders;

public sealed class DatabaseSeeder(
    ApplicationDbContext dbContext,
    IdentitySeeder identitySeeder,
    UserSeeder userSeeder,
    CatalogSeeder catalogSeeder,
    ILogger<DatabaseSeeder> logger)
{
    public async Task SeedAsync(SeedMode mode, int count, CancellationToken cancellationToken = default)
    {
        if (mode == SeedMode.None)
        {
            logger.LogInformation("Seeding skipped.");
            return;
        }

        logger.LogInformation("Seeding database using {Mode} mode.", mode);
        await dbContext.Database.MigrateAsync(cancellationToken);
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        await identitySeeder.SeedRolesAsync();
        await userSeeder.SeedEditorAsync();
        await catalogSeeder.SeedAsync(cancellationToken);

        if (mode == SeedMode.Full)
            await userSeeder.SeedRandomUsersAsync(count, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        logger.LogInformation("Seeding complete.");
    }
}