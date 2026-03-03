using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PomodoroTimer.Api.Interfaces;
using PomodoroTimer.Api.Requests;

namespace PomodoroTimer.Api.Controllers;

[ApiController]
[Route("api/auth")]
public partial class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { error = "Invalid request data" });
        }

        var response = await authService.RegisterAsync(request);

        if (response == null)
        {
            return BadRequest(new { error = "Username already exists or invalid data" });
        }

        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { error = "Invalid request data" });
        }

        var response = await authService.LoginAsync(request);

        if (response == null)
        {
            return Unauthorized(new { error = "Invalid username or PIN" });
        }

        return Ok(response);
    }

    [Authorize]
    [HttpDelete("account")]
    public async Task<IActionResult> DeleteAccount([FromBody] DeleteAccountRequest request)
    {
        // Validate PIN format (must be exactly 6 digits)
        if (string.IsNullOrWhiteSpace(request.Pin) || !PinRegex().IsMatch(request.Pin))
        {
            return BadRequest(new { message = "PIN must be exactly 6 digits." });
        }

        // Extract userId from JWT claims
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new { message = "Unauthorized" });
        }

        var result = await authService.DeleteAccountAsync(userId, request.Pin);

        return result switch
        {
            DeleteAccountResult.UserNotFound => NotFound(new { message = "User not found." }),
            DeleteAccountResult.InvalidPin => Unauthorized(new { message = "Invalid PIN." }),
            DeleteAccountResult.Success => Ok(new { message = "Account successfully deleted." }),
            _ => StatusCode(500)
        };
    }

    [GeneratedRegex(@"^\d{6}$")]
    private static partial Regex PinRegex();
}