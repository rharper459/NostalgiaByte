using NostalgiaByte.Api.Contracts.Manufacturer;

namespace NostalgiaByte.Api.Services;

public interface IManufacturerService
{
    Task<IReadOnlyList<ManufacturerResponse>> GetAllAsync(CancellationToken cancellationToken);

    Task<ManufacturerResponse> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<ManufacturerResponse> CreateAsync(
        CreateManufacturerRequest request,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        int id,
        UpdateManufacturerRequest request,
        CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}