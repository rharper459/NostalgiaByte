using System.ComponentModel.DataAnnotations;
using NostalgiaByte.Api.Contracts.GameConsole;
using NostalgiaByte.Api.Contracts.Manufacturer;
using NostalgiaByte.Api.Contracts.ManufacturerLocation;

namespace NostalgiaByte.Api.Tests;

public sealed class RequestValidationTests
{
    public static IEnumerable<object[]> ValidRequests =>
    [
        [new CreateGameConsoleRequest { Name = new string('A', 100), ManufacturerID = 1, ConsoleGeneration = 1, UnitsSold = 0, Description = new string('A', 1000) }],
        [new UpdateGameConsoleRequest { Name = new string('A', 100), ManufacturerID = 1, ConsoleGeneration = 1, UnitsSold = 0, Description = new string('A', 1000) }],
        [new CreateManufacturerRequest { Name = new string('A', 100), CountryofOrigin = new string('B', 100) }],
        [new UpdateManufacturerRequest { Name = new string('A', 100), CountryofOrigin = new string('B', 100) }],
        [new CreateManufacturerLocationRequest { ManufacturerID = 1, Name = new string('A', 200), Latitude = -90, Longitude = -180, Description = new string('A', 2000) }],
        [new UpdateManufacturerLocationRequest { ManufacturerID = 1, Name = new string('A', 200), Latitude = 90, Longitude = 180, Description = new string('A', 2000) }]
    ];

    public static IEnumerable<object[]> InvalidRequests =>
    [
        [new CreateGameConsoleRequest { Name = " ", ManufacturerID = 1, ConsoleGeneration = 1 }, "Name"],
        [new UpdateGameConsoleRequest { Name = new string('A', 101), ManufacturerID = 1, ConsoleGeneration = 1 }, "Name"],
        [new CreateGameConsoleRequest { Name = "Console", ManufacturerID = 0, ConsoleGeneration = 1 }, "ManufacturerID"],
        [new UpdateGameConsoleRequest { Name = "Console", ManufacturerID = 1, ConsoleGeneration = 0 }, "ConsoleGeneration"],
        [new CreateGameConsoleRequest { Name = "Console", ManufacturerID = 1, ConsoleGeneration = 1, UnitsSold = -1 }, "UnitsSold"],
        [new UpdateGameConsoleRequest { Name = "Console", ManufacturerID = 1, ConsoleGeneration = 1, Description = new string('A', 1001) }, "Description"],
        [new CreateManufacturerRequest { Name = "", CountryofOrigin = "Japan" }, "Name"],
        [new UpdateManufacturerRequest { Name = new string('A', 101), CountryofOrigin = "Japan" }, "Name"],
        [new CreateManufacturerRequest { Name = "Maker", CountryofOrigin = " " }, "CountryofOrigin"],
        [new UpdateManufacturerRequest { Name = "Maker", CountryofOrigin = new string('A', 101) }, "CountryofOrigin"],
        [new CreateManufacturerLocationRequest { ManufacturerID = 0, Name = "Office" }, "ManufacturerID"],
        [new UpdateManufacturerLocationRequest { ManufacturerID = 1, Name = " " }, "Name"],
        [new CreateManufacturerLocationRequest { ManufacturerID = 1, Name = new string('A', 201) }, "Name"],
        [new CreateManufacturerLocationRequest { ManufacturerID = 1, Name = "Office", Latitude = -90.01m }, "Latitude"],
        [new UpdateManufacturerLocationRequest { ManufacturerID = 1, Name = "Office", Latitude = 90.01m }, "Latitude"],
        [new CreateManufacturerLocationRequest { ManufacturerID = 1, Name = "Office", Longitude = -180.01m }, "Longitude"],
        [new UpdateManufacturerLocationRequest { ManufacturerID = 1, Name = "Office", Longitude = 180.01m }, "Longitude"],
        [new UpdateManufacturerLocationRequest { ManufacturerID = 1, Name = "Office", Description = new string('A', 2001) }, "Description"]
    ];

    [Theory]
    [MemberData(nameof(ValidRequests))]
    public void ValidateObject_ValuesAtAllowedBoundaries_ReturnsNoErrors(object request)
    {
        // Arrange: Initializes objects and sets the value of the data that is passed to the method under test.
        var results = new List<ValidationResult>();

        // Act: Invokes the method under test with the arranged parameters.
        var valid = Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true);

        // Assert: Verifies that the action of the method under test behaves as expected.
        Assert.True(valid);
        Assert.Empty(results);
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public void ValidateObject_InvalidValue_ReturnsErrorForField(object request, string expectedField)
    {
        // Arrange
        var results = new List<ValidationResult>();

        // Act
        var valid = Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true);

        // Assert
        Assert.False(valid);
        Assert.Contains(results, result => result.MemberNames.Contains(expectedField));
    }
}