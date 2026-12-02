using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NostalgiaByte.Api.Authorization;
using NostalgiaByte.Api.Contracts.ManufacturerLocation;
using NostalgiaByte.Api.Services;

namespace NostalgiaByte.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ManufacturerLocationsController(IManufacturerLocationService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ManufacturerLocationResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await service.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ManufacturerLocationResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await service.GetByIdAsync(id, cancellationToken));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [Authorize(Policy = ManufacturerLocationAuthorization.CreatePolicy)]
    public async Task<ActionResult<ManufacturerLocationResponse>> Create(
        CreateManufacturerLocationRequest request,
        CancellationToken cancellationToken)
    {
        var response = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = ManufacturerLocationAuthorization.UpdatePolicy)]
    public async Task<IActionResult> Update(
        int id,
        UpdateManufacturerLocationRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await service.UpdateAsync(id, request, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = ManufacturerLocationAuthorization.DeletePolicy)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            await service.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}