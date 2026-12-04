using NostalgiaByte.Application.Exceptions;
using NostalgiaByte.Application.Models;
using NostalgiaByte.Application.Repositories;
using NostalgiaByte.DAO;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Application.Services;

internal sealed class ManufacturerLocationService(
    IManufacturerLocationRepository repository,
    IManufacturerRepository manufacturers,
    IManufacturerWriteCoordinator writeCoordinator) : IManufacturerLocationService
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
        return await writeCoordinator.ExecuteAsync(request.ManufacturerId, async () =>
        {
            var manufacturer = await ValidateAsync(request, null, cancellationToken);
            var location = new ManufacturerLocation
            {
                ManufacturerId = request.ManufacturerId,
                Name = request.Name.Trim(),
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                IsPrimary = request.IsPrimary,
                ValidFromDate = request.ValidFromDate,
                ValidToDate = request.ValidToDate,
                Description = request.Description.NormalizeOptional()
            };

            await repository.CreateAsync(location, cancellationToken);
            return ToResponse(location, manufacturer);
        }, cancellationToken);
    }

    public async Task UpdateAsync(
        int id,
        ManufacturerLocationDetails request,
        CancellationToken cancellationToken)
    {
        await writeCoordinator.ExecuteAsync(request.ManufacturerId, async () =>
        {
            var location = await repository.GetByIdForUpdateAsync(id, cancellationToken)
                ?? throw new ResourceNotFoundException($"Manufacturer location '{id}' was not found.");

            await ValidateAsync(request, id, cancellationToken);
            location.ManufacturerId = request.ManufacturerId;
            location.Name = request.Name.Trim();
            location.Latitude = request.Latitude;
            location.Longitude = request.Longitude;
            location.IsPrimary = request.IsPrimary;
            location.ValidFromDate = request.ValidFromDate;
            location.ValidToDate = request.ValidToDate;
            location.Description = request.Description.NormalizeOptional();
            location.UpdatedAtUtc = DateTime.UtcNow;

            await repository.UpdateAsync(location, cancellationToken);
            return true;
        }, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (!await repository.DeleteAsync(id, cancellationToken))
        {
            throw new ResourceNotFoundException($"Manufacturer location '{id}' was not found.");
        }
    }

    private async Task<ManufacturerReadModel> ValidateAsync(ManufacturerLocationDetails details, int? exceptId, CancellationToken cancellationToken)
    {
        var manufacturer = await manufacturers.GetByIdAsync(details.ManufacturerId, cancellationToken)
            ?? throw new DomainValidationException("ManufacturerId", "Select an existing manufacturer.");
        details.ValidateDates();
        if (details.IsPrimary && !details.ValidToDate.HasValue && await repository.HasCurrentPrimaryAsync(details.ManufacturerId, exceptId, cancellationToken))
            throw PrimaryConflict();
        return manufacturer;
    }

    private static ResourceConflictException PrimaryConflict()
    {
        return new ResourceConflictException("primary_location_exists", "IsPrimary", "This manufacturer already has a current primary location.");
    }

    private static ManufacturerLocationResult ToResponse(ManufacturerLocationReadModel location)
    {
        return new ManufacturerLocationResult(
            location.Id,
            location.ManufacturerId,
            location.ManufacturerName,
            location.TotalConsolesCount,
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

    private static ManufacturerLocationResult ToResponse(ManufacturerLocation location, ManufacturerReadModel manufacturer)
    {
        return new ManufacturerLocationResult(
            location.Id,
            location.ManufacturerId,
            manufacturer.Name,
            manufacturer.TotalConsolesCount,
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