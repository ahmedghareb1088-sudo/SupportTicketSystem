namespace SupportTicket.Application.Abstractions.CurrentUser;

public interface ICurrentUserService
{
    Guid? UserId { get; }

    bool IsAuthenticated { get; }

    bool IsInRole(string role);
}