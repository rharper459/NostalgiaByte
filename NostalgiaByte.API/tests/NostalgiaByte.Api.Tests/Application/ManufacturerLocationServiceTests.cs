using Moq;
using NostalgiaByte.Application.Exceptions;
using NostalgiaByte.Application.Services;
using NostalgiaByte.Application.Models;
using NostalgiaByte.Application.Repositories;
using NostalgiaByte.DAO;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Api.Tests;

public sealed class ManufacturerLocationServiceTests
{
    private readonly Mock<IManufacturerRepository> manufacturers = new();
    private readonly Mock<IManufacturerLocationRepository> locations = new();

    public ManufacturerLocationServiceTests()
    {
        var founded = new DateTime(1900, 1, 1);
        manufacturers.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerReadModel(1, "Maker", "Japan", founded, null, founded, founded, 0));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("   ", null)]
    [InlineData("  Headquarters  ", "Headquarters")]
    public async Task CreateAsync_ValidRequest_NormalizesNameAndDescription(string? description, string? expectedDescription)
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = CreateService();

        // Act: Invokes the method under test with the arranged parameters.
        var result = await service.CreateAsync(new ManufacturerLocationDetails
        {
            ManufacturerId = 1, Name = "  Office  ", Description = description
        }, default);

        // Assert: Verifies that the action of the method under test behaves as expected.
        Assert.Equal("Office", result.Name);
        Assert.Equal("Maker", result.ManufacturerName);
        Assert.Equal(expectedDescription, result.Description);
        locations.Verify(repository => repository.CreateAsync(
            It.Is<ManufacturerLocation>(location => location.Name == "Office" && location.Description == expectedDescription),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_NonPrimaryLocation_DoesNotCheckForExistingPrimary()
    {
        // Arrange
        var service = CreateService();

        // Act
        await service.CreateAsync(new ManufacturerLocationDetails { ManufacturerId = 1, Name = "Office" }, default);

        // Assert
        locations.Verify(repository => repository.HasCurrentPrimaryAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_MissingLocation_ThrowsNotFoundWithoutSaving()
    {
        // Arrange
        var service = CreateService();

        // Act and Assert
        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.UpdateAsync(42, new ManufacturerLocationDetails(), default));

        locations.Verify(repository => repository.UpdateAsync(It.IsAny<ManufacturerLocation>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesAndNormalizesLocation()
    {
        // Arrange
        var location = new ManufacturerLocation { Id = 1, ManufacturerId = 1, Name = "Old" };
        locations.Setup(repository => repository.GetByIdForUpdateAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(location);
        var service = CreateService();

        // Act
        await service.UpdateAsync(1, new ManufacturerLocationDetails
        {
            ManufacturerId = 1, Name = "  Office  ", Latitude = 90, Longitude = -180, Description = "  Details  "
        }, default);

        // Assert
        Assert.Equal("Office", location.Name);
        Assert.Equal(90m, location.Latitude);
        Assert.Equal(-180m, location.Longitude);
        Assert.Equal("Details", location.Description);
        locations.Verify(repository => repository.UpdateAsync(location, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ExistingLocation_DeletesLocation()
    {
        // Arrange
        locations.Setup(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var service = CreateService();

        // Act
        await service.DeleteAsync(42, default);

        // Assert
        locations.Verify(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_MissingLocation_ThrowsNotFound()
    {
        // Arrange
        locations.Setup(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var service = CreateService();

        // Act and Assert
        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.DeleteAsync(42, default));
    }

    [Fact]
    public async Task GetByIdAsync_MissingLocation_ThrowsNotFound()
    {
        // Arrange
        var service = CreateService();

        // Act and Assert
        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.GetByIdAsync(42, default));
    }

    [Fact]
    public async Task GetByIdAsync_ExistingLocation_ReturnsMappedDetails()
    {
        // Arrange
        locations.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerLocationReadModel(1, 1, "Maker", 2, "Office", 51, -1, false, null, null, null, default, default));
        var service = CreateService();

        // Act
        var result = await service.GetByIdAsync(1, default);

        // Assert
        Assert.Equal(1, result.Id);
        Assert.Equal(1, result.ManufacturerId);
        Assert.Equal("Maker", result.ManufacturerName);
        Assert.Equal(2, result.TotalConsolesCount);
        Assert.Equal("Office", result.Name);
        Assert.Equal(51m, result.Latitude);
        Assert.Equal(-1m, result.Longitude);
    }

    [Fact]
    public async Task CreateAsync_MissingManufacturer_RejectsRequestWithoutSaving()
    {
        // Arrange
        var service = CreateService();
        var request = new ManufacturerLocationDetails { ManufacturerId = 42, Name = "Office" };

        // Act
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.CreateAsync(request, default));

        // Assert
        Assert.Equal("ManufacturerId", exception.Field);
        locations.Verify(repository => repository.CreateAsync(It.IsAny<ManufacturerLocation>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_MissingManufacturer_RejectsRequestWithoutSaving()
    {
        // Arrange
        locations.Setup(repository => repository.GetByIdForUpdateAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerLocation { Id = 7, ManufacturerId = 1, Name = "Office" });
        var service = CreateService();
        var request = new ManufacturerLocationDetails { ManufacturerId = 42, Name = "Office" };

        // Act
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.UpdateAsync(7, request, default));

        // Assert
        Assert.Equal("ManufacturerId", exception.Field);
        locations.Verify(repository => repository.UpdateAsync(It.IsAny<ManufacturerLocation>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private ManufacturerLocationService CreateService() => new(locations.Object, manufacturers.Object, new TestManufacturerWriteCoordinator());
}