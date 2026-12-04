using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NostalgiaByte.DAO;

namespace NostalgiaByte.DAL.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<GameConsole> GameConsoles => Set<GameConsole>();
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    public DbSet<ManufacturerLocation> ManufacturerLocations => Set<ManufacturerLocation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        modelBuilder.Entity<Manufacturer>().HasQueryFilter(entity => entity.DeletedAtUtc == null);
        modelBuilder.Entity<GameConsole>().HasQueryFilter(entity => entity.DeletedAtUtc == null);
        modelBuilder.Entity<ManufacturerLocation>().HasQueryFilter(entity => entity.DeletedAtUtc == null);
    }
}
