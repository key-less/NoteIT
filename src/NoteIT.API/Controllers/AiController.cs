using MediatR;
using Microsoft.AspNetCore.Mvc;
using NoteIT.Application.Ai.Commands;
using NoteIT.Application.Ai.Queries;

namespace NoteIT.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly IMediator _mediator;

    public AiController(IMediator mediator) => _mediator = mediator;

    [HttpPost("enrich")]
    public async Task<IActionResult> EnrichNote([FromBody] EnrichRequest request, CancellationToken ct) =>
        Ok(await _mediator.Send(new EnrichNoteCommand(request.NoteContent), ct));

    [HttpPost("query")]
    public async Task<IActionResult> QueryAboutNotes([FromBody] QueryRequest request, CancellationToken ct) =>
        Ok(new { answer = await _mediator.Send(new QueryAboutNotesQuery(request.NoteBlockId, request.UserQuery), ct) });
}

public record EnrichRequest(string NoteContent);
public record QueryRequest(Guid? NoteBlockId, string UserQuery);
