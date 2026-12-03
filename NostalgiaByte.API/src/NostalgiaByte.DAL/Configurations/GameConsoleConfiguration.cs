using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NostalgiaByte.DAO;

namespace NostalgiaByte.DAL.Configurations;

internal sealed class GameConsoleConfiguration : IEntityTypeConfiguration<GameConsole>
{
    public void Configure(EntityTypeBuilder<GameConsole> builder)
    {
        builder.ToTable("GameConsoles");
        builder.HasKey(console => console.Id);

        builder.Property(console => console.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(console => console.ManufacturerId)
            .HasColumnName("ManufacturerID")
            .IsRequired();

        builder.HasOne<Manufacturer>()
            .WithMany()
            .HasForeignKey(console => console.ManufacturerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(console => console.Description)
            .HasMaxLength(1000);

        builder.HasIndex(console => console.ManufacturerId);

        builder.HasIndex(console => console.Name)
            .HasFilter("[DeletedAtUtc] IS NULL")
            .IsUnique();
    }
}
