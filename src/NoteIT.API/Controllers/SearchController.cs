using MediatR;
using Microsoft.AspNetCore.Mvc;
using NoteIT.Application.Notes.Queries;

namespace NoteIT.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly IMediator _mediator;

    public SearchController(IMediator mediator) => _mediator = mediator;

    [HttpGet("notes")]
    public async Task<IActionResult> SearchNotes([FromQuery] string? q, [FromQuery] Guid? blockId, [FromQuery] string? tag, [FromQuery] int limit = 50, CancellationToken ct = default) =>
        Ok(await _mediator.Send(new SearchNotesQuery(q, blockId, tag, limit), ct));
}
