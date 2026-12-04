using NostalgiaByte.Application.Models;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Application.Services;

public interface IManufacturerLocationService
{
    Task<IReadOnlyList<ManufacturerLocationResult>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<ManufacturerLocationResult> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<ManufacturerLocationResult> CreateAsync(
        ManufacturerLocationDetails request,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        int id,
        ManufacturerLocationDetails request,
        CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}