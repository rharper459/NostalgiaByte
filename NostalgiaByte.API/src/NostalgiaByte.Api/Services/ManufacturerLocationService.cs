using NostalgiaByte.Api.Contracts.ManufacturerLocation;
using NostalgiaByte.DAL.Repositories;
using NostalgiaByte.DAO;

namespace NostalgiaByte.Api.Services;

internal sealed class ManufacturerLocationService(IManufacturerLocationRepository repository) : IManufacturerLocationService
{
    public async Task<IReadOnlyList<ManufacturerLocationResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var locations = await repository.GetAllAsync(cancellationToken);
        return locations.Select(ToResponse).ToList();
    }

    public async Task<ManufacturerLocationResponse> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var location = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Manufacturer location '{id}' was not found.");

        return ToResponse(location);
    }

    public async Task<ManufacturerLocationResponse> CreateAsync(
        CreateManufacturerLocationRequest request,
        CancellationToken cancellationToken)
    {
        var location = new ManufacturerLocation
        {
            ManufacturerID = request.ManufacturerID,
            Name = request.Name.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            IsPrimary = request.IsPrimary,
            ValidFromDate = request.ValidFromDate,
            ValidToDate = request.ValidToDate,
            Description = NormalizeDescription(request.Description)
        };

        await repository.CreateAsync(location, cancellationToken);
        return ToResponse(location);
    }

    public async Task UpdateAsync(
        int id,
        UpdateManufacturerLocationRequest request,
        CancellationToken cancellationToken)
    {
        var location = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Manufacturer location '{id}' was not found.");

        location.ManufacturerID = request.ManufacturerID;
        location.Name = request.Name.Trim();
        location.Latitude = request.Latitude;
        location.Longitude = request.Longitude;
        location.IsPrimary = request.IsPrimary;
        location.ValidFromDate = request.ValidFromDate;
        location.ValidToDate = request.ValidToDate;
        location.Description = NormalizeDescription(request.Description);
        location.UpdatedAtUtc = DateTime.UtcNow;

        await repository.UpdateAsync(location, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (!await repository.DeleteAsync(id, cancellationToken))
        {
            throw new KeyNotFoundException($"Manufacturer location '{id}' was not found.");
        }
    }

    private static string? NormalizeDescription(string? description)
    {
        return string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }

    private static ManufacturerLocationResponse ToResponse(ManufacturerLocation location)
    {
        return new ManufacturerLocationResponse(
            location.Id,
            location.ManufacturerID,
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