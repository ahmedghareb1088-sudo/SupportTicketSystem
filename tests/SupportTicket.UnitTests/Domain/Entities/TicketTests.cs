using SupportTicket.Domain.Common;
using SupportTicket.Domain.Entities;
using SupportTicket.Domain.Enums;

namespace SupportTicket.UnitTests.Domain.Entities;

public sealed class TicketTests
{
	[Fact]
	public void NewTicket_ShouldStartWithOpenStatus()
	{
		var ticket = CreateTicket();

		Assert.Equal(TicketStatus.Open, ticket.Status);
	}

	[Fact]
	public void NewTicket_ShouldSetProvidedPriority()
	{
		var ticket = CreateTicket(TicketPriority.High);

		Assert.Equal(TicketPriority.High, ticket.Priority);
	}

	[Fact]
	public void ChangeStatus_OpenToInProgress_ShouldSucceed()
	{
		var ticket = CreateTicket();

		ticket.ChangeStatus(TicketStatus.InProgress);

		Assert.Equal(
			TicketStatus.InProgress,
			ticket.Status);
	}

	[Fact]
	public void ChangeStatus_InProgressToResolved_ShouldSucceed()
	{
		var ticket = CreateTicket();

		ticket.ChangeStatus(TicketStatus.InProgress);
		ticket.ChangeStatus(TicketStatus.Resolved);

		Assert.Equal(
			TicketStatus.Resolved,
			ticket.Status);

		Assert.NotNull(ticket.ResolvedAtUtc);
	}

	[Fact]
	public void ChangeStatus_ResolvedToClosed_ShouldSucceed()
	{
		var ticket = CreateTicket();

		ticket.ChangeStatus(TicketStatus.InProgress);
		ticket.ChangeStatus(TicketStatus.Resolved);
		ticket.ChangeStatus(TicketStatus.Closed);

		Assert.Equal(
			TicketStatus.Closed,
			ticket.Status);

		Assert.NotNull(ticket.ResolvedAtUtc);
		Assert.NotNull(ticket.ClosedAtUtc);
	}

	[Fact]
	public void ChangeStatus_OpenToResolved_ShouldThrow()
	{
		var ticket = CreateTicket();

		var exception = Assert.Throws<DomainException>(
			() => ticket.ChangeStatus(TicketStatus.Resolved));

		Assert.Contains(
			"Invalid ticket status transition",
			exception.Message);
	}

	[Fact]
	public void ChangeStatus_OpenToClosed_ShouldThrow()
	{
		var ticket = CreateTicket();

		var exception = Assert.Throws<DomainException>(
			() => ticket.ChangeStatus(TicketStatus.Closed));

		Assert.Contains(
			"Invalid ticket status transition",
			exception.Message);
	}

	[Fact]
	public void ChangeStatus_InProgressToOpen_ShouldThrow()
	{
		var ticket = CreateTicket();

		ticket.ChangeStatus(TicketStatus.InProgress);

		var exception = Assert.Throws<DomainException>(
			() => ticket.ChangeStatus(TicketStatus.Open));

		Assert.Contains(
			"Invalid ticket status transition",
			exception.Message);
	}

	[Fact]
	public void ChangeStatus_InProgressToClosed_ShouldThrow()
	{
		var ticket = CreateTicket();

		ticket.ChangeStatus(TicketStatus.InProgress);

		var exception = Assert.Throws<DomainException>(
			() => ticket.ChangeStatus(TicketStatus.Closed));

		Assert.Contains(
			"Invalid ticket status transition",
			exception.Message);
	}

	[Fact]
	public void ChangeStatus_ResolvedToInProgress_ShouldThrow()
	{
		var ticket = CreateTicket();

		ticket.ChangeStatus(TicketStatus.InProgress);
		ticket.ChangeStatus(TicketStatus.Resolved);

		var exception = Assert.Throws<DomainException>(
			() => ticket.ChangeStatus(TicketStatus.InProgress));

		Assert.Contains(
			"Invalid ticket status transition",
			exception.Message);
	}

