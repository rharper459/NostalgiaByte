using NostalgiaByte.Api.Contracts.Manufacturer;
using NostalgiaByte.DAL.Repositories;
using NostalgiaByte.DAL.ReadModels;
using NostalgiaByte.DAO;

namespace NostalgiaByte.Api.Services;

internal sealed class ManufacturerService(IManufacturerRepository repository) : IManufacturerService
{
    public async Task<IReadOnlyList<ManufacturerResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var manufacturers = await repository.GetAllAsync(cancellationToken);
        return manufacturers.Select(ToResponse).ToList();
    }

    public async Task<ManufacturerResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var manufacturer = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Manufacturer '{id}' was not found.");

        return ToResponse(manufacturer);
    }

    public async Task<ManufacturerResponse> CreateAsync(
        CreateManufacturerRequest request,
        CancellationToken cancellationToken)
    {
        var manufacturer = new Manufacturer
        {
            Name = request.Name.Trim(),
            CountryofOrigin = request.CountryofOrigin.Trim(),
            FoundedDate = request.FoundedDate,
            NoLongerActiveDate = request.NoLongerActiveDate
        };

        await repository.CreateAsync(manufacturer, cancellationToken);
        return ToResponse(manufacturer, 0);
    }

    public async Task UpdateAsync(
        int id,
        UpdateManufacturerRequest request,
        CancellationToken cancellationToken)
    {
        var manufacturer = await repository.GetByIdForUpdateAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Manufacturer '{id}' was not found.");

        manufacturer.Name = request.Name.Trim();
        manufacturer.CountryofOrigin = request.CountryofOrigin.Trim();
        manufacturer.FoundedDate = request.FoundedDate;
        manufacturer.NoLongerActiveDate = request.NoLongerActiveDate;
        manufacturer.UpdatedAtUtc = DateTime.UtcNow;

        await repository.UpdateAsync(manufacturer, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (!await repository.DeleteAsync(id, cancellationToken))
        {
            throw new KeyNotFoundException($"Manufacturer '{id}' was not found.");
        }
    }

    private static ManufacturerResponse ToResponse(ManufacturerReadModel manufacturer)
    {
        return new ManufacturerResponse(
            manufacturer.Id,
            manufacturer.Name,
            manufacturer.CountryofOrigin,
            manufacturer.FoundedDate,
            manufacturer.NoLongerActiveDate,
            !manufacturer.NoLongerActiveDate.HasValue,
            manufacturer.TotalConsolesCount,
            manufacturer.CreatedAtUtc,
            manufacturer.UpdatedAtUtc);
    }

    private static ManufacturerResponse ToResponse(
        Manufacturer manufacturer,
        int totalConsolesCount)
    {
        return new ManufacturerResponse(
            manufacturer.Id,
            manufacturer.Name,
            manufacturer.CountryofOrigin,
            manufacturer.FoundedDate,
            manufacturer.NoLongerActiveDate,
            manufacturer.IsActive,
            totalConsolesCount,
            manufacturer.CreatedAtUtc,
            manufacturer.UpdatedAtUtc);
    }
}