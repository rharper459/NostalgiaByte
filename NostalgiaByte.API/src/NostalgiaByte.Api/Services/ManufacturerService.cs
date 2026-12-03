using NostalgiaByte.Api.Contracts.Manufacturer;
using NostalgiaByte.Api.Exceptions;
using NostalgiaByte.DAL.Repositories;
using NostalgiaByte.DAL.ReadModels;
using NostalgiaByte.DAO;

namespace NostalgiaByte.Api.Services;

internal sealed class ManufacturerService(IManufacturerRepository repository, IGameConsoleRepository consoles) : IManufacturerService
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
            ?? throw new ResourceNotFoundException($"Manufacturer '{id}' was not found.");

        return ToResponse(manufacturer);
    }

    public async Task<ManufacturerResponse> CreateAsync(
        CreateManufacturerRequest request,
        CancellationToken cancellationToken)
    {
        ValidateDates(request.FoundedDate, request.NoLongerActiveDate);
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
            ?? throw new ResourceNotFoundException($"Manufacturer '{id}' was not found.");

        ValidateDates(request.FoundedDate, request.NoLongerActiveDate);
        if (await consoles.HasReleaseBeforeAsync(id, request.FoundedDate, cancellationToken))
            throw new DomainValidationException("FoundedDate", "Founding date cannot be after an existing console's release date.");

        manufacturer.Name = request.Name.Trim();
        manufacturer.CountryofOrigin = request.CountryofOrigin.Trim();
        manufacturer.FoundedDate = request.FoundedDate;
        manufacturer.NoLongerActiveDate = request.NoLongerActiveDate;
        manufacturer.UpdatedAtUtc = DateTime.UtcNow;

        await repository.UpdateAsync(manufacturer, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var result = await repository.DeleteAsync(id, cancellationToken);

        if (result.Status == ManufacturerDeletionStatus.NotFound)
        {
            throw new ResourceNotFoundException($"Manufacturer '{id}' was not found.");
        }

        if (result.Status == ManufacturerDeletionStatus.HasActiveConsoles)
        {
            throw new ManufacturerDeletionConflictException(id, result.ActiveConsoleCount);
        }
    }

    private static void ValidateDates(DateTime foundedDate, DateTime? noLongerActiveDate)
    {
        if (foundedDate == default)
            throw new DomainValidationException("FoundedDate", "Founding date is required.");
        if (noLongerActiveDate.HasValue && noLongerActiveDate.Value.Date < foundedDate.Date)
            throw new DomainValidationException("NoLongerActiveDate", "Closure date cannot be before the founding date.");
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
