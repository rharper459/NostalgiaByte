using NostalgiaByte.DAO;

namespace NostalgiaByte.Application.Repositories;

public interface IGameConsoleRepository
{
    Task<IReadOnlyList<GameConsole>> GetAllAsync(CancellationToken cancellationToken);

    Task<GameConsole?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<GameConsole?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken);

    Task<bool> HasReleaseBeforeAsync(int manufacturerId, DateTime foundedDate, CancellationToken cancellationToken);

    Task<GameConsole> CreateAsync(GameConsole console, CancellationToken cancellationToken);

    Task UpdateAsync(GameConsole console, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}