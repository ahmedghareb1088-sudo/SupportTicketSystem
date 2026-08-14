using Microsoft.AspNetCore.Mvc;
using SupportTicket.Application.Abstractions.Authentication;

namespace SupportTicket.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthenticationController(
    IAuthenticationService authenticationService)
    : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var response = await authenticationService.LoginAsync(
            request,
            cancellationToken);

        return Ok(response);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<LoginResponse>> Refresh(
        [FromBody] RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        var response = await authenticationService.RefreshTokenAsync(
            request,
            cancellationToken);

        return Ok(response);
    }
[HttpPost("logout")]
public async Task<IActionResult> Logout(
    [FromBody] LogoutRequest request,
    CancellationToken cancellationToken)
{
    await authenticationService.LogoutAsync(
        request,
        cancellationToken);

    return NoContent();
}
}