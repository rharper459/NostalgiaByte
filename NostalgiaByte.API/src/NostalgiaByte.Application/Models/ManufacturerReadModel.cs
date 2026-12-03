namespace NostalgiaByte.Application.Models;

public sealed record ManufacturerReadModel(
    int Id,
    string Name,
    string CountryofOrigin,
    DateTime FoundedDate,
    DateTime? NoLongerActiveDate,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    int TotalConsolesCount);