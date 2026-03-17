using MediatR;
using NoteIT.Domain.Enums;
using NoteIT.Domain.Repositories;
using NoteIT.Domain.Services;

namespace NoteIT.Application.Tickets.Commands;

public class SyncTicketsFromAutotaskCommandHandler : IRequestHandler<SyncTicketsFromAutotaskCommand, int>
{
    private readonly ITicketRepository _repo;
    private readonly IAutotaskService _autotask;

    public SyncTicketsFromAutotaskCommandHandler(ITicketRepository repo, IAutotaskService autotask)
    {
        _repo = repo;
        _autotask = autotask;
    }

    public async Task<int> Handle(SyncTicketsFromAutotaskCommand request, CancellationToken ct)
    {
        var fromAutotask = await _autotask.QueryTicketsByStatusAsync(AutotaskTicketStatus.All, ct);
        var updated = 0;
        foreach (var at in fromAutotask)
        {
            if (at.AutotaskTicketId == null) continue;
            var local = await _repo.GetByAutotaskIdAsync(at.AutotaskTicketId.Value, ct);
            if (local == null) continue;
            if (local.Status == at.Status) continue;
            local.Status = at.Status;
            local.UpdatedAt = DateTime.UtcNow;
            local.LastSyncedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(local, ct);
            updated++;
        }
        return updated;
    }
}
