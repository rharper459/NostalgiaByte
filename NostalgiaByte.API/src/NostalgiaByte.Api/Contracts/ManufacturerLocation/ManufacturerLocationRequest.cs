using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace NostalgiaByte.Api.Contracts.ManufacturerLocation;

public abstract class ManufacturerLocationRequest
{
    [Range(1, int.MaxValue)]
    public int ManufacturerId { get; init; }

    [Required, StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [Range(typeof(decimal), "-90", "90"), JsonRequired]
    public decimal Latitude { get; init; }

    [Range(typeof(decimal), "-180", "180"), JsonRequired]
    public decimal Longitude { get; init; }

    public bool IsPrimary { get; init; }

    [DataType(DataType.Date)]
    public DateTime? ValidFromDate { get; init; }

    [DataType(DataType.Date)]
    public DateTime? ValidToDate { get; init; }

    [StringLength(2000)]
    public string? Description { get; init; }
}