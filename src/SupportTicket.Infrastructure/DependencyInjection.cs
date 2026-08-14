using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SupportTicket.Application.Abstractions.Authentication.Security;
using SupportTicket.Application.Abstractions.Authentication.Tokens;
using SupportTicket.Application.Abstractions.Persistence.Repositories;
using SupportTicket.Infrastructure.Identity;
using SupportTicket.Infrastructure.Persistence;
using SupportTicket.Infrastructure.Repositories;
using SupportTicket.Application.Abstractions.CurrentUser;



namespace SupportTicket.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found.");

        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });
services.AddHttpContextAccessor();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<ITimeEntryRepository, TimeEntryRepository>();
services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
services.AddScoped<
    ICurrentUserService,
    CurrentUserService>();
services.AddScoped<
    ITicketActivityRepository,
    TicketActivityRepository>();
services.AddScoped<
    IDashboardRepository,
    DashboardRepository>();
        services.Configure<JwtOptions>(
            configuration.GetSection(JwtOptions.SectionName));

        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IAccessTokenGenerator, JwtAccessTokenGenerator>();
        services.AddScoped<IRefreshTokenGenerator, RefreshTokenGenerator>();

        return services;
    }
}