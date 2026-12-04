using Moq;
using Microsoft.AspNetCore.Mvc;
using NostalgiaByte.Api.Contracts.GameConsole;
using NostalgiaByte.Api.Contracts.Manufacturer;
using NostalgiaByte.Api.Contracts.ManufacturerLocation;
using NostalgiaByte.Api.Controllers;
using NostalgiaByte.Application.Services;
using NostalgiaByte.Application.Models;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Api.Tests;

public sealed class CatalogControllerMappingTests
{
    [Fact]
    public async Task CreateManufacturer_ValidRequest_MapsDetailsAndResponse()
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var founded = new DateTime(1900, 1, 1);
        var closed = new DateTime(2000, 1, 1);
        var details = new ManufacturerDetails("Maker", "Japan", founded, closed);
        var service = new Mock<IManufacturerService>();
        service.Setup(value => value.CreateAsync(details, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerResult(1, "Maker", "Japan", founded, closed, false, 0, founded, founded));
        var controller = new ManufacturersController(service.Object);
        using var cancellation = new CancellationTokenSource();

        var request = new CreateManufacturerRequest
        {
            Name = "Maker",
            CountryOfOrigin = "Japan",
            FoundedDate = founded,
            NoLongerActiveDate = closed
        };

        // Act: Invokes the method under test with the arranged parameters.
        var created = await controller.Create(request, cancellation.Token);

        // Assert: Verifies that the action of the method under test behaves as expected.
        service.Verify(value => value.CreateAsync(details, cancellation.Token), Times.Once);
        var response = Assert.IsType<ManufacturerResponse>(Assert.IsType<CreatedAtActionResult>(created.Result).Value);
        Assert.Equal(new ManufacturerResponse(1, "Maker", "Japan", founded, closed, false, 0, founded, founded), response);
    }

