using SupportTicket.Application.Abstractions.Authentication;
using SupportTicket.Application.Abstractions.Authentication.Security;
using SupportTicket.Application.Abstractions.Authentication.Tokens;
using SupportTicket.Application.Abstractions.Persistence.Repositories;
using SupportTicket.Application.DTOs.Authentication;
using SupportTicket.Application.Exceptions;
using SupportTicket.Domain.Entities;

namespace SupportTicket.Application.Services.Authentication;

public sealed class AuthenticationService(
	IUserRepository userRepository,
	IRefreshTokenRepository refreshTokenRepository,
	IPasswordHasher passwordHasher,
	IAccessTokenGenerator accessTokenGenerator,
	IRefreshTokenGenerator refreshTokenGenerator)
	: IAuthenticationService
{
	public async Task<LoginResponse> LoginAsync(
		LoginRequest request,
		CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(request);

		var email = request.Email.Trim().ToLowerInvariant();

		var user = await userRepository.GetByEmailAsync(
			email,
			cancellationToken);

		if (user is null ||
			!user.IsActive ||
			!passwordHasher.Verify(
				request.Password,
				user.PasswordHash))
		{
			throw new UnauthorizedException(
				"Invalid email or password.");
		}

		var accessToken = accessTokenGenerator.Generate(user);

		var refreshToken = refreshTokenGenerator.Generate();

		var refreshTokenEntity = new RefreshToken(
			user.Id,
			refreshToken.Token,
			refreshToken.ExpiresAtUtc);

		await refreshTokenRepository.AddAsync(
			refreshTokenEntity,
			cancellationToken);

		await refreshTokenRepository.SaveChangesAsync(
			cancellationToken);

		return CreateLoginResponse(
			user,
			accessToken,
			refreshToken.Token);
	}

	public async Task<LoginResponse> RefreshTokenAsync(
		RefreshTokenRequest request,
		CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(request);

		var refreshToken = await refreshTokenRepository.GetByTokenAsync(
			request.RefreshToken,
			cancellationToken);

		if (refreshToken is null ||
			!refreshToken.IsActive)
		{
			throw new UnauthorizedException(
				"Invalid or expired refresh token.");
		}

		var user = await userRepository.GetByIdAsync(
			refreshToken.UserId,
			cancellationToken);

		if (user is null || !user.IsActive)
		{
			throw new UnauthorizedException(
				"User is not available.");
		}

		refreshToken.Revoke();

		var accessToken = accessTokenGenerator.Generate(user);

		var newRefreshToken = refreshTokenGenerator.Generate();

		var newRefreshTokenEntity = new RefreshToken(
			user.Id,
			newRefreshToken.Token,
			newRefreshToken.ExpiresAtUtc);

		await refreshTokenRepository.AddAsync(
			newRefreshTokenEntity,
			cancellationToken);

		await refreshTokenRepository.SaveChangesAsync(
			cancellationToken);

		return CreateLoginResponse(
			user,
			accessToken,
			newRefreshToken.Token);
	}
	public async Task LogoutAsync(
	LogoutRequest request,
	CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(request);

		if (string.IsNullOrWhiteSpace(request.RefreshToken))
		{
			throw new UnauthorizedException(
				"Refresh token is required.");
		}

		var refreshToken = await refreshTokenRepository.GetByTokenAsync(
			request.RefreshToken,
			cancellationToken);

		if (refreshToken is null)
		{
			throw new UnauthorizedException(
				"Invalid refresh token.");
		}

		if (!refreshToken.IsActive)
		{
			throw new UnauthorizedException(
				"Refresh token is already inactive.");
		}

		refreshToken.Revoke();

		await refreshTokenRepository.SaveChangesAsync(
			cancellationToken);
	}
	private static LoginResponse CreateLoginResponse(
		ApplicationUser user,
		AccessTokenResult accessToken,
		string refreshToken)
	{
		var userDto = new UserDto(
			user.Id,
			user.FirstName,
			user.LastName,
			user.FullName,
			user.Email,
			(int)user.Role,
			user.IsActive);

		return new LoginResponse(
			accessToken.Token,
			refreshToken,
			accessToken.ExpiresAtUtc,
			userDto);
	}
}