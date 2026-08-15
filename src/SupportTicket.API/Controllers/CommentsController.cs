using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportTicket.Application.Abstractions.Comments;
using SupportTicket.Application.DTOs.Comments;

namespace SupportTicket.API.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public sealed class CommentsController(
    ICommentService commentService)
    : ControllerBase
{
	[HttpPost("tickets/{ticketId:guid}/comments")]
	[Authorize(Roles = "Customer,SupportAgent,Administrator")]
	public async Task<ActionResult<CommentDto>> Add(
		Guid ticketId,
		[FromBody] AddCommentRequest request,
		CancellationToken cancellationToken)
	{
		var comment = await commentService.AddAsync(
			ticketId,
			request.Content,
			cancellationToken);

		return CreatedAtAction(
			nameof(GetById),
			new { commentId = comment.Id },
			comment);
	}

	[HttpGet("tickets/{ticketId:guid}/comments")]
    [Authorize(Roles = "Customer,SupportAgent,Administrator")]
    public async Task<ActionResult<IReadOnlyList<CommentDto>>> GetByTicket(
        Guid ticketId,
        CancellationToken cancellationToken)
    {
        var comments = await commentService.GetByTicketIdAsync(
            ticketId,
            cancellationToken);

        return Ok(comments);
    }

    [HttpGet("comments/{commentId:guid}")]
    [Authorize(Roles = "Customer,SupportAgent,Administrator")]
    public async Task<ActionResult<CommentDto>> GetById(
        Guid commentId,
        CancellationToken cancellationToken)
    {
        var comment = await commentService.GetByIdAsync(
            commentId,
            cancellationToken);

        return Ok(comment);
    }

    [HttpPut("comments/{commentId:guid}")]
    [Authorize(Roles = "Customer,SupportAgent,Administrator")]
    public async Task<ActionResult<CommentDto>> Edit(
        Guid commentId,
        [FromBody] EditCommentRequest request,
        CancellationToken cancellationToken)
    {
        var comment = await commentService.EditAsync(
            commentId,
            request.Content,
            cancellationToken);

        return Ok(comment);
    }
}

public sealed record AddCommentRequest(
    string Content);

public sealed record EditCommentRequest(
    string Content);