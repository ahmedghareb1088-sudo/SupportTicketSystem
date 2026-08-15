namespace SupportTicket.Application.DTOs.Authentication;

public sealed record UserDto(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    int Role,
    bool IsActive);