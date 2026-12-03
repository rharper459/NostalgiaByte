using Moq;
using NostalgiaByte.Api.Contracts.ManufacturerLocation;
using NostalgiaByte.Api.Services;
using NostalgiaByte.DAL.Repositories;
using NostalgiaByte.DAO;

namespace NostalgiaByte.Api.Tests;

public sealed class ManufacturerLocationServiceTests
{
    [Theory]
    [InlineData(null, null)]
    [InlineData("   ", null)]
    [InlineData("  Headquarters  ", "Headquarters")]
    public async Task CreateAsync_ValidRequest_NormalizesNameAndDescription(string? description, string? expectedDescription)
    {
        var locations = new Mock<IManufacturerLocationRepository>();
        var service = new ManufacturerLocationService(locations.Object);

        var result = await service.CreateAsync(new CreateManufacturerLocationRequest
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
        var service = new ManufacturerLocationService(locations.Object);

        await service.CreateAsync(new CreateManufacturerLocationRequest { ManufacturerID = 1, Name = "Office" }, default);

        locations.Verify(repository => repository.HasCurrentPrimaryAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_MissingLocation_ThrowsNotFoundWithoutSaving()
    {
        var locations = new Mock<IManufacturerLocationRepository>();
        var service = new ManufacturerLocationService(locations.Object);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.UpdateAsync(42, new UpdateManufacturerLocationRequest(), default));

        locations.Verify(repository => repository.UpdateAsync(It.IsAny<ManufacturerLocation>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_UpdatesAndNormalizesLocation()
    {
        var location = new ManufacturerLocation { Id = 1, ManufacturerID = 1, Name = "Old" };
        var locations = new Mock<IManufacturerLocationRepository>();
        locations.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(location);
        var service = new ManufacturerLocationService(locations.Object);

        await service.UpdateAsync(1, new UpdateManufacturerLocationRequest
        {
            ManufacturerID = 1, Name = "  Office  ", Latitude = 90, Longitude = -180, Description = "  Details  "
        }, default);

        Assert.Equal("Office", location.Name);
        Assert.Equal(90m, location.Latitude);
        Assert.Equal(-180m, location.Longitude);
        Assert.Equal("Details", location.Description);
        locations.Verify(repository => repository.UpdateAsync(location, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeleteAsync_RepositoryOutcome_ReportsWhetherLocationExists(bool deleted)
    {
        var locations = new Mock<IManufacturerLocationRepository>();
        locations.Setup(repository => repository.DeleteAsync(42, It.IsAny<CancellationToken>())).ReturnsAsync(deleted);
        var service = new ManufacturerLocationService(locations.Object);

        var exception = await Record.ExceptionAsync(() => service.DeleteAsync(42, default));

        Assert.Equal(deleted ? null : typeof(KeyNotFoundException), exception?.GetType());
    }
}