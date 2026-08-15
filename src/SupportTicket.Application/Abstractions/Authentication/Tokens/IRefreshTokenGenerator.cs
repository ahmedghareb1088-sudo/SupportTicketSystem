namespace SupportTicket.Application.Abstractions.Authentication.Tokens;

public interface IRefreshTokenGenerator
{
    RefreshTokenResult Generate();
}

public sealed record RefreshTokenResult(
    string Token,
    DateTime ExpiresAtUtc);