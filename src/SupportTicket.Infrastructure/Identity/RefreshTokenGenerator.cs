using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using SupportTicket.Application.Abstractions.Authentication.Tokens;

namespace SupportTicket.Infrastructure.Identity;

public sealed class RefreshTokenGenerator(
    IOptions<JwtOptions> options) : IRefreshTokenGenerator
{
    private const int TokenSize = 64;

    private readonly JwtOptions _options = options.Value;

    public RefreshTokenResult Generate()
    {
        if (_options.RefreshTokenExpirationDays <= 0)
        {
            throw new InvalidOperationException(
                "JWT RefreshTokenExpirationDays must be greater than zero.");
        }

        var bytes = RandomNumberGenerator.GetBytes(TokenSize);

        var token = Convert.ToBase64String(bytes);

        var expiresAtUtc = DateTime.UtcNow.AddDays(
            _options.RefreshTokenExpirationDays);

        return new RefreshTokenResult(
            token,
            expiresAtUtc);
    }
}