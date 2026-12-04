namespace NostalgiaByte.Application.Models;

public sealed record ManufacturerResult(
    int Id,
    string Name,
    string CountryOfOrigin,
    DateTime FoundedDate,
    DateTime? NoLongerActiveDate,
    bool IsActive,
    int TotalConsolesCount,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);