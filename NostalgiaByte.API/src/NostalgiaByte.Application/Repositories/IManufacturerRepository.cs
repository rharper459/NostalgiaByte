using NostalgiaByte.Application.Models;
using NostalgiaByte.DAO;

namespace NostalgiaByte.Application.Repositories;

public enum ManufacturerDeletionStatus
{
    NotFound,
    HasActiveConsoles,
    Deleted
}

public readonly record struct ManufacturerDeletionResult(
    ManufacturerDeletionStatus Status,
    int ActiveConsoleCount);

public interface IManufacturerRepository
{
    Task<IReadOnlyList<ManufacturerReadModel>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<ManufacturerReadModel?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<Manufacturer?> GetByIdForUpdateAsync(
        int id,
        CancellationToken cancellationToken);

    Task<Manufacturer> CreateAsync(Manufacturer manufacturer, CancellationToken cancellationToken);

    Task UpdateAsync(Manufacturer manufacturer, CancellationToken cancellationToken);

    Task<ManufacturerDeletionResult> DeleteAsync(int id, CancellationToken cancellationToken);
}