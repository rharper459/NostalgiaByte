using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NostalgiaByte.Api.Authorization;
using NostalgiaByte.Api.Contracts.GameConsole;
using NostalgiaByte.Application.Services;
using NostalgiaByte.Application.Models;
using NostalgiaByte.Domain;

namespace NostalgiaByte.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Route("api/game-consoles")]
public sealed class GameConsolesController(IGameConsoleService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GameConsoleResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok((await service.GetAllAsync(cancellationToken)).Select(ToResponse).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GameConsoleResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        return Ok(ToResponse(await service.GetByIdAsync(id, cancellationToken)));
    }

    [HttpPost]
    [Authorize(Policy = GameConsoleAuthorization.CreatePolicy)]
    public async Task<ActionResult<GameConsoleResponse>> Create(
        CreateGameConsoleRequest request,
        CancellationToken cancellationToken)
    {
        var response = ToResponse(await service.CreateAsync(ToDetails(request), cancellationToken));
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = GameConsoleAuthorization.UpdatePolicy)]
    public async Task<IActionResult> Update(
        int id,
        UpdateGameConsoleRequest request,
        CancellationToken cancellationToken)
    {
        await service.UpdateAsync(id, ToDetails(request), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = GameConsoleAuthorization.DeletePolicy)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    private static GameConsoleDetails ToDetails(GameConsoleRequest request) => new()
    {
        Name = request.Name,
        ManufacturerId = request.ManufacturerId,
        ReleaseDate = request.ReleaseDate,
        ConsoleGeneration = request.ConsoleGeneration,
        UnitsSold = request.UnitsSold,
        Description = request.Description,
        DiscontinuedDate = request.DiscontinuedDate
    };

    private static GameConsoleResponse ToResponse(GameConsoleResult result) =>
        new(result.Id, result.Name, result.ManufacturerId, result.ReleaseDate, result.ConsoleGeneration,
            result.UnitsSold, result.Description, result.DiscontinuedDate, result.IsDiscontinued,
            result.CreatedAtUtc, result.UpdatedAtUtc);
}
