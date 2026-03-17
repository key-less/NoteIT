using MediatR;
using Microsoft.AspNetCore.Mvc;
using NoteIT.Application.Common.Models;
using NoteIT.Application.Notes.Commands;
using NoteIT.Application.Templates.Commands;
using NoteIT.Application.Templates.Queries;

namespace NoteIT.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TemplatesController : ControllerBase
{
    private readonly IMediator _mediator;

    public TemplatesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(await _mediator.Send(new GetTemplatesQuery(), ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var list = await _mediator.Send(new GetTemplatesQuery(), ct);
        var t = list.FirstOrDefault(x => x.Id == id);
        return t != null ? Ok(t) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTemplateRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateTemplateCommand(
            request.Title, request.Body, request.Steps, request.Category), ct);
        return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTemplateRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new UpdateTemplateCommand(
            id, request.Title, request.Body, request.Steps, request.Category), ct);
        return result != null ? Ok(result) : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var ok = await _mediator.Send(new DeleteTemplateCommand(id), ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpPost("create-note")]
    public async Task<IActionResult> CreateNoteFromTemplate([FromBody] CreateNoteFromTemplateRequest request, CancellationToken ct)
    {
        var noteId = await _mediator.Send(new CreateNoteFromTemplateCommand(request.NoteBlockId, request.TemplateId), ct);
        return noteId.HasValue ? Ok(new { noteId = noteId.Value }) : NotFound();
    }
}

public record CreateTemplateRequest(string Title, string Body, string? Steps, string? Category);
public record UpdateTemplateRequest(string Title, string Body, string? Steps, string? Category);
public record CreateNoteFromTemplateRequest(Guid NoteBlockId, Guid TemplateId);
