using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SupportTicket.IntegrationTests.Infrastructure;

public sealed class SupportTicketApiFactory
    : WebApplicationFactory<Program>
{
    public SupportTicketApiFactory()
    {
        Environment.SetEnvironmentVariable(
            "ConnectionStrings__DefaultConnection",
            "Server=(localdb)\\MSSQLLocalDB;Database=SupportTicketSystemIntegrationTestsDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True");

        Environment.SetEnvironmentVariable(
            "Jwt__Issuer",
            "SupportTicketSystem");

        Environment.SetEnvironmentVariable(
            "Jwt__Audience",
            "SupportTicketSystem.API");

        Environment.SetEnvironmentVariable(
            "Jwt__SecretKey",
            "SupportTicketSystem-IntegrationTests-Secret-Key-2026-Do-Not-Use-In-Production");

        Environment.SetEnvironmentVariable(
            "Jwt__AccessTokenExpirationMinutes",
            "60");

        Environment.SetEnvironmentVariable(
            "Jwt__RefreshTokenExpirationDays",
            "7");
    }

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
    }
}