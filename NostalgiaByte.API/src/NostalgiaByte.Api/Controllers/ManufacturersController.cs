using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NostalgiaByte.Api.Authorization;
using NostalgiaByte.Api.Contracts.Manufacturer;
using NostalgiaByte.Api.Exceptions;
using NostalgiaByte.Api.Services;

namespace NostalgiaByte.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ManufacturersController(IManufacturerService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ManufacturerResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await service.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ManufacturerResponse>> GetById(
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
    [Authorize(Policy = ManufacturerAuthorization.CreatePolicy)]
    public async Task<ActionResult<ManufacturerResponse>> Create(
        CreateManufacturerRequest request,
        CancellationToken cancellationToken)
    {
        var response = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = ManufacturerAuthorization.UpdatePolicy)]
    public async Task<IActionResult> Update(
        int id,
        UpdateManufacturerRequest request,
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
    [Authorize(Policy = ManufacturerAuthorization.DeletePolicy)]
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
        catch (ManufacturerDeletionConflictException exception)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Manufacturer has active consoles",
                Detail = exception.Message,
                Status = StatusCodes.Status409Conflict
            });
        }
    }
}