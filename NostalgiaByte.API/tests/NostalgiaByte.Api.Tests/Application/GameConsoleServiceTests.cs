using Moq;
using NostalgiaByte.Application.Exceptions;
using NostalgiaByte.Application.Services;
using NostalgiaByte.Application.Models;
using NostalgiaByte.Application.Repositories;
using NostalgiaByte.DAO;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Api.Tests;

public sealed class GameConsoleServiceTests
{
    private readonly Mock<IGameConsoleRepository> consoles = new();
    private readonly Mock<IManufacturerRepository> manufacturers = new();

    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("   ", null)]
    [InlineData("  Description  ", "Description")]
    public async Task CreateAsync_ValidRequest_NormalizesNameAndDescription(string? description, string? expectedDescription)
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var founded = new DateTime(1900, 1, 1);
        manufacturers.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerReadModel(1, "Maker", "Japan", founded, null, founded, founded, 0));
        var service = CreateService();
        var request = new GameConsoleDetails
        {
            Name = "  Console  ",
            ManufacturerId = 1,
            ReleaseDate = founded,
            Description = description
        };

        // Act: Invokes the method under test with the arranged parameters.
        var result = await service.CreateAsync(request, default);

        // Assert: Verifies that the action of the method under test behaves as expected.
        Assert.Equal("Console", result.Name);
        Assert.Equal(expectedDescription, result.Description);
        consoles.Verify(repository => repository.CreateAsync(
            It.Is<GameConsole>(console => console.Name == "Console" && console.Description == expectedDescription),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DefaultReleaseDate_RejectsRequestWithoutSaving()
    {
        // Arrange
        var founded = new DateTime(1900, 1, 1);
        manufacturers.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerReadModel(1, "Maker", "Japan", founded, null, founded, founded, 0));
        var service = CreateService();
        var request = new GameConsoleDetails
        {
            Name = "Console",
            ManufacturerId = 1,
            ReleaseDate = default,
        };

        // Act
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.CreateAsync(request, default));

        // Assert
        Assert.Equal("ReleaseDate", exception.Field);
        Assert.Equal("Release date is required.", exception.Message);
        consoles.Verify(repository => repository.CreateAsync(It.IsAny<GameConsole>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_MissingConsole_ThrowsNotFound()
    {
        // Arrange
        var service = CreateService();

        // Act and Assert
        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.GetByIdAsync(42, default));
    }

    [Fact]
    public async Task GetByIdAsync_ExistingConsole_ReturnsMappedDetails()
    {
        // Arrange
        var released = new DateTime(1980, 1, 1);
        consoles.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GameConsole { Id = 1, Name = "Console", ManufacturerId = 2, ReleaseDate = released });
        var service = CreateService();

        // Act
        var result = await service.GetByIdAsync(1, default);

        // Assert
        Assert.Equal(1, result.Id);
        Assert.Equal("Console", result.Name);
        Assert.Equal(2, result.ManufacturerId);
        Assert.Equal(released, result.ReleaseDate);
    }

    [Fact]
    public async Task GetAllAsync_EmptyRepository_ReturnsEmptyList()
    {
        // Arrange
        consoles.Setup(repository => repository.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<GameConsole>());
        var service = CreateService();

        // Act
        var result = await service.GetAllAsync(default);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesAndNormalizesConsole()
    {
        // Arrange
        var founded = new DateTime(1900, 1, 1);
        var console = new GameConsole { Id = 1, Name = "Old", ManufacturerId = 1, ReleaseDate = founded };
        consoles.Setup(repository => repository.GetByIdForUpdateAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(console);
        manufacturers.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerReadModel(1, "Maker", "Japan", founded, null, founded, founded, 0));
        var service = CreateService();

        // Act
        await service.UpdateAsync(1, new GameConsoleDetails
        {
            Name = "  New  ", ManufacturerId = 1, ReleaseDate = founded, Description = "  Details  "
        }, default);

        // Assert
        Assert.Equal("New", console.Name);
        Assert.Equal("Details", console.Description);
        consoles.Verify(repository => repository.UpdateAsync(console, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_MissingConsole_ThrowsNotFoundWithoutSaving()
    {
        // Arrange
        var service = CreateService();

        // Act and Assert
        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.UpdateAsync(42, new GameConsoleDetails(), default));

        consoles.Verify(repository => repository.UpdateAsync(It.IsAny<GameConsole>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ExistingConsole_DeletesConsole()
    {
        // Arrange
        consoles.Setup(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var service = CreateService();

        // Act
        await service.DeleteAsync(42, default);

        // Assert
        consoles.Verify(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_MissingConsole_ThrowsNotFound()
    {
        // Arrange
        consoles.Setup(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var service = CreateService();

        // Act and Assert
        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.DeleteAsync(42, default));
    }

    private GameConsoleService CreateService() => new(consoles.Object, manufacturers.Object, new TestManufacturerWriteCoordinator());
}