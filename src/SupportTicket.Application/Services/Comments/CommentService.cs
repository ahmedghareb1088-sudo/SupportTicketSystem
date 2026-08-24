using SupportTicket.Application.Abstractions.Comments;
using SupportTicket.Application.Abstractions.CurrentUser;
using SupportTicket.Application.Abstractions.Notifications;
using SupportTicket.Application.Abstractions.Notifications.Contracts;
using SupportTicket.Application.Abstractions.Persistence.Repositories;
using SupportTicket.Application.DTOs.Comments;
using SupportTicket.Application.Exceptions;
using SupportTicket.Domain.Entities;
using SupportTicket.Domain.Enums;

namespace SupportTicket.Application.Services.Comments;

public sealed class CommentService(
    ICommentRepository commentRepository,
    ITicketRepository ticketRepository,
    ITicketActivityRepository activityRepository,
    ICurrentUserService currentUserService,
    ITicketNotificationService ticketNotificationService)
    : ICommentService
{
    public async Task<CommentDto> AddAsync(
        Guid ticketId,
        string content,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        var ticket = await GetTicketAsync(
            ticketId,
            cancellationToken);

        EnsureCanAccessTicket(ticket);

        var comment = new Comment(
            ticketId,
            userId,
            content);

        await commentRepository.AddAsync(
            comment,
            cancellationToken);

        var activity = new TicketActivity(
            ticketId,
            userId,
            TicketActivityType.CommentAdded,
            "Comment added.");

        await activityRepository.AddAsync(
            activity,
            cancellationToken);

       await commentRepository.SaveChangesAsync(
    cancellationToken);

var notification = new TicketCommentNotification(
    comment.Id,
    comment.TicketId,
    comment.AuthorId,
    comment.Content,
    comment.CreatedAtUtc);

await ticketNotificationService.NotifyCommentAddedAsync(
    notification,
    cancellationToken);

return MapToDto(comment);
    }

    public async Task<CommentDto> GetByIdAsync(
        Guid commentId,
        CancellationToken cancellationToken = default)
    {
        var comment = await commentRepository.GetByIdAsync(
            commentId,
            cancellationToken);

      if (comment is null)
{
    throw new NotFoundException(
        "Comment was not found.");
}

        var ticket = await GetTicketAsync(
            comment.TicketId,
            cancellationToken);

        EnsureCanAccessTicket(ticket);

        return MapToDto(comment);
    }

    public async Task<IReadOnlyList<CommentDto>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        var ticket = await GetTicketAsync(
            ticketId,
            cancellationToken);

        EnsureCanAccessTicket(ticket);

        var comments = await commentRepository.GetByTicketIdAsync(
            ticketId,
            cancellationToken);

        return comments
            .Select(MapToDto)
            .ToList();
    }

    public async Task<CommentDto> EditAsync(
        Guid commentId,
        string content,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        var comment = await commentRepository.GetByIdAsync(
            commentId,
            cancellationToken);

      if (comment is null)
{
    throw new NotFoundException(
        "Comment was not found.");
}

        var ticket = await GetTicketAsync(
            comment.TicketId,
            cancellationToken);

        EnsureCanAccessTicket(ticket);

        if (comment.AuthorId != userId &&
            !currentUserService.IsInRole(
                UserRole.Administrator.ToString()))
        {
            throw new ForbiddenException(
                "You can only edit your own comments.");
        }

        comment.Edit(content);

        await commentRepository.SaveChangesAsync(
            cancellationToken);

        return MapToDto(comment);
    }

    private Guid GetCurrentUserId()
    {
        if (!currentUserService.IsAuthenticated ||
            currentUserService.UserId is null)
        {
            throw new UnauthorizedAccessException(
                "Authentication is required.");
        }

        return currentUserService.UserId.Value;
    }

    private async Task<Ticket> GetTicketAsync(
        Guid ticketId,
        CancellationToken cancellationToken)
    {
        var ticket = await ticketRepository.GetByIdAsync(
            ticketId,
            cancellationToken);

      if (ticket is null)
{
    throw new NotFoundException(
        "Ticket was not found.");
}

        return ticket;
    }

    private void EnsureCanAccessTicket(Ticket ticket)
    {
        if (currentUserService.IsInRole(
                UserRole.Administrator.ToString()) ||
            currentUserService.IsInRole(
                UserRole.SupportAgent.ToString()))
        {
            return;
        }

        if (currentUserService.IsInRole(
                UserRole.Customer.ToString()))
        {
            if (currentUserService.UserId is null)
            {
                throw new UnauthorizedAccessException(
                    "Authentication is required.");
            }

            if (ticket.CreatedByUserId !=
                currentUserService.UserId.Value)
            {
                throw new ForbiddenException(
                    "You do not have access to this ticket.");
            }

            return;
        }

        throw new ForbiddenException(
            "You do not have permission to access this ticket.");
    }

    private static CommentDto MapToDto(
        Comment comment)
    {
        return new CommentDto(
            comment.Id,
            comment.TicketId,
            comment.AuthorId,
            comment.Content,
            comment.CreatedAtUtc,
            comment.UpdatedAtUtc);
    }
}