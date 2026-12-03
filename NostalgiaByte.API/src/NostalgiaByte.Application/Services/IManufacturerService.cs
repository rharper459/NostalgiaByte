using NostalgiaByte.Application.Models;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Application.Services;

public interface IManufacturerService
{
    Task<IReadOnlyList<ManufacturerResult>> GetAllAsync(CancellationToken cancellationToken);

    Task<ManufacturerResult> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<ManufacturerResult> CreateAsync(
        ManufacturerDetails details,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        int id,
        ManufacturerDetails details,
        CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}