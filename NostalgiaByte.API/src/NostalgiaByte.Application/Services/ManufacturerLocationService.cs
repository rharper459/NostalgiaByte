using NostalgiaByte.Application.Exceptions;
using NostalgiaByte.Application.Models;
using NostalgiaByte.Application.Repositories;
using NostalgiaByte.DAO;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Application.Services;

internal sealed class ManufacturerLocationService(IManufacturerLocationRepository repository, IManufacturerRepository manufacturers) : IManufacturerLocationService
{
    public async Task<IReadOnlyList<ManufacturerLocationResult>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var locations = await repository.GetAllAsync(cancellationToken);
        return locations.Select(ToResponse).ToList();
    }

    public async Task<ManufacturerLocationResult> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var location = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException($"Manufacturer location '{id}' was not found.");

        return ToResponse(location);
    }

    public async Task<ManufacturerLocationResult> CreateAsync(
        ManufacturerLocationDetails request,
        CancellationToken cancellationToken)
    {
        await ValidateAsync(request, null, cancellationToken);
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
        ManufacturerLocationDetails request,
        CancellationToken cancellationToken)
    {
        var location = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new ResourceNotFoundException($"Manufacturer location '{id}' was not found.");

        await ValidateAsync(request, id, cancellationToken);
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

    private async Task ValidateAsync(ManufacturerLocationDetails details, int? exceptId, CancellationToken cancellationToken)
    {
        if (await manufacturers.GetByIdAsync(details.ManufacturerID, cancellationToken) is null)
            throw new DomainValidationException("ManufacturerID", "Select an existing manufacturer.");
        details.ValidateDates();
        if (details.IsPrimary && !details.ValidToDate.HasValue && await repository.HasCurrentPrimaryAsync(details.ManufacturerID, exceptId, cancellationToken))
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

    private static ManufacturerLocationResult ToResponse(ManufacturerLocation location)
    {
        return new ManufacturerLocationResult(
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