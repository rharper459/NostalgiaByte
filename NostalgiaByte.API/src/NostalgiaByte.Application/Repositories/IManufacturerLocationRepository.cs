using NostalgiaByte.Application.Models;
using NostalgiaByte.DAO;

namespace NostalgiaByte.Application.Repositories;

public interface IManufacturerLocationRepository
{
    Task<IReadOnlyList<ManufacturerLocationReadModel>> GetAllAsync(CancellationToken cancellationToken);

    Task<ManufacturerLocationReadModel?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<ManufacturerLocation?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken);

    Task<bool> HasCurrentPrimaryAsync(int manufacturerId, int? exceptId, CancellationToken cancellationToken);

    Task<ManufacturerLocation> CreateAsync(
        ManufacturerLocation location,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        ManufacturerLocation location,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}