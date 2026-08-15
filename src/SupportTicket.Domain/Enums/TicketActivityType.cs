namespace SupportTicket.Domain.Enums;

public enum TicketActivityType
{
    Created = 1,
    StatusChanged = 2,
    PriorityChanged = 3,
    Assigned = 4,
    CommentAdded = 5,
    TimeLogged = 6,
    Closed = 7
}