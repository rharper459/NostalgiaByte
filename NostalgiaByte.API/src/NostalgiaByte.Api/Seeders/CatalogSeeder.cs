using Microsoft.EntityFrameworkCore;
using NostalgiaByte.DAL.Data;
using NostalgiaByte.DAO;

namespace NostalgiaByte.Api.Seeders;

public sealed class CatalogSeeder(ApplicationDbContext dbContext)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var manufacturers = new[]
        {
            new Manufacturer { Name = "Nintendo", CountryOfOrigin = "Japan", FoundedDate = new DateTime(1889, 9, 23) },
            new Manufacturer { Name = "Sega", CountryOfOrigin = "Japan", FoundedDate = new DateTime(1960, 6, 3) },
            new Manufacturer { Name = "Sony", CountryOfOrigin = "Japan", FoundedDate = new DateTime(1946, 5, 7) }
        };

        foreach (var seed in manufacturers)
        {
            var manufacturer = await dbContext.Manufacturers.SingleOrDefaultAsync(item => item.Name == seed.Name, cancellationToken);
            if (manufacturer is null)
            {
                manufacturer = seed;
                dbContext.Manufacturers.Add(manufacturer);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            if (manufacturer.IsDeleted)
                continue;

            var location = seed.Name switch
            {
                "Nintendo" => new ManufacturerLocation { ManufacturerId = manufacturer.Id, Name = "Nintendo Headquarters, Kyoto", Latitude = 34.969722m, Longitude = 135.756194m, IsPrimary = true, Description = "11-1 Hokotate-cho, Kamitoba, Minami-ku, Kyoto, Japan." },
                "Sega" => new ManufacturerLocation { ManufacturerId = manufacturer.Id, Name = "Sega Headquarters, Tokyo", Latitude = 35.620000m, Longitude = 139.730000m, IsPrimary = true, Description = "Shinagawa, Tokyo, Japan. Coordinates indicate the approximate area." },
                _ => new ManufacturerLocation { ManufacturerId = manufacturer.Id, Name = "Sony Headquarters, Tokyo", Latitude = 35.629000m, Longitude = 139.740000m, IsPrimary = true, Description = "Konan, Minato, Tokyo, Japan. Coordinates indicate the approximate area." }
            };

            var locationExists = await dbContext.ManufacturerLocations.AnyAsync(item => item.ManufacturerId == manufacturer.Id &&
                (item.Name == location.Name || (item.IsPrimary && item.ValidToDate == null && item.DeletedAtUtc == null)), cancellationToken);
            if (!locationExists)
                dbContext.ManufacturerLocations.Add(location);

            var consoles = seed.Name switch
            {
                "Nintendo" => new[]
                {
                    new GameConsole { Name = "Nintendo Entertainment System", ManufacturerId = manufacturer.Id, ReleaseDate = new DateTime(1983, 7, 15), ConsoleGeneration = 3, UnitsSold = 61910000, DiscontinuedDate = new DateTime(2003, 9, 25), Description = "Launched in Japan as the Family Computer; sales include Famicom and NES. Discontinuation date refers to the final Japanese Famicom production." },
                    new GameConsole { Name = "Super Nintendo Entertainment System", ManufacturerId = manufacturer.Id, ReleaseDate = new DateTime(1990, 11, 21), ConsoleGeneration = 4, UnitsSold = 49100000, DiscontinuedDate = new DateTime(2003, 9, 25), Description = "Launched in Japan as the Super Famicom; sales include both regional versions. Discontinuation date refers to Japanese Super Famicom production." },
                    new GameConsole { Name = "Nintendo 64", ManufacturerId = manufacturer.Id, ReleaseDate = new DateTime(1996, 6, 23), ConsoleGeneration = 5, UnitsSold = 32930000, Description = "Nintendo's cartridge-based 64-bit home console." },
                    new GameConsole { Name = "Nintendo GameCube", ManufacturerId = manufacturer.Id, ReleaseDate = new DateTime(2001, 9, 14), ConsoleGeneration = 6, UnitsSold = 21740000, Description = "Nintendo's optical-disc home console." },
                    new GameConsole { Name = "Wii", ManufacturerId = manufacturer.Id, ReleaseDate = new DateTime(2006, 11, 19), ConsoleGeneration = 7, UnitsSold = 101630000, Description = "A home console known for its motion-sensitive Wii Remote." },
                    new GameConsole { Name = "Wii U", ManufacturerId = manufacturer.Id, ReleaseDate = new DateTime(2012, 11, 18), ConsoleGeneration = 8, UnitsSold = 13560000, DiscontinuedDate = new DateTime(2017, 1, 31), Description = "A home console with a touchscreen GamePad controller. Discontinuation date is the announcement that production had ended." },
                    new GameConsole { Name = "Nintendo Switch", ManufacturerId = manufacturer.Id, ReleaseDate = new DateTime(2017, 3, 3), ConsoleGeneration = 8, UnitsSold = 157200000, Description = "A hybrid home and handheld console. Nintendo's lifetime sales as of 30 September 2026." }
                },
                "Sega" => new[]
                {
                    new GameConsole { Name = "Sega Saturn", ManufacturerId = manufacturer.Id, ReleaseDate = new DateTime(1994, 11, 22), ConsoleGeneration = 5, UnitsSold = 9260000, Description = "Sega's fifth-generation home console; reported lifetime sales." },
                    new GameConsole { Name = "Dreamcast", ManufacturerId = manufacturer.Id, ReleaseDate = new DateTime(1998, 11, 27), ConsoleGeneration = 6, UnitsSold = 9130000, DiscontinuedDate = new DateTime(2001, 3, 31), Description = "Sega's final major home console; reported lifetime sales." }
                },
                _ => new[]
                {
                    new GameConsole { Name = "PlayStation", ManufacturerId = manufacturer.Id, ReleaseDate = new DateTime(1994, 12, 3), ConsoleGeneration = 5, UnitsSold = 102000000, DiscontinuedDate = new DateTime(2006, 3, 23), Description = "Sony reports over 102 million PlayStation consoles sold worldwide between 1994 and 2006." },
                    new GameConsole { Name = "PlayStation 2", ManufacturerId = manufacturer.Id, ReleaseDate = new DateTime(2000, 3, 4), ConsoleGeneration = 6, UnitsSold = 160000000, DiscontinuedDate = new DateTime(2013, 1, 4), Description = "Sony's DVD-capable home console; Sony reported over 160 million sold worldwide in 2024. Discontinuation date is the announcement that production had ended." }
                }
            };

            foreach (var console in consoles)
            {
                if (!await dbContext.GameConsoles.AnyAsync(item => item.Name == console.Name, cancellationToken))
                    dbContext.GameConsoles.Add(console);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}