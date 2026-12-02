namespace NostalgiaByte.DAO;

public sealed class GameConsole
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required int ManufacturerID { get; set; }
    public DateTime ReleaseDate { get; set; }
    public int ConsoleGeneration { get; set; }
    public int UnitsSold { get; set; }
    public string? Description { get; set; }
    public DateTime? DiscontinuedDate { get; set; }
    public bool IsDiscontinued => DiscontinuedDate.HasValue;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAtUtc { get; set; }
    public bool IsDeleted => DeletedAtUtc.HasValue;
}
