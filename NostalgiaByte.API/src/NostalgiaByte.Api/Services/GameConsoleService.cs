using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NostalgiaByte.Api.Contracts.GameConsole;
using NostalgiaByte.Api.Exceptions;
using NostalgiaByte.DAL.Repositories;
using NostalgiaByte.DAO;

namespace NostalgiaByte.Api.Services;

internal sealed class GameConsoleService(IGameConsoleRepository repository, IManufacturerRepository manufacturers) : IGameConsoleService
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
        await ValidateDatesAsync(request.ManufacturerID, request.ReleaseDate, request.DiscontinuedDate, cancellationToken);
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

        try
        {
            await repository.CreateAsync(console, cancellationToken);
        }
        catch (DbUpdateException exception) when (IsNameConflict(exception))
        {
            throw NameConflict();
        }
        return ToResponse(console);
    }

    public async Task UpdateAsync(
        int id,
        UpdateGameConsoleRequest request,
        CancellationToken cancellationToken)
    {
        var console = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Game console '{id}' was not found.");

        await ValidateDatesAsync(request.ManufacturerID, request.ReleaseDate, request.DiscontinuedDate, cancellationToken);
        console.Name = request.Name.Trim();
        console.ManufacturerID = request.ManufacturerID;
        console.ReleaseDate = request.ReleaseDate;
        console.ConsoleGeneration = request.ConsoleGeneration;
        console.UnitsSold = request.UnitsSold;
        console.Description = NormalizeDescription(request.Description);
        console.DiscontinuedDate = request.DiscontinuedDate;
        console.UpdatedAtUtc = DateTime.UtcNow;

        try
        {
            await repository.UpdateAsync(console, cancellationToken);
        }
        catch (DbUpdateException exception) when (IsNameConflict(exception))
        {
            throw NameConflict();
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (!await repository.DeleteAsync(id, cancellationToken))
        {
            throw new KeyNotFoundException($"Game console '{id}' was not found.");
        }
    }

    private async Task ValidateDatesAsync(int manufacturerId, DateTime releaseDate, DateTime? discontinuedDate, CancellationToken cancellationToken)
    {
        var manufacturer = await manufacturers.GetByIdAsync(manufacturerId, cancellationToken);
        if (manufacturer is null)
            throw new DomainValidationException("ManufacturerID", "Select an existing manufacturer.");
        if (releaseDate.Date < manufacturer.FoundedDate.Date)
            throw new DomainValidationException("ReleaseDate", "Release date cannot be before the manufacturer was founded.");
        if (discontinuedDate.HasValue && discontinuedDate.Value.Date < releaseDate.Date)
            throw new DomainValidationException("DiscontinuedDate", "Discontinuation date cannot be before the release date.");
    }

    private static bool IsNameConflict(DbUpdateException exception)
    {
        return exception.InnerException is SqlException sqlException &&
            (sqlException.Number == 2601 || sqlException.Number == 2627) &&
            sqlException.Message.Contains("IX_GameConsoles_Name", StringComparison.Ordinal);
    }

    private static DomainValidationException NameConflict()
    {
        return new DomainValidationException("Name", "An active console with this name already exists.");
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