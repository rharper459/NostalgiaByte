using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NostalgiaByte.Api.Authorization;
using NostalgiaByte.Api.Contracts.Manufacturer;
using NostalgiaByte.Application.Services;
using NostalgiaByte.Application.Models;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ManufacturersController(IManufacturerService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ManufacturerResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok((await service.GetAllAsync(cancellationToken)).Select(ToResponse).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ManufacturerResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        return Ok(ToResponse(await service.GetByIdAsync(id, cancellationToken)));
    }

    [HttpPost]
    [Authorize(Policy = ManufacturerAuthorization.CreatePolicy)]
    public async Task<ActionResult<ManufacturerResponse>> Create(
        CreateManufacturerRequest request,
        CancellationToken cancellationToken)
    {
        var response = ToResponse(await service.CreateAsync(ToDetails(request), cancellationToken));
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = ManufacturerAuthorization.UpdatePolicy)]
    public async Task<IActionResult> Update(
        int id,
        UpdateManufacturerRequest request,
        CancellationToken cancellationToken)
    {
        await service.UpdateAsync(id, ToDetails(request), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = ManufacturerAuthorization.DeletePolicy)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    private static ManufacturerDetails ToDetails(ManufacturerRequest request) =>
        new(request.Name, request.CountryofOrigin, request.FoundedDate, request.NoLongerActiveDate);

    private static ManufacturerResponse ToResponse(ManufacturerResult result) =>
        new(result.Id, result.Name, result.CountryofOrigin, result.FoundedDate, result.NoLongerActiveDate,
            result.IsActive, result.TotalConsolesCount, result.CreatedAtUtc, result.UpdatedAtUtc);
}