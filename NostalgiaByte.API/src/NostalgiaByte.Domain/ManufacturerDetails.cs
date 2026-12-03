namespace NostalgiaByte.Domain;

public sealed record ManufacturerDetails(
    string Name,
    string CountryOfOrigin,
    DateTime FoundedDate,
    DateTime? NoLongerActiveDate)
{
    public void ValidateDates()
    {
        if (FoundedDate == default)
            throw new DomainValidationException("FoundedDate", "Founding date is required.");
        if (NoLongerActiveDate.HasValue && NoLongerActiveDate.Value.Date < FoundedDate.Date)
            throw new DomainValidationException("NoLongerActiveDate", "Closure date cannot be before the founding date.");
    }
}