namespace SupportTicket.Application.Abstractions.Authentication;

public sealed record LogoutRequest(
    string RefreshToken);