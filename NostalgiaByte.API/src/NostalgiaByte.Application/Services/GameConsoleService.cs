using NostalgiaByte.Application.Exceptions;
using NostalgiaByte.Application.Models;
using NostalgiaByte.Application.Repositories;
using NostalgiaByte.DAO;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Application.Services;

internal sealed class GameConsoleService(
    IGameConsoleRepository repository,
    IManufacturerRepository manufacturers,
    IManufacturerWriteCoordinator writeCoordinator) : IGameConsoleService
{
    public async Task<IReadOnlyList<GameConsoleResult>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var consoles = await repository.GetAllAsync(cancellationToken);
        return consoles.Select(ToResponse).ToList();
    }

    public async Task<GameConsoleResult> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var console = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException($"Game console '{id}' was not found.");

        return ToResponse(console);
    }

    public async Task<GameConsoleResult> CreateAsync(
        GameConsoleDetails request,
        CancellationToken cancellationToken)
    {
        return await writeCoordinator.ExecuteAsync(request.ManufacturerId, async () =>
        {
            await ValidateDatesAsync(request, cancellationToken);
            var console = new GameConsole
            {
                Name = request.Name.Trim(),
                ManufacturerId = request.ManufacturerId,
                ReleaseDate = request.ReleaseDate,
                ConsoleGeneration = request.ConsoleGeneration,
                UnitsSold = request.UnitsSold,
                Description = request.Description.NormalizeOptional(),
                DiscontinuedDate = request.DiscontinuedDate
            };

            await repository.CreateAsync(console, cancellationToken);
            return ToResponse(console);
        }, cancellationToken);
    }

    public async Task UpdateAsync(
        int id,
        GameConsoleDetails request,
        CancellationToken cancellationToken)
    {
        await writeCoordinator.ExecuteAsync(request.ManufacturerId, async () =>
        {
            var console = await repository.GetByIdForUpdateAsync(id, cancellationToken)
                ?? throw new ResourceNotFoundException($"Game console '{id}' was not found.");

            await ValidateDatesAsync(request, cancellationToken);
            console.Name = request.Name.Trim();
            console.ManufacturerId = request.ManufacturerId;
            console.ReleaseDate = request.ReleaseDate;
            console.ConsoleGeneration = request.ConsoleGeneration;
            console.UnitsSold = request.UnitsSold;
            console.Description = request.Description.NormalizeOptional();
            console.DiscontinuedDate = request.DiscontinuedDate;
            console.UpdatedAtUtc = DateTime.UtcNow;

            await repository.UpdateAsync(console, cancellationToken);
            return true;
        }, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (!await repository.DeleteAsync(id, cancellationToken))
        {
            throw new ResourceNotFoundException($"Game console '{id}' was not found.");
        }
    }

    private async Task ValidateDatesAsync(GameConsoleDetails details, CancellationToken cancellationToken)
    {
        var manufacturer = await manufacturers.GetByIdAsync(details.ManufacturerId, cancellationToken);
        if (manufacturer is null)
            throw new DomainValidationException("ManufacturerId", "Select an existing manufacturer.");
        details.ValidateDates(manufacturer.FoundedDate);
    }

    private static GameConsoleResult ToResponse(GameConsole console)
    {
        return new GameConsoleResult(
            console.Id,
            console.Name,
            console.ManufacturerId,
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