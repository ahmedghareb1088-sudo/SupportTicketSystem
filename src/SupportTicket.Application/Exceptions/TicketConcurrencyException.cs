namespace SupportTicket.Application.Exceptions;

public sealed class TicketConcurrencyException : Exception
{
    public TicketConcurrencyException()
        : base("The ticket was modified by another user. Please refresh the ticket and try again.")
    {
    }

    public TicketConcurrencyException(string message)
        : base(message)
    {
    }
}