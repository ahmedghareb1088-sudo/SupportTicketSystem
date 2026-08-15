namespace SupportTicket.Application.Abstractions.Authentication;

public sealed record RefreshTokenRequest(
    string RefreshToken);