using MediatR;
using Microsoft.AspNetCore.Mvc;
using NoteIT.Application.Notes.Commands;
using NoteIT.Application.Notes.Queries;

namespace NoteIT.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NoteBlocksController : ControllerBase
{
    private readonly IMediator _mediator;

    public NoteBlocksController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) =>
        Ok(await _mediator.Send(new GetNoteBlocksQuery(), ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateNoteBlockRequest request, CancellationToken ct)
    {
        var id = await _mediator.Send(new CreateNoteBlockCommand(request.Title), ct);
        return CreatedAtAction(nameof(GetAll), new { id }, new { id });
    }
}

public record CreateNoteBlockRequest(string Title);
