using NostalgiaByte.Api.Contracts.GameConsole;

namespace NostalgiaByte.Api.Services;

public interface IGameConsoleService
{
    Task<IReadOnlyList<GameConsoleResponse>> GetAllAsync(CancellationToken cancellationToken);

    Task<GameConsoleResponse> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<GameConsoleResponse> CreateAsync(
        CreateGameConsoleRequest request,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        int id,
        UpdateGameConsoleRequest request,
        CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}