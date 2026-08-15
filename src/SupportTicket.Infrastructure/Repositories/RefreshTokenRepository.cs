using Microsoft.EntityFrameworkCore;
using SupportTicket.Application.Abstractions.Persistence.Repositories;
using SupportTicket.Domain.Entities;
using SupportTicket.Infrastructure.Persistence;

namespace SupportTicket.Infrastructure.Repositories;

public sealed class RefreshTokenRepository(
    AppDbContext context) : IRefreshTokenRepository
{
    public async Task<RefreshToken?> GetByTokenAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        return await context.RefreshTokens
            .FirstOrDefaultAsync(
                x => x.Token == token,
                cancellationToken);
    }

    public async Task AddAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken = default)
    {
        await context.RefreshTokens.AddAsync(
            refreshToken,
            cancellationToken);
    }

    public Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}