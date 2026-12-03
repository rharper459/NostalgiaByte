using Microsoft.EntityFrameworkCore;
using Moq;
using NostalgiaByte.Api.Contracts.GameConsole;
using NostalgiaByte.Api.Exceptions;
using NostalgiaByte.Api.Services;
using NostalgiaByte.DAL.Data;
using NostalgiaByte.DAL.ReadModels;
using NostalgiaByte.DAL.Repositories;
using NostalgiaByte.DAO;

namespace NostalgiaByte.Api.Tests;

public sealed class GameConsoleServiceTests
{
    [Fact]
    public void ConsoleNameIndex_IsUniqueOnlyForActiveRecords()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=localhost;Database=ModelOnly;Integrated Security=true;TrustServerCertificate=true")
            .Options;
        using var context = new ApplicationDbContext(options);
        var index = context.Model.FindEntityType(typeof(GameConsole))!.GetIndexes()
            .Single(candidate => candidate.Properties.Count == 1 && candidate.Properties[0].Name == nameof(GameConsole.Name));

        Assert.True(index.IsUnique);
        Assert.Equal("[DeletedAtUtc] IS NULL", index.GetFilter());
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("   ", null)]
    [InlineData("  Description  ", "Description")]
    public async Task CreateAsync_ValidRequest_NormalizesNameAndDescription(string? description, string? expectedDescription)
    {
        var founded = new DateTime(1900, 1, 1);
        var consoles = new Mock<IGameConsoleRepository>();
        var manufacturers = new Mock<IManufacturerRepository>();
        manufacturers.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerReadModel(1, "Maker", "Japan", founded, null, founded, founded, 0));
        var service = new GameConsoleService(consoles.Object, manufacturers.Object);
        var request = new CreateGameConsoleRequest
        {
            Name = "  Console  ",
            ManufacturerID = 1,
            ReleaseDate = founded,
            Description = description
        };

        var result = await service.CreateAsync(request, default);

        Assert.Equal("Console", result.Name);
        Assert.Equal(expectedDescription, result.Description);
        consoles.Verify(repository => repository.CreateAsync(
            It.Is<GameConsole>(console => console.Name == "Console" && console.Description == expectedDescription),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_MissingConsole_ThrowsNotFound()
    {
        var consoles = new Mock<IGameConsoleRepository>();
        var service = new GameConsoleService(consoles.Object, Mock.Of<IManufacturerRepository>());

        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.GetByIdAsync(42, default));
    }

    [Fact]
    public async Task GetAllAsync_EmptyRepository_ReturnsEmptyList()
    {
        var consoles = new Mock<IGameConsoleRepository>();
        consoles.Setup(repository => repository.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<GameConsole>());
        var service = new GameConsoleService(consoles.Object, Mock.Of<IManufacturerRepository>());

        var result = await service.GetAllAsync(default);

        Assert.Empty(result);
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesAndNormalizesConsole()
    {
        var founded = new DateTime(1900, 1, 1);
        var console = new GameConsole { Id = 1, Name = "Old", ManufacturerID = 1, ReleaseDate = founded };
        var consoles = new Mock<IGameConsoleRepository>();
        consoles.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(console);
        var manufacturers = new Mock<IManufacturerRepository>();
        manufacturers.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerReadModel(1, "Maker", "Japan", founded, null, founded, founded, 0));
        var service = new GameConsoleService(consoles.Object, manufacturers.Object);

        await service.UpdateAsync(1, new UpdateGameConsoleRequest
        {
            Name = "  New  ", ManufacturerID = 1, ReleaseDate = founded, Description = "  Details  "
        }, default);

        Assert.Equal("New", console.Name);
        Assert.Equal("Details", console.Description);
        consoles.Verify(repository => repository.UpdateAsync(console, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_MissingConsole_ThrowsNotFoundWithoutSaving()
    {
        var consoles = new Mock<IGameConsoleRepository>();
        var service = new GameConsoleService(consoles.Object, Mock.Of<IManufacturerRepository>());

        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.UpdateAsync(42, new UpdateGameConsoleRequest(), default));

        consoles.Verify(repository => repository.UpdateAsync(It.IsAny<GameConsole>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeleteAsync_RepositoryOutcome_ReportsWhetherConsoleExists(bool deleted)
    {
        var consoles = new Mock<IGameConsoleRepository>();
        consoles.Setup(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>())).ReturnsAsync(deleted);
        var service = new GameConsoleService(consoles.Object, Mock.Of<IManufacturerRepository>());

        var exception = await Record.ExceptionAsync(() => service.DeleteAsync(42, default));

        Assert.Equal(deleted ? null : typeof(ResourceNotFoundException), exception?.GetType());
    }
}