using Moq;
using NostalgiaByte.Application.Exceptions;
using NostalgiaByte.Application.Services;
using NostalgiaByte.Application.Models;
using NostalgiaByte.Application.Repositories;
using NostalgiaByte.DAO;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Api.Tests;

public sealed class ManufacturerServiceTests
{
    [Fact]
    public async Task GetByIdAsync_ExistingManufacturer_ReturnsMappedDetails()
    {
        var founded = new DateTime(1900, 1, 1);
        var closed = new DateTime(2000, 1, 1);
        var manufacturers = new Mock<IManufacturerRepository>();
        manufacturers.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerReadModel(1, "Maker", "Japan", founded, closed, founded, closed, 3));
        var service = new ManufacturerService(manufacturers.Object, Mock.Of<IGameConsoleRepository>());

        var result = await service.GetByIdAsync(1, default);

        Assert.Equal("Maker", result.Name);
        Assert.False(result.IsActive);
        Assert.Equal(3, result.TotalConsolesCount);
    }

    [Fact]
    public async Task GetByIdAsync_MissingManufacturer_ThrowsNotFound()
    {
        var manufacturers = new Mock<IManufacturerRepository>();
        var service = new ManufacturerService(manufacturers.Object, Mock.Of<IGameConsoleRepository>());

        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.GetByIdAsync(42, default));
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_TrimsNamesAndReturnsActiveManufacturer()
    {
        var manufacturers = new Mock<IManufacturerRepository>();
        var service = new ManufacturerService(manufacturers.Object, Mock.Of<IGameConsoleRepository>());
        var request = new ManufacturerDetails("  Maker  ", "  Japan  ", new DateTime(1900, 1, 1), null);

        var result = await service.CreateAsync(request, default);

        Assert.Equal("Maker", result.Name);
        Assert.Equal("Japan", result.CountryofOrigin);
        Assert.True(result.IsActive);
        Assert.Equal(0, result.TotalConsolesCount);
        manufacturers.Verify(repository => repository.CreateAsync(
            It.Is<Manufacturer>(manufacturer => manufacturer.Name == "Maker" && manufacturer.CountryofOrigin == "Japan"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DefaultFoundedDate_RejectsRequestWithoutSaving()
    {
        var manufacturers = new Mock<IManufacturerRepository>();
        var service = new ManufacturerService(manufacturers.Object, Mock.Of<IGameConsoleRepository>());

        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.CreateAsync(
            new ManufacturerDetails("Maker", "Japan", default, null), default));

        Assert.Equal("FoundedDate", exception.Field);
        manufacturers.Verify(repository => repository.CreateAsync(It.IsAny<Manufacturer>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_MissingManufacturer_ThrowsNotFoundWithoutSaving()
    {
        var manufacturers = new Mock<IManufacturerRepository>();
        var service = new ManufacturerService(manufacturers.Object, Mock.Of<IGameConsoleRepository>());

        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.UpdateAsync(42, new ManufacturerDetails("", "", default, null), default));

        manufacturers.Verify(repository => repository.UpdateAsync(It.IsAny<Manufacturer>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesAndTrimsManufacturer()
    {
        var manufacturer = new Manufacturer { Id = 1, Name = "Old", CountryofOrigin = "Japan" };
        var manufacturers = new Mock<IManufacturerRepository>();
        manufacturers.Setup(repository => repository.GetByIdForUpdateAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(manufacturer);
        var service = new ManufacturerService(manufacturers.Object, Mock.Of<IGameConsoleRepository>());

        await service.UpdateAsync(1, new ManufacturerDetails("  Maker  ", "  Japan  ", new DateTime(1900, 1, 1), null), default);

        Assert.Equal("Maker", manufacturer.Name);
        Assert.Equal("Japan", manufacturer.CountryofOrigin);
        manufacturers.Verify(repository => repository.UpdateAsync(manufacturer, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_FoundedAfterConsoleRelease_ThrowsValidationWithoutSaving()
    {
        var founded = new DateTime(2000, 1, 1);
        var manufacturer = new Manufacturer { Id = 1, Name = "Original", CountryofOrigin = "Japan" };
        var manufacturers = new Mock<IManufacturerRepository>();
        manufacturers.Setup(repository => repository.GetByIdForUpdateAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(manufacturer);
        var consoles = new Mock<IGameConsoleRepository>();
        consoles.Setup(repository => repository.HasReleaseBeforeAsync(1, founded, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var service = new ManufacturerService(manufacturers.Object, consoles.Object);

        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.UpdateAsync(
            1, new ManufacturerDetails("Changed", "Japan", founded, null), default));

        Assert.Equal("FoundedDate", exception.Field);
        Assert.Equal("Original", manufacturer.Name);
        manufacturers.Verify(repository => repository.UpdateAsync(It.IsAny<Manufacturer>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ActiveConsoles_ThrowsConflict()
    {
        var manufacturers = new Mock<IManufacturerRepository>();
        manufacturers.Setup(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerDeletionResult(ManufacturerDeletionStatus.HasActiveConsoles, 2));
        var service = new ManufacturerService(manufacturers.Object, Mock.Of<IGameConsoleRepository>());

        var exception = await Assert.ThrowsAsync<ManufacturerDeletionConflictException>(() => service.DeleteAsync(42, default));

        Assert.Contains("2 active console", exception.Message);
    }

    [Fact]
    public async Task DeleteAsync_MissingManufacturer_ThrowsNotFound()
    {
        var manufacturers = new Mock<IManufacturerRepository>();
        manufacturers.Setup(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerDeletionResult(ManufacturerDeletionStatus.NotFound, 0));
        var service = new ManufacturerService(manufacturers.Object, Mock.Of<IGameConsoleRepository>());

        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.DeleteAsync(42, default));
    }

    [Fact]
    public async Task DeleteAsync_ExistingManufacturer_Completes()
    {
        var manufacturers = new Mock<IManufacturerRepository>();
        manufacturers.Setup(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerDeletionResult(ManufacturerDeletionStatus.Deleted, 0));
        var service = new ManufacturerService(manufacturers.Object, Mock.Of<IGameConsoleRepository>());

        var exception = await Record.ExceptionAsync(() => service.DeleteAsync(42, default));

        Assert.Null(exception);
    }
}