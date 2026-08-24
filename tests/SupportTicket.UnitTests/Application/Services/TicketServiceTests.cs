using Moq;
using SupportTicket.Application.Abstractions.CurrentUser;
using SupportTicket.Application.Abstractions.Persistence.Repositories;
using SupportTicket.Application.DTOs.Tickets;
using SupportTicket.Application.Exceptions;
using SupportTicket.Application.Services.Tickets;
using SupportTicket.Domain.Entities;
using SupportTicket.Domain.Enums;
using SupportTicket.Application.Abstractions.Notifications;
using SupportTicket.Application.Abstractions.Notifications.Contracts;

namespace SupportTicket.UnitTests.Application.Services;

public sealed class TicketServiceTests
{
    private readonly Mock<ITicketRepository> _ticketRepository = new();
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<ITicketActivityRepository> _activityRepository = new();
    private readonly Mock<ICurrentUserService> _currentUserService = new();
private readonly Mock<ITicketNotificationService> _ticketNotificationService = new();

   private TicketService CreateService()
{
    return new TicketService(
        _ticketRepository.Object,
        _userRepository.Object,
        _activityRepository.Object,
        _currentUserService.Object,
        _ticketNotificationService.Object);
}

    [Fact]
    public async Task GetByIdAsync_TicketDoesNotExist_ShouldThrowNotFound()
    {
        var ticketId = Guid.NewGuid();

        _ticketRepository
            .Setup(x => x.GetByIdAsync(
                ticketId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Ticket?)null);

        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(
            () => service.GetByIdAsync(ticketId));
    }

