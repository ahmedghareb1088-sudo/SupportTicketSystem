using Microsoft.Extensions.DependencyInjection;

using SupportTicket.Application.Abstractions.Authentication;
using SupportTicket.Application.Abstractions.Comments;
using SupportTicket.Application.Abstractions.Dashboard;
using SupportTicket.Application.Abstractions.Tickets;
using SupportTicket.Application.Abstractions.TimeTracking;
using SupportTicket.Application.Abstractions.Users;

using SupportTicket.Application.Services.Authentication;
using SupportTicket.Application.Services.Comments;
using SupportTicket.Application.Services.Dashboard;
using SupportTicket.Application.Services.Tickets;
using SupportTicket.Application.Services.Tickets.Activities;
using SupportTicket.Application.Services.TimeTracking;
using SupportTicket.Application.Services.Users;

namespace SupportTicket.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<
            IAuthenticationService,
            AuthenticationService>();

        services.AddScoped<
            ITicketService,
            TicketService>();

        services.AddScoped<
            ICommentService,
            CommentService>();

        services.AddScoped<
            ITimeTrackingService,
            TimeTrackingService>();

        services.AddScoped<
            ITicketActivityService,
            TicketActivityService>();

        services.AddScoped<
            IDashboardService,
            DashboardService>();

        services.AddScoped<
            IUserService,
            UserService>();

        return services;
    }
}