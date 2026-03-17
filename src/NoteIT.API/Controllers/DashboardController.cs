using MediatR;
using Microsoft.AspNetCore.Mvc;
using NoteIT.Application.Dashboard.Queries;

namespace NoteIT.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly IMediator _mediator;

    public DashboardController(IMediator mediator) => _mediator = mediator;

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary([FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct = default) =>
        Ok(await _mediator.Send(new GetDashboardSummaryQuery(from, to), ct));
}
