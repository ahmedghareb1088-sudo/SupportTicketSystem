using SupportTicket.Application.DTOs.Authentication;

namespace SupportTicket.Application.Abstractions.Users;

public interface IUserService
{
    Task<IReadOnlyList<UserDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<UserDto> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task ActivateAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task ChangeRoleAsync(
        Guid userId,
        int role,
        CancellationToken cancellationToken = default);
}