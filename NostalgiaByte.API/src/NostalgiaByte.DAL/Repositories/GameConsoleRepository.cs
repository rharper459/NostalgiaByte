using Microsoft.EntityFrameworkCore;
using NostalgiaByte.Application.Repositories;
using NostalgiaByte.DAL.Data;
using NostalgiaByte.DAO;

namespace NostalgiaByte.DAL.Repositories;

internal sealed class GameConsoleRepository(ApplicationDbContext dbContext) : IGameConsoleRepository
{
    public async Task<IReadOnlyList<GameConsole>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.GameConsoles
            .AsNoTracking()
            .OrderBy(console => console.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<GameConsole?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return dbContext.GameConsoles
            .AsNoTracking()
            .SingleOrDefaultAsync(console => console.Id == id, cancellationToken);
    }

    public Task<GameConsole?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken)
    {
        return dbContext.GameConsoles
            .AsNoTracking()
            .SingleOrDefaultAsync(console => console.Id == id, cancellationToken);
    }

    public Task<bool> HasReleaseBeforeAsync(int manufacturerId, DateTime foundedDate, CancellationToken cancellationToken)
    {
        return dbContext.GameConsoles.AnyAsync(console =>
            console.ManufacturerId == manufacturerId &&
            console.ReleaseDate < foundedDate.Date, cancellationToken);
    }

    public async Task<GameConsole> CreateAsync(
        GameConsole console,
        CancellationToken cancellationToken)
    {
        await dbContext.GameConsoles.AddAsync(console, cancellationToken);
        await SaveAsync(cancellationToken);
        return console;
    }

    public async Task UpdateAsync(
        GameConsole console,
        CancellationToken cancellationToken)
    {
        dbContext.GameConsoles.Update(console);
        await SaveAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var console = await dbContext.GameConsoles
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (console is null)
        {
            return false;
        }

        console.MarkDeleted(DateTime.UtcNow);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private Task SaveAsync(CancellationToken cancellationToken)
    {
        return UniqueConstraintSave.SaveAsync(
            dbContext,
            "IX_GameConsoles_Name",
            "console_name_exists",
            "Name",
            "An active console with this name already exists.",
            cancellationToken);
    }
}
