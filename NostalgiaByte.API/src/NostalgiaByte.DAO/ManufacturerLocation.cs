namespace NostalgiaByte.DAO;

public sealed class ManufacturerLocation : AuditableEntity
{
    public required int ManufacturerId { get; set; }
    public required string Name { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public bool IsPrimary { get; set; }
    public DateTime? ValidFromDate { get; set; }
    public DateTime? ValidToDate { get; set; }
    public string? Description { get; set; }
}