using MediatR;
using NoteIT.Application.Common.Models;
using NoteIT.Domain.Enums;
using NoteIT.Domain.Repositories;
using NoteIT.Domain.Services;

namespace NoteIT.Application.Tickets.Commands;

public class RetryAutotaskCreateCommandHandler : IRequestHandler<RetryAutotaskCreateCommand, TicketDto?>
{
    private readonly ITicketRepository _repo;
    private readonly IAutotaskService _autotask;

    public RetryAutotaskCreateCommandHandler(ITicketRepository repo, IAutotaskService autotask)
    {
        _repo = repo;
        _autotask = autotask;
    }

    public async Task<TicketDto?> Handle(RetryAutotaskCreateCommand request, CancellationToken ct)
    {
        var ticket = await _repo.GetByIdAsync(request.TicketId, ct);
        if (ticket == null || ticket.AutotaskTicketId.HasValue) return null;

        var autotaskId = await _autotask.CreateTicketAsync(ticket, null, ct);
        ticket.AutotaskTicketId = autotaskId;
        ticket.LastSyncedAt = DateTime.UtcNow;
        ticket.UpdatedAt = DateTime.UtcNow;
        await _repo.UpdateAsync(ticket, ct);

        return new TicketDto(
            ticket.Id,
            ticket.NoteId,
            ticket.CompanyName,
            ticket.Resource,
            ticket.Contact,
            ticket.Status,
            ticket.Priority.ToString(),
            ticket.DueDate,
            ticket.Description,
            ticket.StepsToReproduce,
            ticket.AutotaskTicketId,
            ticket.CreatedAt,
            ticket.LastSyncedAt,
            AutotaskTicketStatus.IsClosed(ticket.Status)
        );
    }
}
