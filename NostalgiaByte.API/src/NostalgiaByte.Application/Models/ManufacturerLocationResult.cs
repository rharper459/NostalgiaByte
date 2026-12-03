namespace NostalgiaByte.Application.Models;

public sealed record ManufacturerLocationResult(
    int Id,
    int ManufacturerId,
    string ManufacturerName,
    int TotalConsolesCount,
    string Name,
    decimal Latitude,
    decimal Longitude,
    bool IsPrimary,
    DateTime? ValidFromDate,
    DateTime? ValidToDate,
    string? Description,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);