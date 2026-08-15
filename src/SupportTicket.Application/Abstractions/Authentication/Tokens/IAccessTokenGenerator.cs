using SupportTicket.Domain.Entities;

namespace SupportTicket.Application.Abstractions.Authentication.Tokens;

public interface IAccessTokenGenerator
{
    AccessTokenResult Generate(ApplicationUser user);
}

public sealed record AccessTokenResult(
    string Token,
    DateTime ExpiresAtUtc);