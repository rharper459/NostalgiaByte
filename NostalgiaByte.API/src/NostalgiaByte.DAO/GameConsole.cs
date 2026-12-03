namespace NostalgiaByte.DAO;

public sealed class GameConsole : AuditableEntity
{
    public required string Name { get; set; }
    public required int ManufacturerId { get; set; }
    public DateTime ReleaseDate { get; set; }
    public int ConsoleGeneration { get; set; }
    public int UnitsSold { get; set; }
    public string? Description { get; set; }
    public DateTime? DiscontinuedDate { get; set; }
    public bool IsDiscontinued => DiscontinuedDate.HasValue;
}