	[Fact]
	public void ChangeStatus_ResolvedToOpen_ShouldThrow()
	{
		var ticket = CreateTicket();

		ticket.ChangeStatus(TicketStatus.InProgress);
		ticket.ChangeStatus(TicketStatus.Resolved);

		var exception = Assert.Throws<DomainException>(
			() => ticket.ChangeStatus(TicketStatus.Open));

		Assert.Contains(
			"Invalid ticket status transition",
			exception.Message);
	}

	[Fact]
	public void ChangeStatus_ClosedToOpen_ShouldThrow()
	{
		var ticket = CreateClosedTicket();

		var exception = Assert.Throws<DomainException>(
			() => ticket.ChangeStatus(TicketStatus.Open));

		Assert.Contains(
			"Invalid ticket status transition",
			exception.Message);
	}

	[Fact]
	public void ChangeStatus_ClosedToInProgress_ShouldThrow()
	{
		var ticket = CreateClosedTicket();

		var exception = Assert.Throws<DomainException>(
			() => ticket.ChangeStatus(TicketStatus.InProgress));

		Assert.Contains(
			"Invalid ticket status transition",
			exception.Message);
	}

	[Fact]
	public void ChangeStatus_ClosedToResolved_ShouldThrow()
	{
		var ticket = CreateClosedTicket();

		var exception = Assert.Throws<DomainException>(
			() => ticket.ChangeStatus(TicketStatus.Resolved));

		Assert.Contains(
			"Invalid ticket status transition",
			exception.Message);
	}

	[Fact]
	public void ChangeStatus_SameStatus_ShouldThrow()
	{
		var ticket = CreateTicket();

		var exception = Assert.Throws<DomainException>(
			() => ticket.ChangeStatus(TicketStatus.Open));

		Assert.Contains(
			"already in Open status",
			exception.Message);
	}

	[Fact]
	public void ChangeStatus_InProgressToSameStatus_ShouldThrow()
	{
		var ticket = CreateTicket();

		ticket.ChangeStatus(TicketStatus.InProgress);

		var exception = Assert.Throws<DomainException>(
			() => ticket.ChangeStatus(TicketStatus.InProgress));

		Assert.Contains(
			"already in InProgress status",
			exception.Message);
	}

	[Fact]
	public void ChangeStatus_ResolvedToSameStatus_ShouldThrow()
	{
		var ticket = CreateTicket();

		ticket.ChangeStatus(TicketStatus.InProgress);
		ticket.ChangeStatus(TicketStatus.Resolved);

		var exception = Assert.Throws<DomainException>(
			() => ticket.ChangeStatus(TicketStatus.Resolved));

		Assert.Contains(
			"already in Resolved status",
			exception.Message);
	}

	[Fact]
	public void ChangeStatus_ClosedToSameStatus_ShouldThrow()
	{
		var ticket = CreateClosedTicket();

		var exception = Assert.Throws<DomainException>(
			() => ticket.ChangeStatus(TicketStatus.Closed));

		Assert.Contains(
			"already in Closed status",
			exception.Message);
	}

	[Fact]
	public void AssignTo_ValidUser_ShouldAssignTicket()
	{
		var ticket = CreateTicket();
		var userId = Guid.NewGuid();

		ticket.AssignTo(userId);

		Assert.Equal(
			userId,
			ticket.AssignedToUserId);
	}

	[Fact]
	public void AssignTo_EmptyUserId_ShouldThrow()
	{
		var ticket = CreateTicket();

		var exception = Assert.Throws<DomainException>(
			() => ticket.AssignTo(Guid.Empty));

		Assert.Contains(
			"Assigned user is required",
			exception.Message);
	}

	[Fact]
	public void AssignTo_ClosedTicket_ShouldThrow()
	{
		var ticket = CreateClosedTicket();

		var exception = Assert.Throws<DomainException>(
			() => ticket.AssignTo(Guid.NewGuid()));

		Assert.Contains(
			"closed ticket cannot be assigned",
			exception.Message);
	}

