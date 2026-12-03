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
    public async Task ManufacturerWrites_MapAllRequestFields()
    {
        var founded = new DateTime(1900, 1, 1);
        var closed = new DateTime(2000, 1, 1);
        var details = new ManufacturerDetails("Maker", "Japan", founded, closed);
        var service = new Mock<IManufacturerService>();
        service.Setup(value => value.CreateAsync(details, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerResult(1, "Maker", "Japan", founded, closed, false, 0, founded, founded));
        var controller = new ManufacturersController(service.Object);
        using var cancellation = new CancellationTokenSource();

        var created = await controller.Create(new CreateManufacturerRequest { Name = "Maker", CountryofOrigin = "Japan", FoundedDate = founded, NoLongerActiveDate = closed }, cancellation.Token);
        await controller.Update(1, new UpdateManufacturerRequest { Name = "Maker", CountryofOrigin = "Japan", FoundedDate = founded, NoLongerActiveDate = closed }, cancellation.Token);

        service.Verify(value => value.CreateAsync(details, cancellation.Token), Times.Once);
        service.Verify(value => value.UpdateAsync(1, details, cancellation.Token), Times.Once);
        var response = Assert.IsType<ManufacturerResponse>(Assert.IsType<CreatedAtActionResult>(created.Result).Value);
        Assert.Equal(new ManufacturerResponse(1, "Maker", "Japan", founded, closed, false, 0, founded, founded), response);
    }

    [Fact]
    public async Task ManufacturerReads_MapAllResultFields()
    {
        var founded = new DateTime(1900, 1, 1);
        var closed = new DateTime(2000, 1, 1);
        var result = new ManufacturerResult(1, "Maker", "Japan", founded, closed, false, 3, founded, closed);
        var expected = new ManufacturerResponse(1, "Maker", "Japan", founded, closed, false, 3, founded, closed);
        var service = new Mock<IManufacturerService>();
        service.Setup(value => value.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([result]);
        service.Setup(value => value.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(result);
        var controller = new ManufacturersController(service.Object);

        var all = await controller.GetAll(default);
        var single = await controller.GetById(1, default);

        Assert.Equal(expected, Assert.Single(Assert.IsType<List<ManufacturerResponse>>(Assert.IsType<OkObjectResult>(all.Result).Value)));
        Assert.Equal(expected, Assert.IsType<ManufacturerResponse>(Assert.IsType<OkObjectResult>(single.Result).Value));
    }

    [Fact]
    public async Task ConsoleWrites_MapAllRequestFields()
    {
        var released = new DateTime(1980, 1, 1);
        var discontinued = new DateTime(1990, 1, 1);
        var details = new GameConsoleDetails { Name = "Console", ManufacturerID = 2, ReleaseDate = released, ConsoleGeneration = 3, UnitsSold = 4, Description = "Details", DiscontinuedDate = discontinued };
        var service = new Mock<IGameConsoleService>();
        service.Setup(value => value.CreateAsync(details, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GameConsoleResult(1, "Console", 2, released, 3, 4, "Details", discontinued, true, released, released));
        var controller = new GameConsolesController(service.Object);
        using var cancellation = new CancellationTokenSource();

        var created = await controller.Create(new CreateGameConsoleRequest { Name = "Console", ManufacturerID = 2, ReleaseDate = released, ConsoleGeneration = 3, UnitsSold = 4, Description = "Details", DiscontinuedDate = discontinued }, cancellation.Token);
        await controller.Update(1, new UpdateGameConsoleRequest { Name = "Console", ManufacturerID = 2, ReleaseDate = released, ConsoleGeneration = 3, UnitsSold = 4, Description = "Details", DiscontinuedDate = discontinued }, cancellation.Token);

        service.Verify(value => value.CreateAsync(details, cancellation.Token), Times.Once);
        service.Verify(value => value.UpdateAsync(1, details, cancellation.Token), Times.Once);
        Assert.Equal(new GameConsoleResponse(1, "Console", 2, released, 3, 4, "Details", discontinued, true, released, released),
            Assert.IsType<GameConsoleResponse>(Assert.IsType<CreatedAtActionResult>(created.Result).Value));
    }

    [Fact]
    public async Task ConsoleReads_MapAllResultFields()
    {
        var released = new DateTime(1980, 1, 1);
        var discontinued = new DateTime(1990, 1, 1);
        var result = new GameConsoleResult(1, "Console", 2, released, 3, 4, "Details", discontinued, true, released, discontinued);
        var expected = new GameConsoleResponse(1, "Console", 2, released, 3, 4, "Details", discontinued, true, released, discontinued);
        var service = new Mock<IGameConsoleService>();
        service.Setup(value => value.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([result]);
        service.Setup(value => value.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(result);
        var controller = new GameConsolesController(service.Object);

        var all = await controller.GetAll(default);
        var single = await controller.GetById(1, default);

        Assert.Equal(expected, Assert.Single(Assert.IsType<List<GameConsoleResponse>>(Assert.IsType<OkObjectResult>(all.Result).Value)));
        Assert.Equal(expected, Assert.IsType<GameConsoleResponse>(Assert.IsType<OkObjectResult>(single.Result).Value));
    }

    [Fact]
    public async Task LocationWrites_MapAllRequestFields()
    {
        var start = new DateTime(1900, 1, 1);
        var end = new DateTime(2000, 1, 1);
        var details = new ManufacturerLocationDetails { ManufacturerID = 2, Name = "Office", Latitude = 3, Longitude = 4, IsPrimary = true, ValidFromDate = start, ValidToDate = end, Description = "Details" };
        var service = new Mock<IManufacturerLocationService>();
        service.Setup(value => value.CreateAsync(details, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ManufacturerLocationResult(1, 2, "Office", 3, 4, true, start, end, "Details", start, start));
        var controller = new ManufacturerLocationsController(service.Object);
        using var cancellation = new CancellationTokenSource();

        var created = await controller.Create(new CreateManufacturerLocationRequest { ManufacturerID = 2, Name = "Office", Latitude = 3, Longitude = 4, IsPrimary = true, ValidFromDate = start, ValidToDate = end, Description = "Details" }, cancellation.Token);
        await controller.Update(1, new UpdateManufacturerLocationRequest { ManufacturerID = 2, Name = "Office", Latitude = 3, Longitude = 4, IsPrimary = true, ValidFromDate = start, ValidToDate = end, Description = "Details" }, cancellation.Token);

        service.Verify(value => value.CreateAsync(details, cancellation.Token), Times.Once);
        service.Verify(value => value.UpdateAsync(1, details, cancellation.Token), Times.Once);
        Assert.Equal(new ManufacturerLocationResponse(1, 2, "Office", 3, 4, true, start, end, "Details", start, start),
            Assert.IsType<ManufacturerLocationResponse>(Assert.IsType<CreatedAtActionResult>(created.Result).Value));
    }

    [Fact]
    public async Task LocationReads_MapAllResultFields()
    {
        var start = new DateTime(1900, 1, 1);
        var end = new DateTime(2000, 1, 1);
        var result = new ManufacturerLocationResult(1, 2, "Office", 3, 4, true, start, end, "Details", start, end);
        var expected = new ManufacturerLocationResponse(1, 2, "Office", 3, 4, true, start, end, "Details", start, end);
        var service = new Mock<IManufacturerLocationService>();
        service.Setup(value => value.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([result]);
        service.Setup(value => value.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(result);
        var controller = new ManufacturerLocationsController(service.Object);

        var all = await controller.GetAll(default);
        var single = await controller.GetById(1, default);

        Assert.Equal(expected, Assert.Single(Assert.IsType<List<ManufacturerLocationResponse>>(Assert.IsType<OkObjectResult>(all.Result).Value)));
        Assert.Equal(expected, Assert.IsType<ManufacturerLocationResponse>(Assert.IsType<OkObjectResult>(single.Result).Value));
    }
}