    [Fact]
    public async Task GetByIdAsync_CustomerOwnTicket_ShouldBeAllowed()
    {
        var customerId = Guid.NewGuid();

        var ticket = CreateTicket(customerId);

        _ticketRepository
            .Setup(x => x.GetByIdAsync(
                ticket.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticket);

        _currentUserService
            .Setup(x => x.IsInRole(UserRole.Customer.ToString()))
            .Returns(true);

        _currentUserService
            .SetupGet(x => x.UserId)
            .Returns(customerId);

        var service = CreateService();

        var result = await service.GetByIdAsync(ticket.Id);

        Assert.NotNull(result);
        Assert.Equal(ticket.Id, result.Id);
        Assert.Equal(customerId, result.CreatedByUserId);
    }

    [Fact]
    public async Task GetByIdAsync_CustomerOtherUsersTicket_ShouldThrowForbidden()
    {
        var customerA = Guid.NewGuid();
        var customerB = Guid.NewGuid();

        var ticket = CreateTicket(customerB);

        _ticketRepository
            .Setup(x => x.GetByIdAsync(
                ticket.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticket);

        _currentUserService
            .Setup(x => x.IsInRole(UserRole.Customer.ToString()))
            .Returns(true);

        _currentUserService
            .SetupGet(x => x.UserId)
            .Returns(customerA);

        var service = CreateService();

        await Assert.ThrowsAsync<ForbiddenException>(
            () => service.GetByIdAsync(ticket.Id));
    }

    [Fact]
    public async Task GetByIdAsync_CustomerWithoutUserId_ShouldThrowUnauthorized()
    {
        var ticket = CreateTicket(Guid.NewGuid());

        _ticketRepository
            .Setup(x => x.GetByIdAsync(
                ticket.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticket);

        _currentUserService
            .Setup(x => x.IsInRole(UserRole.Customer.ToString()))
            .Returns(true);

        _currentUserService
            .SetupGet(x => x.UserId)
            .Returns((Guid?)null);

        var service = CreateService();

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.GetByIdAsync(ticket.Id));
    }

    [Fact]
    public async Task CreateAsync_UnauthenticatedUser_ShouldThrowUnauthorized()
    {
        _currentUserService
            .SetupGet(x => x.IsAuthenticated)
            .Returns(false);

        _currentUserService
            .SetupGet(x => x.UserId)
            .Returns((Guid?)null);

        var service = CreateService();

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.CreateAsync(
                "Test ticket",
                "Test description",
                TicketPriority.Medium));
    }

    [Fact]
    public async Task CreateAsync_AuthenticatedUser_ShouldCreateTicketAndActivity()
    {
        var userId = Guid.NewGuid();

        _currentUserService
            .SetupGet(x => x.IsAuthenticated)
            .Returns(true);

        _currentUserService
            .SetupGet(x => x.UserId)
            .Returns(userId);

        var service = CreateService();

        var result = await service.CreateAsync(
            "Test ticket",
            "Test description",
            TicketPriority.High);

        Assert.NotNull(result);
        Assert.Equal("Test ticket", result.Title);
        Assert.Equal("Test description", result.Description);
        Assert.Equal((int)TicketPriority.High, result.Priority);
        Assert.Equal(userId, result.CreatedByUserId);

        _ticketRepository.Verify(
            x => x.AddAsync(
                It.Is<Ticket>(t =>
                    t.Title == "Test ticket" &&
                    t.Description == "Test description" &&
                    t.Priority == TicketPriority.High &&
                    t.CreatedByUserId == userId),
                It.IsAny<CancellationToken>()),
            Times.Once);

     _activityRepository.Verify(
    x => x.AddAsync(
        It.Is<TicketActivity>(a =>
            a.TicketId == result.Id &&
            a.PerformedByUserId == userId &&
            a.Type == TicketActivityType.Created &&
            a.Description == "Ticket created."),
        It.IsAny<CancellationToken>()),
    Times.Once);

        _ticketRepository.Verify(
            x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
[Fact]
public async Task AssignAsync_NonAdministrator_ShouldThrowForbidden()
{
    var ticketId = Guid.NewGuid();

    _currentUserService
        .SetupGet(x => x.IsAuthenticated)
        .Returns(true);

    _currentUserService
        .SetupGet(x => x.UserId)
        .Returns(Guid.NewGuid());

    _currentUserService
        .Setup(x => x.IsInRole(UserRole.Administrator.ToString()))
        .Returns(false);

    var service = CreateService();

    await Assert.ThrowsAsync<ForbiddenException>(
       () => service.AssignAsync(
    ticketId,
    Guid.NewGuid(),
    "AAAAAAAAB9E="));
}

[Fact]
public async Task AssignAsync_UnauthenticatedUser_ShouldThrowUnauthorized()
{
    _currentUserService
        .SetupGet(x => x.IsAuthenticated)
        .Returns(false);

    _currentUserService
        .SetupGet(x => x.UserId)
        .Returns((Guid?)null);

    var service = CreateService();

    await Assert.ThrowsAsync<UnauthorizedAccessException>(
       () => service.AssignAsync(
    Guid.NewGuid(),
    Guid.NewGuid(),
    "AAAAAAAAB9E="));
}

[Fact]
public async Task AssignAsync_UserDoesNotExist_ShouldThrowInvalidOperation()
{
    var adminId = Guid.NewGuid();
    var ticket = CreateTicket(Guid.NewGuid());
    var agentId = Guid.NewGuid();

    SetupAdministrator(adminId);

    _ticketRepository
        .Setup(x => x.GetByIdAsync(
            ticket.Id,
            It.IsAny<CancellationToken>()))
        .ReturnsAsync(ticket);

    _userRepository
        .Setup(x => x.GetByIdAsync(
            agentId,
            It.IsAny<CancellationToken>()))
        .ReturnsAsync((ApplicationUser?)null);

    var service = CreateService();

    var exception = await Assert.ThrowsAsync<InvalidOperationException>(
      () => service.AssignAsync(
    ticket.Id,
    agentId,
    "AAAAAAAAB9E="));

    Assert.Equal(
        "The specified user was not found.",
        exception.Message);
}

[Fact]
public async Task AssignAsync_InactiveUser_ShouldThrowInvalidOperation()
{
    var adminId = Guid.NewGuid();
    var ticket = CreateTicket(Guid.NewGuid());
    var agent = CreateSupportAgent();

    agent.Deactivate();

    SetupAdministrator(adminId);

    _ticketRepository
        .Setup(x => x.GetByIdAsync(
            ticket.Id,
            It.IsAny<CancellationToken>()))
        .ReturnsAsync(ticket);

    _userRepository
        .Setup(x => x.GetByIdAsync(
            agent.Id,
            It.IsAny<CancellationToken>()))
        .ReturnsAsync(agent);

    var service = CreateService();

    var exception = await Assert.ThrowsAsync<InvalidOperationException>(
       () => service.AssignAsync(
    ticket.Id,
    agent.Id,
    "AAAAAAAAB9E="));

    Assert.Equal(
        "The specified support agent is inactive.",
        exception.Message);
}

[Fact]
public async Task AssignAsync_NonSupportAgent_ShouldThrowInvalidOperation()
{
    var adminId = Guid.NewGuid();
    var ticket = CreateTicket(Guid.NewGuid());

    var user = new ApplicationUser(
        "Test",
        "User",
        "test@example.com",
        UserRole.Customer);

    SetupAdministrator(adminId);

    _ticketRepository
        .Setup(x => x.GetByIdAsync(
            ticket.Id,
            It.IsAny<CancellationToken>()))
        .ReturnsAsync(ticket);

    _userRepository
        .Setup(x => x.GetByIdAsync(
            user.Id,
            It.IsAny<CancellationToken>()))
        .ReturnsAsync(user);

    var service = CreateService();

    var exception = await Assert.ThrowsAsync<InvalidOperationException>(
       () => service.AssignAsync(
    ticket.Id,
    user.Id,
    "AAAAAAAAB9E="));

    Assert.Equal(
        "Tickets can only be assigned to support agents.",
        exception.Message);
}

[Fact]
public async Task AssignAsync_ActiveSupportAgent_ShouldAssignTicket()
{
    var adminId = Guid.NewGuid();
    var ticket = CreateTicket(Guid.NewGuid());
    var agent = CreateSupportAgent();

    SetupAdministrator(adminId);

    _ticketRepository
        .Setup(x => x.GetByIdAsync(
            ticket.Id,
            It.IsAny<CancellationToken>()))
        .ReturnsAsync(ticket);

    _userRepository
        .Setup(x => x.GetByIdAsync(
            agent.Id,
            It.IsAny<CancellationToken>()))
        .ReturnsAsync(agent);

    var service = CreateService();

   await service.AssignAsync(
    ticket.Id,
    agent.Id,
    "AAAAAAAAB9E=");

    Assert.Equal(agent.Id, ticket.AssignedToUserId);

    _ticketRepository.Verify(
        x => x.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
        Times.Once);
}

[Fact]
public async Task UnassignAsync_NonAdministrator_ShouldThrowForbidden()
{
    _currentUserService
        .SetupGet(x => x.IsAuthenticated)
        .Returns(true);

    _currentUserService
        .SetupGet(x => x.UserId)
        .Returns(Guid.NewGuid());

    _currentUserService
        .Setup(x => x.IsInRole(UserRole.Administrator.ToString()))
        .Returns(false);

    var service = CreateService();

    await Assert.ThrowsAsync<ForbiddenException>(
        () => service.UnassignAsync(Guid.NewGuid()));
}

[Fact]
public async Task UnassignAsync_Administrator_ShouldUnassignTicket()
{
    var adminId = Guid.NewGuid();
    var ticket = CreateTicket(Guid.NewGuid());

    ticket.AssignTo(Guid.NewGuid());

    SetupAdministrator(adminId);

    _ticketRepository
        .Setup(x => x.GetByIdAsync(
            ticket.Id,
            It.IsAny<CancellationToken>()))
        .ReturnsAsync(ticket);

    var service = CreateService();

    await service.UnassignAsync(ticket.Id);

    Assert.Null(ticket.AssignedToUserId);

    _ticketRepository.Verify(
        x => x.SaveChangesAsync(
            It.IsAny<CancellationToken>()),
        Times.Once);
}
[Fact]
public async Task GetAllAsync_PageLessThanOne_ShouldThrowArgumentException()
{
    var parameters = new TicketQueryParameters
    {
        Page = 0,
        PageSize = 20
    };

    var service = CreateService();

    var exception = await Assert.ThrowsAsync<ArgumentException>(
        () => service.GetAllAsync(parameters));

    Assert.Equal(
        "Page must be greater than or equal to 1.",
        exception.Message);
}

[Fact]
public async Task GetAllAsync_PageSizeLessThanOne_ShouldThrowArgumentException()
{
    var parameters = new TicketQueryParameters
    {
        Page = 1,
        PageSize = 0
    };

    var service = CreateService();

    var exception = await Assert.ThrowsAsync<ArgumentException>(
        () => service.GetAllAsync(parameters));

    Assert.Equal(
        "Page size must be between 1 and 100.",
        exception.Message);
}

[Fact]
public async Task GetAllAsync_PageSizeGreaterThan100_ShouldThrowArgumentException()
{
    var parameters = new TicketQueryParameters
    {
        Page = 1,
        PageSize = 101
    };

    var service = CreateService();

    var exception = await Assert.ThrowsAsync<ArgumentException>(
        () => service.GetAllAsync(parameters));

    Assert.Equal(
        "Page size must be between 1 and 100.",
        exception.Message);
}

[Fact]
public async Task GetAllAsync_CustomerWithoutUserId_ShouldThrowUnauthorized()
{
    var parameters = new TicketQueryParameters();

    _currentUserService
        .Setup(x => x.IsInRole(UserRole.Customer.ToString()))
        .Returns(true);

    _currentUserService
        .SetupGet(x => x.UserId)
        .Returns((Guid?)null);

    var service = CreateService();

    await Assert.ThrowsAsync<UnauthorizedAccessException>(
        () => service.GetAllAsync(parameters));
}

[Fact]
public async Task GetAllAsync_Customer_ShouldPassCustomerIdToRepository()
{
    var customerId = Guid.NewGuid();

    var ticket = CreateTicket(customerId);

    _currentUserService
        .Setup(x => x.IsInRole(UserRole.Customer.ToString()))
        .Returns(true);

    _currentUserService
        .SetupGet(x => x.UserId)
        .Returns(customerId);

    _ticketRepository
        .Setup(x => x.GetPagedAsync(
    It.IsAny<TicketQueryParameters>(),
    customerId,
    null,
    It.IsAny<CancellationToken>()))
        .ReturnsAsync(
            (
                (IReadOnlyList<Ticket>)new List<Ticket>
                {
                    ticket
                },
                1));

    var parameters = new TicketQueryParameters
    {
        Page = 1,
        PageSize = 20
    };

    var service = CreateService();

    var result = await service.GetAllAsync(parameters);

    Assert.Single(result.Items);
    Assert.Equal(1, result.TotalCount);
    Assert.Equal(1, result.TotalPages);

   _ticketRepository.Verify(
    x => x.GetPagedAsync(
        It.IsAny<TicketQueryParameters>(),
        customerId,
        null,
        It.IsAny<CancellationToken>()),
    Times.Once);
}


[Fact]
public async Task GetAllAsync_Administrator_ShouldNotApplyCustomerFilter()
{
    var adminId = Guid.NewGuid();

    _currentUserService
        .Setup(x => x.IsInRole(UserRole.Administrator.ToString()))
        .Returns(true);

    _currentUserService
        .SetupGet(x => x.UserId)
        .Returns(adminId);

    _ticketRepository
        .Setup(x => x.GetPagedAsync(
            It.IsAny<TicketQueryParameters>(),
            null,
            null,
            It.IsAny<CancellationToken>()))
        .ReturnsAsync(
            (
                (IReadOnlyList<Ticket>)Array.Empty<Ticket>(),
                0));

    var parameters = new TicketQueryParameters
    {
        Page = 1,
        PageSize = 20
    };

    var service = CreateService();

    var result = await service.GetAllAsync(parameters);

    Assert.Empty(result.Items);
    Assert.Equal(0, result.TotalCount);
    Assert.Equal(0, result.TotalPages);
}
[Fact]
public async Task GetAllAsync_ShouldCalculateTotalPagesCorrectly()
{
    var tickets = new List<Ticket>
    {
        CreateTicket(Guid.NewGuid()),
        CreateTicket(Guid.NewGuid()),
        CreateTicket(Guid.NewGuid()),
        CreateTicket(Guid.NewGuid()),
        CreateTicket(Guid.NewGuid())
    };

    _ticketRepository
       .Setup(x => x.GetPagedAsync(
    It.IsAny<TicketQueryParameters>(),
    null,
    null,
    It.IsAny<CancellationToken>()))
        .ReturnsAsync(
            (
                (IReadOnlyList<Ticket>)tickets,
                12));

    var parameters = new TicketQueryParameters
    {
        Page = 2,
        PageSize = 5
    };

    var service = CreateService();

    var result = await service.GetAllAsync(parameters);

    Assert.Equal(2, result.Page);
    Assert.Equal(5, result.PageSize);
    Assert.Equal(12, result.TotalCount);
    Assert.Equal(3, result.TotalPages);
    Assert.Equal(5, result.Items.Count);
}
    private static Ticket CreateTicket(Guid createdByUserId)
    {
        return new Ticket(
            "Test ticket",
            "Test description",
            TicketPriority.Medium,
            createdByUserId);
    }
private void SetupAdministrator(Guid adminId)
{
    _currentUserService
        .SetupGet(x => x.IsAuthenticated)
        .Returns(true);

    _currentUserService
        .SetupGet(x => x.UserId)
        .Returns(adminId);

    _currentUserService
        .Setup(x => x.IsInRole(UserRole.Administrator.ToString()))
        .Returns(true);
}

private static ApplicationUser CreateSupportAgent()
{
    return new ApplicationUser(
        "Support",
        "Agent",
        $"agent-{Guid.NewGuid()}@example.com",
        UserRole.SupportAgent);
}
}