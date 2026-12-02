using NostalgiaByte.Api.Contracts.GameConsole;
using NostalgiaByte.DAL.Repositories;
using NostalgiaByte.DAO;

namespace NostalgiaByte.Api.Services;

internal sealed class GameConsoleService(IGameConsoleRepository repository) : IGameConsoleService
{
    public async Task<IReadOnlyList<GameConsoleResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var consoles = await repository.GetAllAsync(cancellationToken);
        return consoles.Select(ToResponse).ToList();
    }

    public async Task<GameConsoleResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var console = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Game console '{id}' was not found.");

        return ToResponse(console);
    }

    public async Task<GameConsoleResponse> CreateAsync(
        CreateGameConsoleRequest request,
        CancellationToken cancellationToken)
    {
        var console = new GameConsole
        {
            Name = request.Name.Trim(),
            ManufacturerID = request.ManufacturerID,
            ReleaseDate = request.ReleaseDate,
            ConsoleGeneration = request.ConsoleGeneration,
            UnitsSold = request.UnitsSold,
            Description = NormalizeDescription(request.Description),
            DiscontinuedDate = request.DiscontinuedDate
        };

        await repository.CreateAsync(console, cancellationToken);
        return ToResponse(console);
    }

    public async Task UpdateAsync(
        int id,
        UpdateGameConsoleRequest request,
        CancellationToken cancellationToken)
    {
        var console = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Game console '{id}' was not found.");

        console.Name = request.Name.Trim();
        console.ManufacturerID = request.ManufacturerID;
        console.ReleaseDate = request.ReleaseDate;
        console.ConsoleGeneration = request.ConsoleGeneration;
        console.UnitsSold = request.UnitsSold;
        console.Description = NormalizeDescription(request.Description);
        console.DiscontinuedDate = request.DiscontinuedDate;
        console.UpdatedAtUtc = DateTime.UtcNow;

        await repository.UpdateAsync(console, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (!await repository.DeleteAsync(id, cancellationToken))
        {
            throw new KeyNotFoundException($"Game console '{id}' was not found.");
        }
    }

    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    private static GameConsoleResponse ToResponse(GameConsole console)
    {
        return new GameConsoleResponse(
            console.Id,
            console.Name,
            console.ManufacturerID,
            console.ReleaseDate,
            console.ConsoleGeneration,
            console.UnitsSold,
            console.Description,
            console.DiscontinuedDate,
            console.IsDiscontinued,
            console.CreatedAtUtc,
            console.UpdatedAtUtc);
    }
}