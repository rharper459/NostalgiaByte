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
        var locations = new Mock<IManufacturerLocationRepository>();
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object);

        var result = await service.CreateAsync(new ManufacturerLocationDetails
        {
            ManufacturerID = 1, Name = "  Office  ", Description = description
        }, default);

        Assert.Equal("Office", result.Name);
        Assert.Equal(expectedDescription, result.Description);
        locations.Verify(repository => repository.CreateAsync(
            It.Is<ManufacturerLocation>(location => location.Name == "Office" && location.Description == expectedDescription),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_NonPrimaryLocation_DoesNotCheckForExistingPrimary()
    {
        var locations = new Mock<IManufacturerLocationRepository>();
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object);

        await service.CreateAsync(new ManufacturerLocationDetails { ManufacturerID = 1, Name = "Office" }, default);

        locations.Verify(repository => repository.HasCurrentPrimaryAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_MissingLocation_ThrowsNotFoundWithoutSaving()
    {
        var locations = new Mock<IManufacturerLocationRepository>();
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object);

        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.UpdateAsync(42, new ManufacturerLocationDetails(), default));

        locations.Verify(repository => repository.UpdateAsync(It.IsAny<ManufacturerLocation>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesAndNormalizesLocation()
    {
        var location = new ManufacturerLocation { Id = 1, ManufacturerID = 1, Name = "Old" };
        var locations = new Mock<IManufacturerLocationRepository>();
        locations.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(location);
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object);

        await service.UpdateAsync(1, new ManufacturerLocationDetails
        {
            ManufacturerID = 1, Name = "  Office  ", Latitude = 90, Longitude = -180, Description = "  Details  "
        }, default);

        Assert.Equal("Office", location.Name);
        Assert.Equal(90m, location.Latitude);
        Assert.Equal(-180m, location.Longitude);
        Assert.Equal("Details", location.Description);
        locations.Verify(repository => repository.UpdateAsync(location, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ExistingLocation_DeletesLocation()
    {
        var locations = new Mock<IManufacturerLocationRepository>();
        locations.Setup(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object);

        await service.DeleteAsync(42, default);

        locations.Verify(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_MissingLocation_ThrowsNotFound()
    {
        var locations = new Mock<IManufacturerLocationRepository>();
        locations.Setup(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object);

        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.DeleteAsync(42, default));
    }

    [Fact]
    public async Task GetByIdAsync_MissingLocation_ThrowsNotFound()
    {
        var locations = new Mock<IManufacturerLocationRepository>();
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object);

        await Assert.ThrowsAsync<ResourceNotFoundException>(() => service.GetByIdAsync(42, default));
    }

    [Fact]
    public async Task GetByIdAsync_ExistingLocation_ReturnsMappedDetails()
    {
        var locations = new Mock<IManufacturerLocationRepository>();
        locations.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerLocation { Id = 1, ManufacturerID = 1, Name = "Office", Latitude = 51, Longitude = -1 });
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object);

        var result = await service.GetByIdAsync(1, default);

        Assert.Equal(1, result.Id);
        Assert.Equal(1, result.ManufacturerID);
        Assert.Equal("Office", result.Name);
        Assert.Equal(51m, result.Latitude);
        Assert.Equal(-1m, result.Longitude);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SaveAsync_MissingManufacturer_RejectsRequestWithoutSaving(bool update)
    {
        var locations = new Mock<IManufacturerLocationRepository>();
        locations.Setup(repository => repository.GetByIdAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerLocation { Id = 7, ManufacturerID = 1, Name = "Office" });
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object);

        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => update
            ? service.UpdateAsync(7, new ManufacturerLocationDetails { ManufacturerID = 42, Name = "Office" }, default)
            : service.CreateAsync(new ManufacturerLocationDetails { ManufacturerID = 42, Name = "Office" }, default));

        Assert.Equal("ManufacturerID", exception.Field);
        locations.Verify(repository => repository.CreateAsync(It.IsAny<ManufacturerLocation>(), It.IsAny<CancellationToken>()), Times.Never);
        locations.Verify(repository => repository.UpdateAsync(It.IsAny<ManufacturerLocation>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}