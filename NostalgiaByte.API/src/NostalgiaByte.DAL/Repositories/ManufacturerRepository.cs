using Microsoft.EntityFrameworkCore;
using NostalgiaByte.Application.Models;
using NostalgiaByte.Application.Repositories;
using NostalgiaByte.DAL.Data;
using NostalgiaByte.DAO;

namespace NostalgiaByte.DAL.Repositories;

internal sealed class ManufacturerRepository(
    ApplicationDbContext dbContext,
    IManufacturerWriteCoordinator writeCoordinator) : IManufacturerRepository
{
    public async Task<IReadOnlyList<ManufacturerReadModel>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await QueryWithConsoleCount()
            .ToListAsync(cancellationToken);
    }

    public Task<ManufacturerReadModel?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return QueryWithConsoleCount(id)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public Task<Manufacturer?> GetByIdForUpdateAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return dbContext.Manufacturers
            .SingleOrDefaultAsync(manufacturer => manufacturer.Id == id, cancellationToken);
    }

    public async Task<Manufacturer> CreateAsync(
        Manufacturer manufacturer,
        CancellationToken cancellationToken)
    {
        await dbContext.Manufacturers.AddAsync(manufacturer, cancellationToken);
        await SaveAsync(cancellationToken);
        return manufacturer;
    }

    public async Task UpdateAsync(
        Manufacturer manufacturer,
        CancellationToken cancellationToken)
    {
        await SaveAsync(cancellationToken);
    }

    public Task<ManufacturerDeletionResult> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        return writeCoordinator.ExecuteAsync(
            id,
            () => DeleteCoreAsync(id, cancellationToken),
            cancellationToken);
    }

    private async Task<ManufacturerDeletionResult> DeleteCoreAsync(int id, CancellationToken cancellationToken)
    {
        var manufacturer = await dbContext.Manufacturers
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (manufacturer is null)
        {
            return new(ManufacturerDeletionStatus.NotFound, 0);
        }

        var activeConsoleCount = await dbContext.GameConsoles
            .CountAsync(console => console.ManufacturerId == id, cancellationToken);

        if (activeConsoleCount > 0)
        {
            return new(ManufacturerDeletionStatus.HasActiveConsoles, activeConsoleCount);
        }

        var deletedAtUtc = DateTime.UtcNow;
        var locations = await dbContext.ManufacturerLocations
            .Where(location => location.ManufacturerId == id)
            .ToListAsync(cancellationToken);

        manufacturer.MarkDeleted(deletedAtUtc);

        foreach (var location in locations)
        {
            location.MarkDeleted(deletedAtUtc);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return new(ManufacturerDeletionStatus.Deleted, 0);
    }

    private Task SaveAsync(CancellationToken cancellationToken)
    {
        return UniqueConstraintSave.SaveAsync(
            dbContext,
            "IX_Manufacturers_Name",
            "manufacturer_name_exists",
            "Name",
            "A manufacturer with this name already exists.",
            cancellationToken);
    }

    private IQueryable<ManufacturerReadModel> QueryWithConsoleCount(int? id = null)
    {
        return dbContext.Manufacturers
            .AsNoTracking()
            .Where(manufacturer => id == null || manufacturer.Id == id)
            .OrderBy(manufacturer => manufacturer.Name)
            .Select(manufacturer => new ManufacturerReadModel(
                manufacturer.Id,
                manufacturer.Name,
                manufacturer.CountryOfOrigin,
                manufacturer.FoundedDate,
                manufacturer.NoLongerActiveDate,
                manufacturer.CreatedAtUtc,
                manufacturer.UpdatedAtUtc,
                dbContext.GameConsoles.Count(console => console.ManufacturerId == manufacturer.Id)));
    }
}