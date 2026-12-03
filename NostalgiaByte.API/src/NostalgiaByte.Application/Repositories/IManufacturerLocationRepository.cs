using NostalgiaByte.DAO;

namespace NostalgiaByte.Application.Repositories;

public interface IManufacturerLocationRepository
{
    Task<IReadOnlyList<ManufacturerLocation>> GetAllAsync(CancellationToken cancellationToken);

    Task<ManufacturerLocation?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> HasCurrentPrimaryAsync(int manufacturerId, int? exceptId, CancellationToken cancellationToken);

    Task<ManufacturerLocation> CreateAsync(
        ManufacturerLocation location,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        ManufacturerLocation location,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}