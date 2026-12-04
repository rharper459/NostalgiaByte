using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NostalgiaByte.DAO;

namespace NostalgiaByte.DAL.Configurations;

internal sealed class ManufacturerLocationConfiguration : IEntityTypeConfiguration<ManufacturerLocation>
{
    public void Configure(EntityTypeBuilder<ManufacturerLocation> builder)
    {
        builder.ToTable("ManufacturerLocations");
        builder.HasKey(location => location.Id);

        builder.Property(location => location.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(location => location.Latitude)
            .IsRequired()
            .HasPrecision(8, 6);

        builder.Property(location => location.Longitude)
            .IsRequired()
            .HasPrecision(9, 6);

        builder.Property(location => location.ManufacturerId)
            .HasColumnName("ManufacturerID")
            .IsRequired();

        builder.Property(location => location.Description)
            .HasMaxLength(2000);

        builder.HasOne<Manufacturer>()
            .WithMany()
            .HasForeignKey(location => location.ManufacturerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(location => location.ManufacturerId);

        builder.HasIndex(location => new
        {
            location.ManufacturerId,
            location.IsPrimary
        })
        .HasFilter("[IsPrimary] = 1 AND [ValidToDate] IS NULL AND [DeletedAtUtc] IS NULL")
        .IsUnique();
    }
}