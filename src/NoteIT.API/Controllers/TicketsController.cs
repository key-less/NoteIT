using MediatR;
using Microsoft.AspNetCore.Mvc;
using NoteIT.Application.Tickets.Commands;
using NoteIT.Application.Tickets.Queries;
using NoteIT.Domain.Enums;

namespace NoteIT.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TicketsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? status, CancellationToken ct) =>
        Ok(await _mediator.Send(new GetTicketsQuery(status), ct));

    [HttpPost("convert")]
    public async Task<IActionResult> ConvertFromNote([FromBody] ConvertNoteToTicketRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.CompanyName) || string.IsNullOrWhiteSpace(request.Contact))
            return BadRequest(new { error = "Company y Contact son obligatorios." });
        var ticket = await _mediator.Send(new ConvertNoteToTicketCommand(
            request.NoteId,
            request.CompanyName,
            request.CompanyId,
            request.Resource,
            request.ResourceId,
            request.Contact,
            request.ContactId,
            request.Status ?? "In Progress",
            request.Priority,
            request.UseAiToEnrich,
            request.DueDate,
            request.QueueId
        ), ct);
        return ticket != null ? Ok(ticket) : NotFound();
    }

    [HttpPost("sync")]
    public async Task<IActionResult> SyncFromAutotask(CancellationToken ct)
    {
        var updated = await _mediator.Send(new SyncTicketsFromAutotaskCommand(), ct);
        return Ok(new { updated });
    }

    [HttpPost("{id:guid}/retry-autotask")]
    public async Task<IActionResult> RetryAutotaskCreate(Guid id, CancellationToken ct)
    {
        var ticket = await _mediator.Send(new RetryAutotaskCreateCommand(id), ct);
        return ticket != null ? Ok(ticket) : NotFound();
    }
}

public record ConvertNoteToTicketRequest(
    Guid NoteId,
    string CompanyName,
    long? CompanyId,
    string Resource,
    long? ResourceId,
    string Contact,
    long? ContactId,
    string? Status,
    TicketPriority Priority,
    bool UseAiToEnrich,
    DateTime? DueDate,
    long? QueueId = null
);
