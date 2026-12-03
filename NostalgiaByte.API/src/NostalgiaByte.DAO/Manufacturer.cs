namespace NostalgiaByte.DAO
{
    public sealed class Manufacturer
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string CountryOfOrigin { get; set; }
        public DateTime FoundedDate { get; set; }
        public DateTime? NoLongerActiveDate { get; set; }
        public bool IsActive => !NoLongerActiveDate.HasValue;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAtUtc { get; set; }
        public bool IsDeleted => DeletedAtUtc.HasValue;
    }
}