using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SupportTicket.Application.Abstractions.CurrentUser;

namespace SupportTicket.Infrastructure.Identity;

public sealed class CurrentUserService(
    IHttpContextAccessor httpContextAccessor)
    : ICurrentUserService
{
    private ClaimsPrincipal User =>
        httpContextAccessor.HttpContext?.User
        ?? new ClaimsPrincipal();

    public Guid? UserId
    {
        get
        {
            var value = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            return Guid.TryParse(value, out var userId)
                ? userId
                : null;
        }
    }

    public bool IsAuthenticated =>
        User.Identity?.IsAuthenticated == true;

    public bool IsInRole(string role)
    {
        return User.IsInRole(role);
    }
}