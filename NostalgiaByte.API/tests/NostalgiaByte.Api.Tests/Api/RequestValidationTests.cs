using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using NostalgiaByte.Api.Contracts.GameConsole;
using NostalgiaByte.Api.Contracts.Manufacturer;
using NostalgiaByte.Api.Contracts.ManufacturerLocation;

namespace NostalgiaByte.Api.Tests;

public sealed class RequestValidationTests
{
    public static IEnumerable<object[]> ValidRequests =>
    [
        [new CreateGameConsoleRequest { Name = new string('A', 100), ManufacturerId = 1, ConsoleGeneration = 1, UnitsSold = 0, Description = new string('A', 1000) }],
        [new UpdateGameConsoleRequest { Name = new string('A', 100), ManufacturerId = 1, ConsoleGeneration = 1, UnitsSold = 0, Description = new string('A', 1000) }],
        [new CreateManufacturerRequest { Name = new string('A', 100), CountryOfOrigin = new string('B', 100) }],
        [new UpdateManufacturerRequest { Name = new string('A', 100), CountryOfOrigin = new string('B', 100) }],
        [new CreateManufacturerLocationRequest { ManufacturerId = 1, Name = new string('A', 200), Latitude = -90, Longitude = -180, Description = new string('A', 2000) }],
        [new UpdateManufacturerLocationRequest { ManufacturerId = 1, Name = new string('A', 200), Latitude = 90, Longitude = 180, Description = new string('A', 2000) }]
    ];

    public static IEnumerable<object[]> InvalidRequests =>
    [
        [new CreateGameConsoleRequest { Name = " ", ManufacturerId = 1, ConsoleGeneration = 1 }, "Name"],
        [new UpdateGameConsoleRequest { Name = new string('A', 101), ManufacturerId = 1, ConsoleGeneration = 1 }, "Name"],
        [new CreateGameConsoleRequest { Name = "Console", ManufacturerId = 0, ConsoleGeneration = 1 }, "ManufacturerId"],
        [new UpdateGameConsoleRequest { Name = "Console", ManufacturerId = 1, ConsoleGeneration = 0 }, "ConsoleGeneration"],
        [new CreateGameConsoleRequest { Name = "Console", ManufacturerId = 1, ConsoleGeneration = 1, UnitsSold = -1 }, "UnitsSold"],
        [new UpdateGameConsoleRequest { Name = "Console", ManufacturerId = 1, ConsoleGeneration = 1, Description = new string('A', 1001) }, "Description"],
        [new CreateManufacturerRequest { Name = "", CountryOfOrigin = "Japan" }, "Name"],
        [new UpdateManufacturerRequest { Name = new string('A', 101), CountryOfOrigin = "Japan" }, "Name"],
        [new CreateManufacturerRequest { Name = "Maker", CountryOfOrigin = " " }, "CountryOfOrigin"],
        [new UpdateManufacturerRequest { Name = "Maker", CountryOfOrigin = new string('A', 101) }, "CountryOfOrigin"],
        [new CreateManufacturerLocationRequest { ManufacturerId = 0, Name = "Office" }, "ManufacturerId"],
        [new UpdateManufacturerLocationRequest { ManufacturerId = 1, Name = " " }, "Name"],
        [new CreateManufacturerLocationRequest { ManufacturerId = 1, Name = new string('A', 201) }, "Name"],
        [new CreateManufacturerLocationRequest { ManufacturerId = 1, Name = "Office", Latitude = -90.01m }, "Latitude"],
        [new UpdateManufacturerLocationRequest { ManufacturerId = 1, Name = "Office", Latitude = 90.01m }, "Latitude"],
        [new CreateManufacturerLocationRequest { ManufacturerId = 1, Name = "Office", Longitude = -180.01m }, "Longitude"],
        [new UpdateManufacturerLocationRequest { ManufacturerId = 1, Name = "Office", Longitude = 180.01m }, "Longitude"],
        [new CreateManufacturerLocationRequest { ManufacturerId = 1, Name = "Office", Description = new string('A', 2001) }, "Description"]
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

    [Theory]
    [InlineData("Latitude", "{\"ManufacturerId\":1,\"Name\":\"Office\",\"Longitude\":0}")]
    [InlineData("Longitude", "{\"ManufacturerId\":1,\"Name\":\"Office\",\"Latitude\":0}")]
    public void DeserializeLocationRequest_MissingCoordinate_ThrowsJsonException(string expectedField, string json)
    {
        // Act
        var exception = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<CreateManufacturerLocationRequest>(json));

        // Assert
        Assert.Contains(expectedField, exception.Message);
    }

    [Fact]
    public void DeserializeLocationRequest_ExplicitZeroCoordinates_IsValid()
    {
        // Act
        var request = JsonSerializer.Deserialize<CreateManufacturerLocationRequest>(
            "{\"ManufacturerId\":1,\"Name\":\"Office\",\"Latitude\":0,\"Longitude\":0}");
        var results = new List<ValidationResult>();

        // Assert
        Assert.NotNull(request);
        Assert.True(Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true));
        Assert.Empty(results);
    }
}