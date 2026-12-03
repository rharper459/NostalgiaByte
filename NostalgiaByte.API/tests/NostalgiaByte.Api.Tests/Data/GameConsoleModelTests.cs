using Microsoft.EntityFrameworkCore;
using NostalgiaByte.DAL.Data;
using NostalgiaByte.DAO;

namespace NostalgiaByte.Api.Tests;

public sealed class GameConsoleModelTests
{
    [Fact]
    public void ConsoleNameIndex_IsUniqueOnlyForActiveRecords()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=localhost;Database=ModelOnly;Integrated Security=true;TrustServerCertificate=true")
            .Options;
        using var context = new ApplicationDbContext(options);

        // Act: Invokes the method under test with the arranged parameters.
        var index = context.Model.FindEntityType(typeof(GameConsole))!.GetIndexes()
            .Single(candidate => candidate.Properties.Count == 1 && candidate.Properties[0].Name == nameof(GameConsole.Name));

        // Assert: Verifies that the action of the method under test behaves as expected.
        Assert.True(index.IsUnique);
        Assert.Equal("[DeletedAtUtc] IS NULL", index.GetFilter());
    }
}