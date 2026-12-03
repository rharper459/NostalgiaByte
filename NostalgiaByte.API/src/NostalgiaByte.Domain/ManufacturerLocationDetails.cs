namespace NostalgiaByte.Domain;

public sealed record ManufacturerLocationDetails
{
    public int ManufacturerID { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Latitude { get; init; }
    public decimal Longitude { get; init; }
    public bool IsPrimary { get; init; }
    public DateTime? ValidFromDate { get; init; }
    public DateTime? ValidToDate { get; init; }
    public string? Description { get; init; }

    public void ValidateDates()
    {
        if (ValidFromDate.HasValue && ValidToDate.HasValue && ValidToDate.Value.Date < ValidFromDate.Value.Date)
            throw new DomainValidationException("ValidToDate", "Location end date cannot be before its start date.");
    }
}