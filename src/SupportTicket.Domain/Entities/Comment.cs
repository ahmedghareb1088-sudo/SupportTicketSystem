using SupportTicket.Domain.Common;

namespace SupportTicket.Domain.Entities;

public sealed class Comment : BaseEntity
{
    private Comment()
    {
    }

    public Comment(
        Guid ticketId,
        Guid authorId,
        string content)
    {
        if (ticketId == Guid.Empty)
        {
            throw new DomainException("Ticket is required.");
        }

        if (authorId == Guid.Empty)
        {
            throw new DomainException("Comment author is required.");
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new DomainException("Comment content is required.");
        }

        TicketId = ticketId;
        AuthorId = authorId;
        Content = content.Trim();
    }

    public Guid TicketId { get; private set; }

    public Guid AuthorId { get; private set; }

    public string Content { get; private set; } = null!;

    public void Edit(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new DomainException("Comment content is required.");
        }

        Content = content.Trim();
        MarkAsUpdated();
    }
}