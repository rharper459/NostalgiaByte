using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NostalgiaByte.DAO;

namespace NostalgiaByte.DAL.Configurations;

internal sealed class ManufacturerConfiguration : IEntityTypeConfiguration<Manufacturer>
{
    public void Configure(EntityTypeBuilder<Manufacturer> builder)
    {
        builder.ToTable("Manufacturers");
        builder.HasKey(manufacturer => manufacturer.Id);

        builder.Property(manufacturer => manufacturer.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(manufacturer => manufacturer.CountryOfOrigin)
            .HasColumnName("CountryofOrigin")
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(manufacturer => manufacturer.Name)
            .IsUnique();
    }
}