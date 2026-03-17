using MediatR;
using Microsoft.AspNetCore.Mvc;
using NoteIT.Application.Notes.Commands;
using NoteIT.Application.Notes.Queries;

namespace NoteIT.API.Controllers;

[ApiController]
[Route("api/blocks/{blockId:guid}/notes")]
public class NotesController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetByBlock(Guid blockId, CancellationToken ct) =>
        Ok(await _mediator.Send(new GetNotesByBlockQuery(blockId), ct));

    [HttpPost]
    public async Task<IActionResult> Create(Guid blockId, [FromBody] CreateNoteRequest request, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateNoteCommand(blockId, request.Content, request.Tags, request.AttachmentUrl), ct);
        return Created(string.Empty, new { id });
    }

    [HttpPut("{noteId:guid}")]
    public async Task<IActionResult> Update(Guid blockId, Guid noteId, [FromBody] UpdateNoteRequest request, CancellationToken ct)
    {
        var ok = await _mediator.Send(new UpdateNoteCommand(noteId, request.Content, request.Tags, request.AttachmentUrl), ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpPost("{noteId:guid}/attach-to-ticket")]
    public async Task<IActionResult> AttachToTicket(Guid blockId, Guid noteId, [FromBody] AttachNoteToTicketRequest request, CancellationToken ct)
    {
        try
        {
            var ok = await _mediator.Send(new AttachNoteToAutotaskTicketCommand(noteId, request.AutotaskTicketId), ct);
            return ok ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(502, new { error = ex.Message });
        }
    }
}

public record CreateNoteRequest(string Content, string? Tags, string? AttachmentUrl);
public record UpdateNoteRequest(string? Content, string? Tags, string? AttachmentUrl);
public record AttachNoteToTicketRequest(long AutotaskTicketId);
