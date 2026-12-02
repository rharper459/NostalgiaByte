using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NostalgiaByte.DAO;

namespace NostalgiaByte.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IAntiforgery antiforgery) : ControllerBase
{
    [HttpGet("csrf")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult GetAntiforgeryToken()
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new { requestToken = tokens.RequestToken });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || user.IsAccessRevoked)
            return Unauthorized();

        var result = await signInManager.PasswordSignInAsync(user, request.Password, false, true);
        if (!result.Succeeded)
            return Unauthorized();

        user.LastLogin = DateTime.UtcNow;
        if (!(await userManager.UpdateAsync(user)).Succeeded)
        {
            await signInManager.SignOutAsync();
            return Problem("Unable to update the user after sign-in.");
        }
        return NoContent();
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            userId = userManager.GetUserId(User),
            roles = User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(claim => claim.Value).ToArray(),
            permissions = User.FindAll("permission").Select(claim => claim.Value).Distinct().ToArray()
        });
    }
}

public sealed record LoginRequest([Required, EmailAddress] string Email, [Required] string Password);