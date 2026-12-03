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
        var request = new GameConsoleDetails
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
    public async Task GetByIdAsync_ExistingConsole_ReturnsMappedDetails()
    {
        var released = new DateTime(1980, 1, 1);
        var consoles = new Mock<IGameConsoleRepository>();
        consoles.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GameConsole { Id = 1, Name = "Console", ManufacturerID = 2, ReleaseDate = released });
        var service = new GameConsoleService(consoles.Object, Mock.Of<IManufacturerRepository>());

        var result = await service.GetByIdAsync(1, default);

        Assert.Equal(1, result.Id);
        Assert.Equal("Console", result.Name);
        Assert.Equal(2, result.ManufacturerID);
        Assert.Equal(released, result.ReleaseDate);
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

        await service.UpdateAsync(1, new GameConsoleDetails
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

        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.UpdateAsync(42, new GameConsoleDetails(), default));

        consoles.Verify(repository => repository.UpdateAsync(It.IsAny<GameConsole>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ExistingConsole_DeletesConsole()
    {
        var consoles = new Mock<IGameConsoleRepository>();
        consoles.Setup(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var service = new GameConsoleService(consoles.Object, Mock.Of<IManufacturerRepository>());

        await service.DeleteAsync(42, default);

        consoles.Verify(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_MissingConsole_ThrowsNotFound()
    {
        var consoles = new Mock<IGameConsoleRepository>();
        consoles.Setup(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var service = new GameConsoleService(consoles.Object, Mock.Of<IManufacturerRepository>());

        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.DeleteAsync(42, default));
    }
}