using Microsoft.EntityFrameworkCore;
using NostalgiaByte.Application.Repositories;
using NostalgiaByte.DAL.Data;
using NostalgiaByte.DAO;

namespace NostalgiaByte.DAL.Repositories;

internal sealed class ManufacturerLocationRepository(ApplicationDbContext dbContext) : IManufacturerLocationRepository
{
    public async Task<IReadOnlyList<ManufacturerLocation>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await dbContext.ManufacturerLocations
            .AsNoTracking()
            .Where(location => location.DeletedAtUtc == null)
            .OrderBy(location => location.Name)
            .ThenBy(location => location.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<ManufacturerLocation?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return dbContext.ManufacturerLocations
            .AsNoTracking()
            .SingleOrDefaultAsync(
                location => location.Id == id && location.DeletedAtUtc == null,
                cancellationToken);
    }

    public Task<bool> HasCurrentPrimaryAsync(int manufacturerId, int? exceptId, CancellationToken cancellationToken)
    {
        return dbContext.ManufacturerLocations.AnyAsync(location =>
            location.ManufacturerID == manufacturerId && location.Id != exceptId &&
            location.IsPrimary && location.ValidToDate == null && location.DeletedAtUtc == null,
            cancellationToken);
    }

    public async Task<ManufacturerLocation> CreateAsync(
        ManufacturerLocation location,
        CancellationToken cancellationToken)
    {
        await dbContext.ManufacturerLocations.AddAsync(location, cancellationToken);
        await UniqueConstraintSave.SaveAsync(dbContext, "IX_ManufacturerLocations_ManufacturerID_IsPrimary", PersistenceConflict.PrimaryLocation, cancellationToken);
        return location;
    }

    public async Task UpdateAsync(
        ManufacturerLocation location,
        CancellationToken cancellationToken)
    {
        dbContext.ManufacturerLocations.Update(location);
        await UniqueConstraintSave.SaveAsync(dbContext, "IX_ManufacturerLocations_ManufacturerID_IsPrimary", PersistenceConflict.PrimaryLocation, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var location = await dbContext.ManufacturerLocations
            .SingleOrDefaultAsync(
                item => item.Id == id && item.DeletedAtUtc == null,
                cancellationToken);

        if (location is null)
        {
            return false;
        }

        var deletedAtUtc = DateTime.UtcNow;
        location.DeletedAtUtc = deletedAtUtc;
        location.UpdatedAtUtc = deletedAtUtc;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}