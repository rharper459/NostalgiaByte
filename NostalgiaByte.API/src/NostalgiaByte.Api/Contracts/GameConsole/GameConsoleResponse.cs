namespace NostalgiaByte.Api.Contracts.GameConsole;

public sealed record GameConsoleResponse(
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