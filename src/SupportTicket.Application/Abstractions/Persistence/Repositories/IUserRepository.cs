using SupportTicket.Domain.Entities;

namespace SupportTicket.Application.Abstractions.Persistence.Repositories;

public interface IUserRepository
{
    Task<ApplicationUser?> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<ApplicationUser?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ApplicationUser>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<int> CountAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        ApplicationUser user,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}