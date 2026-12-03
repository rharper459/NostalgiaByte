using NostalgiaByte.Api.Contracts.ManufacturerLocation;
using NostalgiaByte.Api.Exceptions;
using NostalgiaByte.DAL.Repositories;
using NostalgiaByte.DAO;

namespace NostalgiaByte.Api.Services;

internal sealed class ManufacturerLocationService(IManufacturerLocationRepository repository, IManufacturerRepository manufacturers) : IManufacturerLocationService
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
            ?? throw new ResourceNotFoundException($"Manufacturer location '{id}' was not found.");

        return ToResponse(location);
    }

    public async Task<ManufacturerLocationResponse> CreateAsync(
        CreateManufacturerLocationRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateAsync(request.ManufacturerID, request.IsPrimary, request.ValidFromDate, request.ValidToDate, null, cancellationToken);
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
            ?? throw new ResourceNotFoundException($"Manufacturer location '{id}' was not found.");

        await ValidateAsync(request.ManufacturerID, request.IsPrimary, request.ValidFromDate, request.ValidToDate, id, cancellationToken);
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
            throw new ResourceNotFoundException($"Manufacturer location '{id}' was not found.");
        }
    }

    private async Task ValidateAsync(int manufacturerId, bool isPrimary, DateTime? validFromDate, DateTime? validToDate, int? exceptId, CancellationToken cancellationToken)
    {
        if (await manufacturers.GetByIdAsync(manufacturerId, cancellationToken) is null)
            throw new DomainValidationException("ManufacturerID", "Select an existing manufacturer.");
        if (validFromDate.HasValue && validToDate.HasValue && validToDate.Value.Date < validFromDate.Value.Date)
            throw new DomainValidationException("ValidToDate", "Location end date cannot be before its start date.");
        if (isPrimary && !validToDate.HasValue && await repository.HasCurrentPrimaryAsync(manufacturerId, exceptId, cancellationToken))
            throw PrimaryConflict();
    }

    private static ResourceConflictException PrimaryConflict()
    {
        return new ResourceConflictException("primary_location_exists", "IsPrimary", "This manufacturer already has a current primary location.");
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