namespace NostalgiaByte.Application.Models;

public sealed record GameConsoleResult(
    int Id,
    string Name,
    int ManufacturerId,
    DateTime ReleaseDate,
    int ConsoleGeneration,
    int UnitsSold,
    string? Description,
    DateTime? DiscontinuedDate,
    bool IsDiscontinued,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);