namespace SupportTicket.Application.Abstractions.Authentication;

public sealed record LoginRequest(
    string Email,
    string Password);