using SupportTicket.Application.Abstractions.Persistence.Repositories;
using SupportTicket.Application.Abstractions.Users;
using SupportTicket.Application.DTOs.Authentication;
using SupportTicket.Application.Exceptions;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.Services.Users;

public sealed class UserService(
    IUserRepository userRepository)
    : IUserService
{
    public async Task<IReadOnlyList<UserDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await userRepository.GetAllAsync(
            cancellationToken);

        return users
            .Select(MapToDto) // // Maps each User entity to a UserDto
			.ToList();         // Materializes the mapped results into a List<UserDto>
	}

    public async Task<UserDto> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(
            userId,
            cancellationToken);

        if (user is null)
        {
            throw new NotFoundException(
                "User was not found.");
        }

        return MapToDto(user);
    }

    public async Task ActivateAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await GetUserAsync(
            userId,
            cancellationToken);

        user.Activate();

        await userRepository.SaveChangesAsync(
            cancellationToken);
    }

    public async Task DeactivateAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await GetUserAsync(
            userId,
            cancellationToken);

        user.Deactivate();

        await userRepository.SaveChangesAsync(
            cancellationToken);
    }

    public async Task ChangeRoleAsync(
        Guid userId,
        int role,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(
                typeof(UserRole),
                role))
        {
            throw new ArgumentException(
                "Invalid user role.");
        }

        var user = await GetUserAsync(
            userId,
            cancellationToken);

        user.ChangeRole(
            (UserRole)role);

        await userRepository.SaveChangesAsync(
            cancellationToken);
    }

    private async Task<SupportTicket.Domain.Entities.ApplicationUser> GetUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(
            userId,
            cancellationToken);

        if (user is null)
        {
            throw new NotFoundException(
                "User was not found.");
        }

        return user;
    }

    private static UserDto MapToDto(
        SupportTicket.Domain.Entities.ApplicationUser user)
    {
        return new UserDto(
            user.Id,
            user.FirstName,
            user.LastName,
            user.FullName,
            user.Email,
            (int)user.Role,
            user.IsActive);
    }
}