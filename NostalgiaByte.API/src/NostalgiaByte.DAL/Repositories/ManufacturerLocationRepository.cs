using Microsoft.EntityFrameworkCore;
using NostalgiaByte.Application.Models;
using NostalgiaByte.Application.Repositories;
using NostalgiaByte.DAL.Data;
using NostalgiaByte.DAO;

namespace NostalgiaByte.DAL.Repositories;

internal sealed class ManufacturerLocationRepository(ApplicationDbContext dbContext) : IManufacturerLocationRepository
{
    public async Task<IReadOnlyList<ManufacturerLocationReadModel>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await QueryWithManufacturerDetails()
            .ToListAsync(cancellationToken);
    }

    public Task<ManufacturerLocationReadModel?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return QueryWithManufacturerDetails(id)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public Task<ManufacturerLocation?> GetByIdForUpdateAsync(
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
            location.ManufacturerId == manufacturerId && location.Id != exceptId &&
            location.IsPrimary && location.ValidToDate == null && location.DeletedAtUtc == null,
            cancellationToken);
    }

    public async Task<ManufacturerLocation> CreateAsync(
        ManufacturerLocation location,
        CancellationToken cancellationToken)
    {
        await dbContext.ManufacturerLocations.AddAsync(location, cancellationToken);
        await UniqueConstraintSave.SaveAsync(
            dbContext,
            "IX_ManufacturerLocations_ManufacturerID_IsPrimary",
            "primary_location_exists",
            "IsPrimary",
            "This manufacturer already has a current primary location.",
            cancellationToken);
        return location;
    }

    public async Task UpdateAsync(
        ManufacturerLocation location,
        CancellationToken cancellationToken)
    {
        dbContext.ManufacturerLocations.Update(location);
        await UniqueConstraintSave.SaveAsync(
            dbContext,
            "IX_ManufacturerLocations_ManufacturerID_IsPrimary",
            "primary_location_exists",
            "IsPrimary",
            "This manufacturer already has a current primary location.",
            cancellationToken);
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

    private IQueryable<ManufacturerLocationReadModel> QueryWithManufacturerDetails(int? id = null)
    {
        return from location in dbContext.ManufacturerLocations.AsNoTracking()
               join manufacturer in dbContext.Manufacturers.AsNoTracking()
                   on location.ManufacturerId equals manufacturer.Id
               where location.DeletedAtUtc == null
                   && manufacturer.DeletedAtUtc == null
                   && (id == null || location.Id == id)
               orderby location.Name, location.Id
               select new ManufacturerLocationReadModel(
                   location.Id,
                   location.ManufacturerId,
                   manufacturer.Name,
                   dbContext.GameConsoles.Count(console =>
                       console.ManufacturerId == manufacturer.Id &&
                       console.DeletedAtUtc == null),
                   location.Name,
                   location.Latitude,
                   location.Longitude,
                   location.IsPrimary,
                   location.ValidFromDate,
                   location.ValidToDate,
                   location.Description,
                   location.CreatedAtUtc,
                   location.UpdatedAtUtc);
    }
}