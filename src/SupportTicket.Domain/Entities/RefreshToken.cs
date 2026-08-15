using SupportTicket.Domain.Common;

namespace SupportTicket.Domain.Entities;

public sealed class RefreshToken : BaseEntity
{
    private RefreshToken()
    {
    }

    public RefreshToken(
        Guid userId,
        string token,
        DateTime expiresAtUtc)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("User is required.");
        }

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new DomainException("Refresh token is required.");
        }

        if (expiresAtUtc <= DateTime.UtcNow)
        {
            throw new DomainException(
                "Refresh token expiration must be in the future.");
        }

        UserId = userId;
        Token = token;
        ExpiresAtUtc = expiresAtUtc;
    }

    public Guid UserId { get; private set; }

    public string Token { get; private set; } = null!;

    public DateTime ExpiresAtUtc { get; private set; }

    public DateTime? RevokedAtUtc { get; private set; }

    public bool IsRevoked => RevokedAtUtc.HasValue;

    public bool IsExpired => DateTime.UtcNow >= ExpiresAtUtc;

    public bool IsActive => !IsRevoked && !IsExpired;

    public void Revoke()
    {
        if (IsRevoked)
        {
            return;
        }

        RevokedAtUtc = DateTime.UtcNow;
        MarkAsUpdated();
    }
}