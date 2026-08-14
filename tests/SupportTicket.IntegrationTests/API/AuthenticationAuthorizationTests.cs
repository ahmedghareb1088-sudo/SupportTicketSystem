using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SupportTicket.Application.Abstractions.Authentication;
using SupportTicket.Application.DTOs.Tickets;
using SupportTicket.IntegrationTests.Infrastructure;

namespace SupportTicket.IntegrationTests.API;

public sealed class AuthenticationAuthorizationTests
    : IClassFixture<SupportTicketApiFactory>
{
    private readonly HttpClient _client;

    public AuthenticationAuthorizationTests(
        SupportTicketApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetTickets_WithoutAuthentication_ReturnsUnauthorized()
    {
        ClearAuthorization();

        var response = await _client.GetAsync("/api/tickets");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task Login_WithValidCustomerCredentials_ReturnsAccessToken()
    {
        ClearAuthorization();

        var request = new LoginRequest(
            "customer@supporttickets.local",
            "Customer123!");

        var response = await _client.PostAsJsonAsync(
            "/api/auth/login",
            request);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var loginResponse =
            await response.Content.ReadFromJsonAsync<LoginResponse>();

        Assert.NotNull(loginResponse);

        Assert.False(
            string.IsNullOrWhiteSpace(
                loginResponse.AccessToken));

        Assert.False(
            string.IsNullOrWhiteSpace(
                loginResponse.RefreshToken));

        Assert.Equal(
            "customer@supporttickets.local",
            loginResponse.User.Email);
    }

    [Fact]
    public async Task GetTickets_WithValidCustomerToken_ReturnsOk()
    {
        var loginResponse = await LoginAsync(
            new LoginRequest(
                "customer@supporttickets.local",
                "Customer123!"));

        SetAuthorization(loginResponse.AccessToken);

        var response =
            await _client.GetAsync("/api/tickets");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ReturnsUnauthorized()
    {
        ClearAuthorization();

        var request = new LoginRequest(
            "customer@supporttickets.local",
            "WrongPassword123!");

        var response = await _client.PostAsJsonAsync(
            "/api/auth/login",
            request);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task GetTickets_WithInvalidToken_ReturnsUnauthorized()
    {
        SetAuthorization("this-is-not-a-valid-jwt");

        var response =
            await _client.GetAsync("/api/tickets");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task Customer_CanCreateTicket()
    {
        var loginResponse = await LoginAsync(
            new LoginRequest(
                "customer@supporttickets.local",
                "Customer123!"));

        SetAuthorization(loginResponse.AccessToken);

        var request = new
        {
            title = "Integration Test Ticket",
            description = "Created by customer integration test.",
            priority = 0
        };

        var response = await _client.PostAsJsonAsync(
            "/api/tickets",
            request);

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);
    }

    [Fact]
    public async Task Customer_CannotAssignTicket()
    {
        var loginResponse = await LoginAsync(
            new LoginRequest(
                "customer@supporttickets.local",
                "Customer123!"));

        SetAuthorization(loginResponse.AccessToken);

        var request = new
        {
            userId = Guid.NewGuid()
        };

        var response = await _client.PutAsJsonAsync(
            $"/api/tickets/{Guid.NewGuid()}/assignment",
            request);

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }

    [Fact]
    public async Task SupportAgent_CanAccessTickets()
    {
        var loginResponse = await LoginAsync(
            new LoginRequest(
                "agent@supporttickets.local",
                "Agent123!"));

        SetAuthorization(loginResponse.AccessToken);

        var response =
            await _client.GetAsync("/api/tickets");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }

    [Fact]
    public async Task SupportAgent_CanChangeTicketStatus()
    {
        // Login as customer and create a real ticket.
        var customerLogin = await LoginAsync(
            new LoginRequest(
                "customer@supporttickets.local",
                "Customer123!"));

        SetAuthorization(customerLogin.AccessToken);

        var createRequest = new
        {
            title = "Agent Status Test Ticket",
            description = "Ticket used to verify agent authorization.",
            priority = 0
        };

        var createResponse = await _client.PostAsJsonAsync(
            "/api/tickets",
            createRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        var ticket =
            await createResponse.Content
                .ReadFromJsonAsync<TicketDto>();

        Assert.NotNull(ticket);

        // Login as support agent.
        var agentLogin = await LoginAsync(
            new LoginRequest(
                "agent@supporttickets.local",
                "Agent123!"));

        SetAuthorization(agentLogin.AccessToken);

        // Open -> InProgress.
        var statusRequest = new
        {
            status = 2
        };

        var response = await _client.PutAsJsonAsync(
            $"/api/tickets/{ticket.Id}/status",
            statusRequest);

        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);
    }

    [Fact]
    public async Task Customer_CannotAccessAnotherCustomersTicket()
    {
        // Customer B logs in.
        var customerBLogin = await LoginAsync(
            new LoginRequest(
                "customer.b@supporttickets.local",
                "CustomerB123!"));

        SetAuthorization(customerBLogin.AccessToken);

        // Customer B creates a ticket.
        var createRequest = new
        {
            title = "Customer B Private Ticket",
            description = "This ticket belongs to Customer B.",
            priority = 0
        };

        var createResponse = await _client.PostAsJsonAsync(
            "/api/tickets",
            createRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        var customerBTicket =
            await createResponse.Content
                .ReadFromJsonAsync<TicketDto>();

        Assert.NotNull(customerBTicket);

        // Customer A logs in.
        var customerALogin = await LoginAsync(
            new LoginRequest(
                "customer@supporttickets.local",
                "Customer123!"));

        SetAuthorization(customerALogin.AccessToken);

        // Customer A attempts to access Customer B's ticket.
        var response = await _client.GetAsync(
            $"/api/tickets/{customerBTicket.Id}");

        Assert.Equal(
            HttpStatusCode.Forbidden,
            response.StatusCode);
    }
[Fact]
public async Task Administrator_CanAssignTicketToSupportAgent()
{
    // Customer creates the ticket.
    var customerLogin = await LoginAsync(
        new LoginRequest(
            "customer@supporttickets.local",
            "Customer123!"));

    SetAuthorization(customerLogin.AccessToken);

    var createRequest = new
    {
        title = "Administrator Assignment Test",
        description = "Ticket used to verify administrator assignment.",
        priority = 1
    };

    var createResponse = await _client.PostAsJsonAsync(
        "/api/tickets",
        createRequest);

    Assert.Equal(
        HttpStatusCode.Created,
        createResponse.StatusCode);

    var ticket =
        await createResponse.Content
            .ReadFromJsonAsync<TicketDto>();

    Assert.NotNull(ticket);

    // Login as support agent only to obtain the agent ID.
    var agentLogin = await LoginAsync(
        new LoginRequest(
            "agent@supporttickets.local",
            "Agent123!"));

    var agentId = agentLogin.User.Id;

    // Login as administrator LAST.
    var adminLogin = await LoginAsync(
        new LoginRequest(
            "admin@supporttickets.local",
            "Admin123!"));

    SetAuthorization(adminLogin.AccessToken);

    var assignmentRequest = new
    {
        userId = agentId
    };

    var response = await _client.PutAsJsonAsync(
        $"/api/tickets/{ticket.Id}/assignment",
        assignmentRequest);

    Assert.Equal(
        HttpStatusCode.NoContent,
        response.StatusCode);

    // Verify assignment.
    var getResponse = await _client.GetAsync(
        $"/api/tickets/{ticket.Id}");

    Assert.Equal(
        HttpStatusCode.OK,
        getResponse.StatusCode);

    var assignedTicket =
        await getResponse.Content
            .ReadFromJsonAsync<TicketDto>();

    Assert.NotNull(assignedTicket);

    Assert.Equal(
        agentId,
        assignedTicket.AssignedToUserId);
}
[Fact]
public async Task SupportAgent_CannotAssignTicket()
{
    // Customer creates the ticket.
    var customerLogin = await LoginAsync(
        new LoginRequest(
            "customer@supporttickets.local",
            "Customer123!"));

    SetAuthorization(customerLogin.AccessToken);

    var createRequest = new
    {
        title = "Support Agent Assignment Test",
        description = "Ticket used to verify agent cannot assign.",
        priority = 1
    };

    var createResponse = await _client.PostAsJsonAsync(
        "/api/tickets",
        createRequest);

    Assert.Equal(
        HttpStatusCode.Created,
        createResponse.StatusCode);

    var ticket =
        await createResponse.Content
            .ReadFromJsonAsync<TicketDto>();

    Assert.NotNull(ticket);

    // Get the target agent ID.
    var agentLogin = await LoginAsync(
        new LoginRequest(
            "agent@supporttickets.local",
            "Agent123!"));

    var agentId = agentLogin.User.Id;

    // Login as support agent.
    SetAuthorization(agentLogin.AccessToken);

    var assignmentRequest = new
    {
        userId = agentId
    };

    var response = await _client.PutAsJsonAsync(
        $"/api/tickets/{ticket.Id}/assignment",
        assignmentRequest);

    Assert.Equal(
        HttpStatusCode.Forbidden,
        response.StatusCode);
}
[Fact]
public async Task Administrator_CannotAssignTicketToCustomer()
{
    // Customer creates the ticket.
    var customerLogin = await LoginAsync(
        new LoginRequest(
            "customer@supporttickets.local",
            "Customer123!"));

    SetAuthorization(customerLogin.AccessToken);

    var createRequest = new
    {
        title = "Invalid Customer Assignment Test",
        description = "Ticket must not be assigned to a customer.",
        priority = 1
    };

    var createResponse = await _client.PostAsJsonAsync(
        "/api/tickets",
        createRequest);

    Assert.Equal(
        HttpStatusCode.Created,
        createResponse.StatusCode);

    var ticket =
        await createResponse.Content
            .ReadFromJsonAsync<TicketDto>();

    Assert.NotNull(ticket);

    // Get a real customer ID.
    var targetCustomerLogin = await LoginAsync(
        new LoginRequest(
            "customer@supporttickets.local",
            "Customer123!"));

    var customerId = targetCustomerLogin.User.Id;

    // Login as administrator LAST.
    var adminLogin = await LoginAsync(
        new LoginRequest(
            "admin@supporttickets.local",
            "Admin123!"));

    SetAuthorization(adminLogin.AccessToken);

    var assignmentRequest = new
    {
        userId = customerId
    };

    var response = await _client.PutAsJsonAsync(
        $"/api/tickets/{ticket.Id}/assignment",
        assignmentRequest);

    Assert.Equal(
        HttpStatusCode.BadRequest,
        response.StatusCode);
}
    private async Task<LoginResponse> LoginAsync(
        LoginRequest request)
    {
        ClearAuthorization();

        var response = await _client.PostAsJsonAsync(
            "/api/auth/login",
            request);

        response.EnsureSuccessStatusCode();

        var loginResponse =
            await response.Content
                .ReadFromJsonAsync<LoginResponse>();

        Assert.NotNull(loginResponse);

        return loginResponse;
    }

    private void SetAuthorization(string accessToken)
    {
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                accessToken);
    }

    private void ClearAuthorization()
    {
        _client.DefaultRequestHeaders.Authorization = null;
    }
}
