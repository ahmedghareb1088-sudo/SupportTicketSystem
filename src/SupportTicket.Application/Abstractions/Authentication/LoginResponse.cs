using SupportTicket.Application.DTOs.Authentication;

namespace SupportTicket.Application.Abstractions.Authentication;

public sealed record LoginResponse(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    UserDto User);