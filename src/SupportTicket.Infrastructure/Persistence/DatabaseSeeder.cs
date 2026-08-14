using Microsoft.EntityFrameworkCore;
using SupportTicket.Application.Abstractions.Authentication.Security;
using SupportTicket.Domain.Entities;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        IPasswordHasher passwordHasher,
        CancellationToken cancellationToken = default)
    {
        await EnsureUserAsync(
            context,
            passwordHasher,
            "admin@supporttickets.local",
            "System",
            "Administrator",
            UserRole.Administrator,
            "Admin123!",
            cancellationToken);

        await EnsureUserAsync(
            context,
            passwordHasher,
            "agent@supporttickets.local",
            "Support",
            "Agent",
            UserRole.SupportAgent,
            "Agent123!",
            cancellationToken);

        await EnsureUserAsync(
            context,
            passwordHasher,
            "customer@supporttickets.local",
            "Test",
            "Customer",
            UserRole.Customer,
            "Customer123!",
            cancellationToken);

        await EnsureUserAsync(
            context,
            passwordHasher,
            "customer.b@supporttickets.local",
            "Test",
            "Customer B",
            UserRole.Customer,
            "CustomerB123!",
            cancellationToken);
    }

    private static async Task EnsureUserAsync(
        AppDbContext context,
        IPasswordHasher passwordHasher,
        string email,
        string firstName,
        string lastName,
        UserRole role,
        string password,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        var existingUser = await context.Users
            .FirstOrDefaultAsync(
                x => x.Email == normalizedEmail,
                cancellationToken);

        if (existingUser is not null)
        {
            return;
        }

        var user = new ApplicationUser(
            firstName,
            lastName,
            normalizedEmail,
            role);

        user.SetPasswordHash(
            passwordHasher.Hash(password));

        context.Users.Add(user);

        await context.SaveChangesAsync(cancellationToken);
    }
}