using NostalgiaByte.Api.Contracts.ManufacturerLocation;

namespace NostalgiaByte.Api.Services;

public interface IManufacturerLocationService
{
    Task<IReadOnlyList<ManufacturerLocationResponse>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<ManufacturerLocationResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<ManufacturerLocationResponse> CreateAsync(
        CreateManufacturerLocationRequest request,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        int id,
        UpdateManufacturerLocationRequest request,
        CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}