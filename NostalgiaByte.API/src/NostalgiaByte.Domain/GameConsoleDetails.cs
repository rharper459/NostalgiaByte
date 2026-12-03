namespace NostalgiaByte.Domain;

public sealed record GameConsoleDetails
{
    public string Name { get; init; } = string.Empty;
    public int ManufacturerId { get; init; }
    public DateTime ReleaseDate { get; init; }
    public int ConsoleGeneration { get; init; }
    public int UnitsSold { get; init; }
    public string? Description { get; init; }
    public DateTime? DiscontinuedDate { get; init; }

    public void ValidateDates(DateTime manufacturerFoundedDate)
    {
        if (ReleaseDate == default)
            throw new DomainValidationException("ReleaseDate", "Release date is required.");
        if (ReleaseDate.Date < manufacturerFoundedDate.Date)
            throw new DomainValidationException("ReleaseDate", "Release date cannot be before the manufacturer was founded.");
        if (DiscontinuedDate.HasValue && DiscontinuedDate.Value.Date < ReleaseDate.Date)
            throw new DomainValidationException("DiscontinuedDate", "Discontinuation date cannot be before the release date.");
    }
}