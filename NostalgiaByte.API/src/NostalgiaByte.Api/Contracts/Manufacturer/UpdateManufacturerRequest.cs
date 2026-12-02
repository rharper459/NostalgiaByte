using System.ComponentModel.DataAnnotations;

namespace NostalgiaByte.Api.Contracts.Manufacturer;

public sealed class UpdateManufacturerRequest
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string CountryofOrigin { get; init; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime FoundedDate { get; init; }

    [DataType(DataType.Date)]
    public DateTime? NoLongerActiveDate { get; init; }
}