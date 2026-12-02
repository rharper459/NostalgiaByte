using System.ComponentModel.DataAnnotations;

namespace NostalgiaByte.Api.Contracts.GameConsole;

public sealed class CreateGameConsoleRequest
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int ManufacturerID { get; init; }

    [DataType(DataType.Date)]
    public DateTime ReleaseDate { get; init; }

    [Range(1, int.MaxValue)]
    public int ConsoleGeneration { get; init; }

    [Range(0, int.MaxValue)]
    public int UnitsSold { get; init; }

    [StringLength(1000)]
    public string? Description { get; init; }

    [DataType(DataType.Date)]
    public DateTime? DiscontinuedDate { get; init; }
}