	[Fact]
	public void Unassign_OpenTicket_ShouldRemoveAssignment()
	{
		var ticket = CreateTicket();

		ticket.AssignTo(Guid.NewGuid());
		ticket.Unassign();

		Assert.Null(ticket.AssignedToUserId);
	}

	[Fact]
	public void Unassign_ClosedTicket_ShouldThrow()
	{
		var ticket = CreateClosedTicket();

		var exception = Assert.Throws<DomainException>(
			() => ticket.Unassign());

		Assert.Contains(
			"closed ticket cannot be unassigned",
			exception.Message);
	}

	[Fact]
	public void ChangePriority_OpenTicket_ShouldSucceed()
	{
		var ticket = CreateTicket(
			TicketPriority.Low);

		ticket.ChangePriority(
			TicketPriority.Critical);

		Assert.Equal(
			TicketPriority.Critical,
			ticket.Priority);
	}

	[Fact]
	public void ChangePriority_ClosedTicket_ShouldThrow()
	{
		var ticket = CreateClosedTicket();

		var exception = Assert.Throws<DomainException>(
			() => ticket.ChangePriority(
				TicketPriority.High));

		Assert.Contains(
			"closed ticket cannot be changed",
			exception.Message);
	}
[Fact]
public void NewTicket_EmptyTitle_ShouldThrow()
{
    var exception = Assert.Throws<DomainException>(
        () => new Ticket(
            "",
            "Test ticket description",
            TicketPriority.Medium,
            Guid.NewGuid()));

    Assert.Equal(
        "Ticket title is required.",
        exception.Message);
}

[Fact]
public void NewTicket_WhitespaceTitle_ShouldThrow()
{
    var exception = Assert.Throws<DomainException>(
        () => new Ticket(
            "   ",
            "Test ticket description",
            TicketPriority.Medium,
            Guid.NewGuid()));

    Assert.Equal(
        "Ticket title is required.",
        exception.Message);
}

[Fact]
public void NewTicket_EmptyDescription_ShouldThrow()
{
    var exception = Assert.Throws<DomainException>(
        () => new Ticket(
            "Test ticket",
            "",
            TicketPriority.Medium,
            Guid.NewGuid()));

    Assert.Equal(
        "Ticket description is required.",
        exception.Message);
}

[Fact]
public void NewTicket_EmptyCreatedByUserId_ShouldThrow()
{
    var exception = Assert.Throws<DomainException>(
        () => new Ticket(
            "Test ticket",
            "Test ticket description",
            TicketPriority.Medium,
            Guid.Empty));

    Assert.Equal(
        "Created by user is required.",
        exception.Message);
}
[Fact]
public void AddComment_NullComment_ShouldThrow()
{
    var ticket = CreateTicket();

    Assert.Throws<ArgumentNullException>(
        () => ticket.AddComment(null!));
}

[Fact]
public void AddActivity_NullActivity_ShouldThrow()
{
    var ticket = CreateTicket();

    Assert.Throws<ArgumentNullException>(
        () => ticket.AddActivity(null!));
}

[Fact]
public void AddTimeEntry_NullTimeEntry_ShouldThrow()
{
    var ticket = CreateTicket();

    Assert.Throws<ArgumentNullException>(
        () => ticket.AddTimeEntry(null!));
}

	private static Ticket CreateTicket(
		TicketPriority priority = TicketPriority.Medium)
	{
		return new Ticket(
			"Test ticket",
			"Test ticket description",
			priority,
			Guid.NewGuid());
	}

	private static Ticket CreateClosedTicket()
	{
		var ticket = CreateTicket();

		ticket.ChangeStatus(
			TicketStatus.InProgress);

		ticket.ChangeStatus(
			TicketStatus.Resolved);

		ticket.ChangeStatus(
			TicketStatus.Closed);

		return ticket;
	}
}