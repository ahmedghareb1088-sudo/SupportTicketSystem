using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using SupportTicket.Application.Abstractions.Users;
using SupportTicket.Application.DTOs.Authentication;

namespace SupportTicket.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Administrator")]
public sealed class UsersController(
    IUserService userService)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var users = await userService.GetAllAsync(
            cancellationToken);

        return Ok(users);
    }

    [HttpGet("{userId:guid}")]
    public async Task<ActionResult<UserDto>> GetById(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var user = await userService.GetByIdAsync(
            userId,
            cancellationToken);

        return Ok(user);
    }

    [HttpPut("{userId:guid}/activate")]
    public async Task<IActionResult> Activate(
        Guid userId,
        CancellationToken cancellationToken)
    {
        await userService.ActivateAsync(
            userId,
            cancellationToken);

        return NoContent();
    }

    [HttpPut("{userId:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(
        Guid userId,
        CancellationToken cancellationToken)
    {
        await userService.DeactivateAsync(
            userId,
            cancellationToken);

        return NoContent();
    }

    [HttpPut("{userId:guid}/role")]
    public async Task<IActionResult> ChangeRole(
        Guid userId,
        [FromBody] ChangeUserRoleRequest request,
        CancellationToken cancellationToken)
    {
        await userService.ChangeRoleAsync(
            userId,
            request.Role,
            cancellationToken);

        return NoContent();
    }
}

public sealed record ChangeUserRoleRequest(
    int Role);