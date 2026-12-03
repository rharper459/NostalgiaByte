namespace NostalgiaByte.DAO
{
    public sealed class Manufacturer : AuditableEntity
    {
        public required string Name { get; set; }
        public required string CountryOfOrigin { get; set; }
        public DateTime FoundedDate { get; set; }
        public DateTime? NoLongerActiveDate { get; set; }
        public bool IsActive => !NoLongerActiveDate.HasValue;
    }
}