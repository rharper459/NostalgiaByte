using Moq;
using NostalgiaByte.Application.Exceptions;
using NostalgiaByte.Application.Services;
using NostalgiaByte.Application.Models;
using NostalgiaByte.Application.Repositories;
using NostalgiaByte.DAO;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Api.Tests;

public sealed class DomainValidationTests
{
    private static readonly DateTime Founded = new(1900, 1, 1);
    private static readonly DateTime Released = new(1980, 1, 1);
    private readonly Mock<IGameConsoleRepository> consoles = new();
    private readonly Mock<IManufacturerRepository> manufacturers = new();
    private readonly Mock<IManufacturerLocationRepository> locations = new();

    public DomainValidationTests()
    {
        manufacturers.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerReadModel(1, "Maker", "Japan", Founded, null, Founded, Founded, 0));
        manufacturers.Setup(repository => repository.GetByIdForUpdateAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Manufacturer { Id = 1, Name = "Maker", CountryOfOrigin = "Japan", FoundedDate = Founded });
        consoles.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GameConsole { Id = 1, Name = "Console", ManufacturerId = 1, ReleaseDate = Released });
        consoles.Setup(repository => repository.GetByIdForUpdateAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GameConsole { Id = 1, Name = "Console", ManufacturerId = 1, ReleaseDate = Released });
        locations.Setup(repository => repository.GetByIdForUpdateAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerLocation { Id = 1, ManufacturerId = 1, Name = "Office" });
    }

    [Theory]
    [InlineData("ReleaseDate")]
    [InlineData("DiscontinuedDate")]
    public async Task CreateConsole_InvalidDates_RejectsRequestWithoutSaving(string expectedField)
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var service = new GameConsoleService(consoles.Object, manufacturers.Object, new TestManufacturerWriteCoordinator());
        var request = InvalidConsoleDates(expectedField);

        // Act: Invokes the method under test with the arranged parameters.
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.CreateAsync(request, default));

        // Assert: Verifies that the action of the method under test behaves as expected.
        Assert.Equal(expectedField, exception.Field);
        consoles.Verify(repository => repository.CreateAsync(It.IsAny<GameConsole>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("ReleaseDate")]
    [InlineData("DiscontinuedDate")]
    public async Task UpdateConsole_InvalidDates_RejectsRequestWithoutSaving(string expectedField)
    {
        // Arrange
        var service = new GameConsoleService(consoles.Object, manufacturers.Object, new TestManufacturerWriteCoordinator());
        var request = InvalidConsoleDates(expectedField);

        // Act
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.UpdateAsync(1, request, default));

        // Assert
        Assert.Equal(expectedField, exception.Field);
        consoles.Verify(repository => repository.UpdateAsync(It.IsAny<GameConsole>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateManufacturer_ClosureBeforeFounding_RejectsRequestWithoutSaving()
    {
        // Arrange
        var service = new ManufacturerService(manufacturers.Object, consoles.Object);
        var request = new ManufacturerDetails("Maker", "Japan", Founded, Founded.AddDays(-1));

        // Act
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.CreateAsync(request, default));

        // Assert
        Assert.Equal("NoLongerActiveDate", exception.Field);
        manufacturers.Verify(repository => repository.CreateAsync(It.IsAny<Manufacturer>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateManufacturer_ClosureBeforeFounding_RejectsRequestWithoutSaving()
    {
        // Arrange
        var service = new ManufacturerService(manufacturers.Object, consoles.Object);
        var request = new ManufacturerDetails("Maker", "Japan", Founded, Founded.AddDays(-1));

        // Act
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.UpdateAsync(1, request, default));

        // Assert
        Assert.Equal("NoLongerActiveDate", exception.Field);
        manufacturers.Verify(repository => repository.UpdateAsync(It.IsAny<Manufacturer>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ManufacturerFoundingChangeCannotInvalidateExistingConsole()
    {
        // Arrange
        consoles.Setup(repository => repository.HasReleaseBeforeAsync(1, It.IsAny<DateTime>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var service = new ManufacturerService(manufacturers.Object, consoles.Object);

        // Act
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.UpdateAsync(1,
            new ManufacturerDetails("Maker", "Japan", Released.AddDays(1), null), default));

        // Assert
        Assert.Equal("FoundedDate", exception.Field);
        manufacturers.Verify(repository => repository.UpdateAsync(It.IsAny<Manufacturer>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateConsole_SameDayDates_SavesConsole()
    {
        // Arrange
        var service = new GameConsoleService(consoles.Object, manufacturers.Object, new TestManufacturerWriteCoordinator());
        var request = new GameConsoleDetails { Name = "Console", ManufacturerId = 1, ReleaseDate = Founded, DiscontinuedDate = Founded };

        // Act
        await service.CreateAsync(request, default);

        // Assert
        consoles.Verify(repository => repository.CreateAsync(It.IsAny<GameConsole>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateManufacturer_SameDayDates_SavesManufacturer()
    {
        // Arrange
        var service = new ManufacturerService(manufacturers.Object, consoles.Object);
        var request = new ManufacturerDetails("Maker", "Japan", Founded, Founded);

        // Act
        await service.CreateAsync(request, default);

        // Assert
        manufacturers.Verify(repository => repository.CreateAsync(It.IsAny<Manufacturer>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ConsoleRequiresAnExistingManufacturer()
    {
        // Arrange
        var service = new GameConsoleService(consoles.Object, manufacturers.Object, new TestManufacturerWriteCoordinator());

        // Act
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.CreateAsync(
            new GameConsoleDetails { Name = "Console", ManufacturerId = 2, ReleaseDate = Released }, default));

        // Assert
        Assert.Equal("ManufacturerId", exception.Field);
        consoles.Verify(repository => repository.CreateAsync(It.IsAny<GameConsole>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateLocation_EndBeforeStart_RejectsRequestWithoutSaving()
    {
        // Arrange
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object, new TestManufacturerWriteCoordinator());
        var request = new ManufacturerLocationDetails { Name = "Office", ManufacturerId = 1, ValidFromDate = Founded, ValidToDate = Founded.AddDays(-1) };

        // Act
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.CreateAsync(request, default));

        // Assert
        Assert.Equal("ValidToDate", exception.Field);
        locations.Verify(repository => repository.CreateAsync(It.IsAny<ManufacturerLocation>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateLocation_EndBeforeStart_RejectsRequestWithoutSaving()
    {
        // Arrange
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object, new TestManufacturerWriteCoordinator());
        var request = new ManufacturerLocationDetails { Name = "Office", ManufacturerId = 1, ValidFromDate = Founded, ValidToDate = Founded.AddDays(-1) };

        // Act
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.UpdateAsync(1, request, default));

        // Assert
        Assert.Equal("ValidToDate", exception.Field);
        locations.Verify(repository => repository.UpdateAsync(It.IsAny<ManufacturerLocation>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateLocation_ExistingPrimary_RejectsRequestWithoutSaving()
    {
        // Arrange
        locations.Setup(repository => repository.HasCurrentPrimaryAsync(1, null, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object, new TestManufacturerWriteCoordinator());
        var request = new ManufacturerLocationDetails { Name = "Office", ManufacturerId = 1, IsPrimary = true };

        // Act
        var exception = await Assert.ThrowsAsync<ResourceConflictException>(() => service.CreateAsync(request, default));

        // Assert
        Assert.Equal("IsPrimary", exception.Field);
        locations.Verify(repository => repository.CreateAsync(It.IsAny<ManufacturerLocation>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateLocation_AnotherPrimaryExists_RejectsRequestWithoutSaving()
    {
        // Arrange
        locations.Setup(repository => repository.HasCurrentPrimaryAsync(1, 1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object, new TestManufacturerWriteCoordinator());
        var request = new ManufacturerLocationDetails { Name = "Office", ManufacturerId = 1, IsPrimary = true };

        // Act
        var exception = await Assert.ThrowsAsync<ResourceConflictException>(() => service.UpdateAsync(1, request, default));

        // Assert
        Assert.Equal("IsPrimary", exception.Field);
        locations.Verify(repository => repository.UpdateAsync(It.IsAny<ManufacturerLocation>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SameDayDatesAndHistoricalPrimaryAreAllowed()
    {
        // Arrange
        locations.Setup(repository => repository.HasCurrentPrimaryAsync(1, It.IsAny<int?>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object, new TestManufacturerWriteCoordinator());

        // Act
        await service.CreateAsync(new ManufacturerLocationDetails { Name = "Old office", ManufacturerId = 1, IsPrimary = true, ValidFromDate = Founded, ValidToDate = Founded }, default);

        // Assert
        locations.Verify(repository => repository.CreateAsync(It.IsAny<ManufacturerLocation>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdatingPrimaryExcludesThatLocationFromTheDuplicateCheck()
    {
        // Arrange
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object, new TestManufacturerWriteCoordinator());

        // Act
        await service.UpdateAsync(1, new ManufacturerLocationDetails { Name = "Office", ManufacturerId = 1, IsPrimary = true }, default);

        // Assert
        locations.Verify(repository => repository.HasCurrentPrimaryAsync(1, 1, It.IsAny<CancellationToken>()), Times.Once);
    }

    private static GameConsoleDetails InvalidConsoleDates(string expectedField)
    {
        var release = expectedField == "ReleaseDate" ? Founded.AddDays(-1) : Released;
        return new GameConsoleDetails
        {
            Name = "Console",
            ManufacturerId = 1,
            ReleaseDate = release,
            DiscontinuedDate = expectedField == "DiscontinuedDate" ? release.AddDays(-1) : null
        };
    }
}