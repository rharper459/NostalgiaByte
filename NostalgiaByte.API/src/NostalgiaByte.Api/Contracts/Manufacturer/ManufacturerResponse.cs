namespace NostalgiaByte.Api.Contracts.Manufacturer;

public sealed record ManufacturerResponse(
    int Id,
    string Name,
    string CountryofOrigin,
    DateTime FoundedDate,
    DateTime? NoLongerActiveDate,
    bool IsActive,
    int TotalConsolesCount,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);