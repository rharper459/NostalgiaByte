using Microsoft.EntityFrameworkCore;
using NostalgiaByte.Application.Models;
using NostalgiaByte.Application.Repositories;
using NostalgiaByte.DAL.Data;
using NostalgiaByte.DAO;

namespace NostalgiaByte.DAL.Repositories;

internal sealed class ManufacturerRepository(ApplicationDbContext dbContext) : IManufacturerRepository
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
            .AsNoTracking()
            .SingleOrDefaultAsync(
                manufacturer => manufacturer.Id == id && manufacturer.DeletedAtUtc == null,
                cancellationToken);
    }

    public async Task<Manufacturer> CreateAsync(
        Manufacturer manufacturer,
        CancellationToken cancellationToken)
    {
        await dbContext.Manufacturers.AddAsync(manufacturer, cancellationToken);
        await UniqueConstraintSave.SaveAsync(
            dbContext,
            "IX_Manufacturers_Name",
            "manufacturer_name_exists",
            "Name",
            "A manufacturer with this name already exists.",
            cancellationToken);
        return manufacturer;
    }

    public async Task UpdateAsync(
        Manufacturer manufacturer,
        CancellationToken cancellationToken)
    {
        dbContext.Manufacturers.Update(manufacturer);
        await UniqueConstraintSave.SaveAsync(
            dbContext,
            "IX_Manufacturers_Name",
            "manufacturer_name_exists",
            "Name",
            "A manufacturer with this name already exists.",
            cancellationToken);
    }

    public async Task<ManufacturerDeletionResult> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var manufacturer = await dbContext.Manufacturers
            .SingleOrDefaultAsync(
                item => item.Id == id && item.DeletedAtUtc == null,
                cancellationToken);

        if (manufacturer is null)
        {
            return new(ManufacturerDeletionStatus.NotFound, 0);
        }

        var activeConsoleCount = await dbContext.GameConsoles
            .CountAsync(
                console => console.ManufacturerId == id && console.DeletedAtUtc == null,
                cancellationToken);

        if (activeConsoleCount > 0)
        {
            return new(ManufacturerDeletionStatus.HasActiveConsoles, activeConsoleCount);
        }

        var deletedAtUtc = DateTime.UtcNow;
        var locations = await dbContext.ManufacturerLocations
            .Where(location => location.ManufacturerId == id && location.DeletedAtUtc == null)
            .ToListAsync(cancellationToken);

        manufacturer.DeletedAtUtc = deletedAtUtc;
        manufacturer.UpdatedAtUtc = deletedAtUtc;

        foreach (var location in locations)
        {
            location.DeletedAtUtc = deletedAtUtc;
            location.UpdatedAtUtc = deletedAtUtc;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return new(ManufacturerDeletionStatus.Deleted, 0);
    }

    private IQueryable<ManufacturerReadModel> QueryWithConsoleCount(int? id = null)
    {
        return dbContext.Manufacturers
            .AsNoTracking()
            .Where(manufacturer => manufacturer.DeletedAtUtc == null && (id == null || manufacturer.Id == id))
            .OrderBy(manufacturer => manufacturer.Name)
            .Select(manufacturer => new ManufacturerReadModel(
                manufacturer.Id,
                manufacturer.Name,
                manufacturer.CountryOfOrigin,
                manufacturer.FoundedDate,
                manufacturer.NoLongerActiveDate,
                manufacturer.CreatedAtUtc,
                manufacturer.UpdatedAtUtc,
                dbContext.GameConsoles.Count(console =>
                    console.ManufacturerId == manufacturer.Id &&
                    console.DeletedAtUtc == null)));
    }
}