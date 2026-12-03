using Moq;
using NostalgiaByte.Api.Contracts.GameConsole;
using NostalgiaByte.Api.Contracts.Manufacturer;
using NostalgiaByte.Api.Contracts.ManufacturerLocation;
using NostalgiaByte.Api.Exceptions;
using NostalgiaByte.Api.Services;
using NostalgiaByte.DAL.ReadModels;
using NostalgiaByte.DAL.Repositories;
using NostalgiaByte.DAO;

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
            .ReturnsAsync(new Manufacturer { Id = 1, Name = "Maker", CountryofOrigin = "Japan", FoundedDate = Founded });
        consoles.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GameConsole { Id = 1, Name = "Console", ManufacturerID = 1, ReleaseDate = Released });
        locations.Setup(repository => repository.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerLocation { Id = 1, ManufacturerID = 1, Name = "Office" });
    }

    [Theory]
    [InlineData(false, "ReleaseDate")]
    [InlineData(true, "ReleaseDate")]
    [InlineData(false, "DiscontinuedDate")]
    [InlineData(true, "DiscontinuedDate")]
    public async Task ConsoleDatesAreValidatedOnCreateAndUpdate(bool update, string expectedField)
    {
        var release = expectedField == "ReleaseDate" ? Founded.AddDays(-1) : Released;
        var discontinued = expectedField == "DiscontinuedDate" ? release.AddDays(-1) : (DateTime?)null;
        var service = new GameConsoleService(consoles.Object, manufacturers.Object);

        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => update
            ? service.UpdateAsync(1, new UpdateGameConsoleRequest { Name = "Console", ManufacturerID = 1, ReleaseDate = release, DiscontinuedDate = discontinued }, default)
            : service.CreateAsync(new CreateGameConsoleRequest { Name = "Console", ManufacturerID = 1, ReleaseDate = release, DiscontinuedDate = discontinued }, default));

        Assert.Equal(expectedField, exception.Field);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ManufacturerClosureBeforeFoundingIsRejected(bool update)
    {
        var service = new ManufacturerService(manufacturers.Object, consoles.Object);
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => update
            ? service.UpdateAsync(1, new UpdateManufacturerRequest { Name = "Maker", CountryofOrigin = "Japan", FoundedDate = Founded, NoLongerActiveDate = Founded.AddDays(-1) }, default)
            : service.CreateAsync(new CreateManufacturerRequest { Name = "Maker", CountryofOrigin = "Japan", FoundedDate = Founded, NoLongerActiveDate = Founded.AddDays(-1) }, default));
        Assert.Equal("NoLongerActiveDate", exception.Field);
    }

    [Fact]
    public async Task ManufacturerFoundingChangeCannotInvalidateExistingConsole()
    {
        consoles.Setup(repository => repository.HasReleaseBeforeAsync(1, It.IsAny<DateTime>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var service = new ManufacturerService(manufacturers.Object, consoles.Object);
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.UpdateAsync(1,
            new UpdateManufacturerRequest { Name = "Maker", CountryofOrigin = "Japan", FoundedDate = Released.AddDays(1) }, default));
        Assert.Equal("FoundedDate", exception.Field);
        manufacturers.Verify(repository => repository.UpdateAsync(It.IsAny<Manufacturer>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SameDayConsoleAndManufacturerDatesAreAllowed()
    {
        var consoleService = new GameConsoleService(consoles.Object, manufacturers.Object);
        await consoleService.CreateAsync(new CreateGameConsoleRequest { Name = "Console", ManufacturerID = 1, ReleaseDate = Founded, DiscontinuedDate = Founded }, default);
        consoles.Verify(repository => repository.CreateAsync(It.IsAny<GameConsole>(), It.IsAny<CancellationToken>()), Times.Once);

        var manufacturerService = new ManufacturerService(manufacturers.Object, consoles.Object);
        await manufacturerService.CreateAsync(new CreateManufacturerRequest { Name = "Maker", CountryofOrigin = "Japan", FoundedDate = Founded, NoLongerActiveDate = Founded }, default);
        manufacturers.Verify(repository => repository.CreateAsync(It.IsAny<Manufacturer>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ConsoleRequiresAnExistingManufacturer()
    {
        var service = new GameConsoleService(consoles.Object, manufacturers.Object);
        var exception = await Assert.ThrowsAsync<DomainValidationException>(() => service.CreateAsync(
            new CreateGameConsoleRequest { Name = "Console", ManufacturerID = 2, ReleaseDate = Released }, default));
        Assert.Equal("ManufacturerID", exception.Field);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task LocationRulesAreValidatedOnCreateAndUpdate(bool update, bool duplicatePrimary)
    {
        locations.Setup(repository => repository.HasCurrentPrimaryAsync(1, It.IsAny<int?>(), It.IsAny<CancellationToken>())).ReturnsAsync(duplicatePrimary);
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object);
        var validTo = duplicatePrimary ? (DateTime?)null : Founded.AddDays(-1);
        var exception = await Record.ExceptionAsync(() => update
            ? service.UpdateAsync(1, new UpdateManufacturerLocationRequest { Name = "Office", ManufacturerID = 1, IsPrimary = duplicatePrimary, ValidFromDate = Founded, ValidToDate = validTo }, default)
            : service.CreateAsync(new CreateManufacturerLocationRequest { Name = "Office", ManufacturerID = 1, IsPrimary = duplicatePrimary, ValidFromDate = Founded, ValidToDate = validTo }, default));
        if (duplicatePrimary)
            Assert.Equal("IsPrimary", Assert.IsType<ResourceConflictException>(exception).Field);
        else
            Assert.Equal("ValidToDate", Assert.IsType<DomainValidationException>(exception).Field);
    }

    [Fact]
    public async Task SameDayDatesAndHistoricalPrimaryAreAllowed()
    {
        locations.Setup(repository => repository.HasCurrentPrimaryAsync(1, It.IsAny<int?>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object);
        await service.CreateAsync(new CreateManufacturerLocationRequest { Name = "Old office", ManufacturerID = 1, IsPrimary = true, ValidFromDate = Founded, ValidToDate = Founded }, default);
        locations.Verify(repository => repository.CreateAsync(It.IsAny<ManufacturerLocation>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdatingPrimaryExcludesThatLocationFromTheDuplicateCheck()
    {
        var service = new ManufacturerLocationService(locations.Object, manufacturers.Object);
        await service.UpdateAsync(1, new UpdateManufacturerLocationRequest { Name = "Office", ManufacturerID = 1, IsPrimary = true }, default);
        locations.Verify(repository => repository.HasCurrentPrimaryAsync(1, 1, It.IsAny<CancellationToken>()), Times.Once);
    }
}