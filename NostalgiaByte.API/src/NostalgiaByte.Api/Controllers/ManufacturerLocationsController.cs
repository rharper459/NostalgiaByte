using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NostalgiaByte.Api.Authorization;
using NostalgiaByte.Api.Contracts.ManufacturerLocation;
using NostalgiaByte.Application.Services;
using NostalgiaByte.Application.Models;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ManufacturerLocationsController(IManufacturerLocationService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ManufacturerLocationResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok((await service.GetAllAsync(cancellationToken)).Select(ToResponse).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ManufacturerLocationResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        return Ok(ToResponse(await service.GetByIdAsync(id, cancellationToken)));
    }

    [HttpPost]
    [Authorize(Policy = ManufacturerLocationAuthorization.CreatePolicy)]
    public async Task<ActionResult<ManufacturerLocationResponse>> Create(
        CreateManufacturerLocationRequest request,
        CancellationToken cancellationToken)
    {
        var response = ToResponse(await service.CreateAsync(ToDetails(request), cancellationToken));
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = ManufacturerLocationAuthorization.UpdatePolicy)]
    public async Task<IActionResult> Update(
        int id,
        UpdateManufacturerLocationRequest request,
        CancellationToken cancellationToken)
    {
        await service.UpdateAsync(id, ToDetails(request), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = ManufacturerLocationAuthorization.DeletePolicy)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    private static ManufacturerLocationDetails ToDetails(ManufacturerLocationRequest request) => new()
    {
        ManufacturerId = request.ManufacturerId,
        Name = request.Name,
        Latitude = request.Latitude,
        Longitude = request.Longitude,
        IsPrimary = request.IsPrimary,
        ValidFromDate = request.ValidFromDate,
        ValidToDate = request.ValidToDate,
        Description = request.Description
    };

    private static ManufacturerLocationResponse ToResponse(ManufacturerLocationResult result) =>
        new(result.Id, result.ManufacturerId, result.ManufacturerName, result.TotalConsolesCount, result.Name,
            result.Latitude, result.Longitude, result.IsPrimary, result.ValidFromDate, result.ValidToDate,
            result.Description, result.CreatedAtUtc, result.UpdatedAtUtc);
}