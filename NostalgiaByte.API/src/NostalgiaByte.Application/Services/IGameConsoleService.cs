using NostalgiaByte.Application.Models;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Application.Services;

public interface IGameConsoleService
{
    Task<IReadOnlyList<GameConsoleResult>> GetAllAsync(CancellationToken cancellationToken);

    Task<GameConsoleResult> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<GameConsoleResult> CreateAsync(
        GameConsoleDetails request,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        int id,
        GameConsoleDetails request,
        CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}