    [Fact]
    public async Task UpdateManufacturer_ValidRequest_MapsDetails()
    {
        // Arrange
        var founded = new DateTime(1900, 1, 1);
        var closed = new DateTime(2000, 1, 1);
        var details = new ManufacturerDetails("Maker", "Japan", founded, closed);
        var service = new Mock<IManufacturerService>();
        var controller = new ManufacturersController(service.Object);
        using var cancellation = new CancellationTokenSource();
        var request = new UpdateManufacturerRequest
        {
            Name = "Maker",
            CountryOfOrigin = "Japan",
            FoundedDate = founded,
            NoLongerActiveDate = closed
        };

        // Act
        var result = await controller.Update(1, request, cancellation.Token);

        // Assert
        service.Verify(value => value.UpdateAsync(1, details, cancellation.Token), Times.Once);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task GetManufacturers_ExistingRecords_MapsAllResultFields()
    {
        // Arrange
        var founded = new DateTime(1900, 1, 1);
        var closed = new DateTime(2000, 1, 1);
        var result = new ManufacturerResult(1, "Maker", "Japan", founded, closed, false, 3, founded, closed);
        var expected = new ManufacturerResponse(1, "Maker", "Japan", founded, closed, false, 3, founded, closed);
        var service = new Mock<IManufacturerService>();
        service.Setup(value => value.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([result]);
        var controller = new ManufacturersController(service.Object);

        // Act
        var all = await controller.GetAll(default);

        // Assert
        Assert.Equal(expected, Assert.Single(Assert.IsType<List<ManufacturerResponse>>(Assert.IsType<OkObjectResult>(all.Result).Value)));
    }

    [Fact]
    public async Task GetManufacturer_ExistingRecord_MapsAllResultFields()
    {
        // Arrange
        var founded = new DateTime(1900, 1, 1);
        var closed = new DateTime(2000, 1, 1);
        var result = new ManufacturerResult(1, "Maker", "Japan", founded, closed, false, 3, founded, closed);
        var expected = new ManufacturerResponse(1, "Maker", "Japan", founded, closed, false, 3, founded, closed);
        var service = new Mock<IManufacturerService>();
        service.Setup(value => value.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(result);
        var controller = new ManufacturersController(service.Object);

        // Act
        var single = await controller.GetById(1, default);

        // Assert
        Assert.Equal(expected, Assert.IsType<ManufacturerResponse>(Assert.IsType<OkObjectResult>(single.Result).Value));
    }

    [Fact]
    public async Task CreateConsole_ValidRequest_MapsDetailsAndResponse()
    {
        // Arrange
        var released = new DateTime(1980, 1, 1);
        var discontinued = new DateTime(1990, 1, 1);
        var details = new GameConsoleDetails
        {
            Name = "Console", ManufacturerId = 2, ReleaseDate = released, ConsoleGeneration = 3,
            UnitsSold = 4, Description = "Details", DiscontinuedDate = discontinued
        };
        var service = new Mock<IGameConsoleService>();
        service.Setup(value => value.CreateAsync(details, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GameConsoleResult(1, "Console", 2, released, 3, 4, "Details", discontinued, true, released, released));
        var controller = new GameConsolesController(service.Object);
        using var cancellation = new CancellationTokenSource();

        var request = new CreateGameConsoleRequest
        {
            Name = "Console",
            ManufacturerId = 2,
            ReleaseDate = released,
            ConsoleGeneration = 3,
            UnitsSold = 4,
            Description = "Details",
            DiscontinuedDate = discontinued
        };

        // Act
        var created = await controller.Create(request, cancellation.Token);

        // Assert
        service.Verify(value => value.CreateAsync(details, cancellation.Token), Times.Once);
        Assert.Equal(new GameConsoleResponse(1, "Console", 2, released, 3, 4, "Details", discontinued, true, released, released),
            Assert.IsType<GameConsoleResponse>(Assert.IsType<CreatedAtActionResult>(created.Result).Value));
    }

    [Fact]
    public async Task UpdateConsole_ValidRequest_MapsDetails()
    {
        // Arrange
        var released = new DateTime(1980, 1, 1);
        var discontinued = new DateTime(1990, 1, 1);
        var details = new GameConsoleDetails
        {
            Name = "Console", ManufacturerId = 2, ReleaseDate = released, ConsoleGeneration = 3,
            UnitsSold = 4, Description = "Details", DiscontinuedDate = discontinued
        };
        var service = new Mock<IGameConsoleService>();
        var controller = new GameConsolesController(service.Object);
        using var cancellation = new CancellationTokenSource();
        var request = new UpdateGameConsoleRequest
        {
            Name = "Console",
            ManufacturerId = 2,
            ReleaseDate = released,
            ConsoleGeneration = 3,
            UnitsSold = 4,
            Description = "Details",
            DiscontinuedDate = discontinued
        };

        // Act
        var result = await controller.Update(1, request, cancellation.Token);

        // Assert
        service.Verify(value => value.UpdateAsync(1, details, cancellation.Token), Times.Once);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task GetConsoles_ExistingRecords_MapsAllResultFields()
    {
        // Arrange
        var released = new DateTime(1980, 1, 1);
        var discontinued = new DateTime(1990, 1, 1);
        var result = new GameConsoleResult(1, "Console", 2, released, 3, 4, "Details", discontinued, true, released, discontinued);
        var expected = new GameConsoleResponse(1, "Console", 2, released, 3, 4, "Details", discontinued, true, released, discontinued);
        var service = new Mock<IGameConsoleService>();
        service.Setup(value => value.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([result]);
        var controller = new GameConsolesController(service.Object);

        // Act
        var all = await controller.GetAll(default);

        // Assert
        Assert.Equal(expected, Assert.Single(Assert.IsType<List<GameConsoleResponse>>(Assert.IsType<OkObjectResult>(all.Result).Value)));
    }

    [Fact]
    public async Task GetConsole_ExistingRecord_MapsAllResultFields()
    {
        // Arrange
        var released = new DateTime(1980, 1, 1);
        var discontinued = new DateTime(1990, 1, 1);
        var result = new GameConsoleResult(1, "Console", 2, released, 3, 4, "Details", discontinued, true, released, discontinued);
        var expected = new GameConsoleResponse(1, "Console", 2, released, 3, 4, "Details", discontinued, true, released, discontinued);
        var service = new Mock<IGameConsoleService>();
        service.Setup(value => value.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(result);
        var controller = new GameConsolesController(service.Object);

        // Act
        var single = await controller.GetById(1, default);

        // Assert
        Assert.Equal(expected, Assert.IsType<GameConsoleResponse>(Assert.IsType<OkObjectResult>(single.Result).Value));
    }

    [Fact]
    public async Task CreateLocation_ValidRequest_MapsDetailsAndResponse()
    {
        // Arrange
        var start = new DateTime(1900, 1, 1);
        var end = new DateTime(2000, 1, 1);
        var details = new ManufacturerLocationDetails
        {
            ManufacturerId = 2, Name = "Office", Latitude = 3, Longitude = 4, IsPrimary = true,
            ValidFromDate = start, ValidToDate = end, Description = "Details"
        };
        var service = new Mock<IManufacturerLocationService>();
        service.Setup(value => value.CreateAsync(details, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerLocationResult(1, 2, "Maker", 3, "Office", 3, 4, true, start, end, "Details", start, start));
        var controller = new ManufacturerLocationsController(service.Object);
        using var cancellation = new CancellationTokenSource();

        var request = new CreateManufacturerLocationRequest
        {
            ManufacturerId = 2,
            Name = "Office",
            Latitude = 3,
            Longitude = 4,
            IsPrimary = true,
            ValidFromDate = start,
            ValidToDate = end,
            Description = "Details"
        };

        // Act
        var created = await controller.Create(request, cancellation.Token);

        // Assert
        service.Verify(value => value.CreateAsync(details, cancellation.Token), Times.Once);
        Assert.Equal(new ManufacturerLocationResponse(1, 2, "Maker", 3, "Office", 3, 4, true, start, end, "Details", start, start),
            Assert.IsType<ManufacturerLocationResponse>(Assert.IsType<CreatedAtActionResult>(created.Result).Value));
    }

    [Fact]
    public async Task UpdateLocation_ValidRequest_MapsDetails()
    {
        // Arrange
        var start = new DateTime(1900, 1, 1);
        var end = new DateTime(2000, 1, 1);
        var details = new ManufacturerLocationDetails
        {
            ManufacturerId = 2, Name = "Office", Latitude = 3, Longitude = 4, IsPrimary = true,
            ValidFromDate = start, ValidToDate = end, Description = "Details"
        };
        var service = new Mock<IManufacturerLocationService>();
        var controller = new ManufacturerLocationsController(service.Object);
        using var cancellation = new CancellationTokenSource();
        var request = new UpdateManufacturerLocationRequest
        {
            ManufacturerId = 2,
            Name = "Office",
            Latitude = 3,
            Longitude = 4,
            IsPrimary = true,
            ValidFromDate = start,
            ValidToDate = end,
            Description = "Details"
        };

        // Act
        var result = await controller.Update(1, request, cancellation.Token);

        // Assert
        service.Verify(value => value.UpdateAsync(1, details, cancellation.Token), Times.Once);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task GetLocations_ExistingRecords_MapsAllResultFields()
    {
        // Arrange
        var start = new DateTime(1900, 1, 1);
        var end = new DateTime(2000, 1, 1);
        var result = new ManufacturerLocationResult(1, 2, "Maker", 3, "Office", 3, 4, true, start, end, "Details", start, end);
        var expected = new ManufacturerLocationResponse(1, 2, "Maker", 3, "Office", 3, 4, true, start, end, "Details", start, end);
        var service = new Mock<IManufacturerLocationService>();
        service.Setup(value => value.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([result]);
        var controller = new ManufacturerLocationsController(service.Object);

        // Act
        var all = await controller.GetAll(default);

        // Assert
        Assert.Equal(expected, Assert.Single(Assert.IsType<List<ManufacturerLocationResponse>>(Assert.IsType<OkObjectResult>(all.Result).Value)));
    }

    [Fact]
    public async Task GetLocation_ExistingRecord_MapsAllResultFields()
    {
        // Arrange
        var start = new DateTime(1900, 1, 1);
        var end = new DateTime(2000, 1, 1);
        var result = new ManufacturerLocationResult(1, 2, "Maker", 3, "Office", 3, 4, true, start, end, "Details", start, end);
        var expected = new ManufacturerLocationResponse(1, 2, "Maker", 3, "Office", 3, 4, true, start, end, "Details", start, end);
        var service = new Mock<IManufacturerLocationService>();
        service.Setup(value => value.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(result);
        var controller = new ManufacturerLocationsController(service.Object);

        // Act
        var single = await controller.GetById(1, default);

        // Assert
        Assert.Equal(expected, Assert.IsType<ManufacturerLocationResponse>(Assert.IsType<OkObjectResult>(single.Result).Value));
    }
}