using MediatR;
using NoteIT.Application.Common.Models;
using NoteIT.Domain.Enums;
using NoteIT.Domain.Repositories;

namespace NoteIT.Application.Tickets.Queries;

public class GetTicketsQueryHandler : IRequestHandler<GetTicketsQuery, IReadOnlyList<TicketDto>>
{
    private readonly ITicketRepository _repo;

    public GetTicketsQueryHandler(ITicketRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<TicketDto>> Handle(GetTicketsQuery request, CancellationToken ct)
    {
        IReadOnlyList<Domain.Entities.Ticket> list = request.Status != null
            ? await _repo.GetByStatusAsync(request.Status, ct)
            : await _repo.GetAllAsync(ct);

        return list.Select(MapToDto).ToList();
    }

    private static TicketDto MapToDto(Domain.Entities.Ticket t) => new(
        t.Id,
        t.NoteId,
        t.CompanyName,
        t.Resource,
        t.Contact,
        t.Status,
        t.Priority.ToString(),
        t.DueDate,
        t.Description,
        t.StepsToReproduce,
        t.AutotaskTicketId,
        t.CreatedAt,
        t.LastSyncedAt,
        AutotaskTicketStatus.IsClosed(t.Status)
    );
}
