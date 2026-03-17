using Microsoft.EntityFrameworkCore;
using NoteIT.Domain.Enums;
using NoteIT.Domain.Repositories;

namespace NoteIT.Infrastructure.Persistence;

public class DashboardStatsRepository : IDashboardStatsRepository
{
    private readonly NoteITDbContext _db;

    public DashboardStatsRepository(NoteITDbContext db) => _db = db;

    public async Task<DashboardStats> GetStatsAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        var ticketsCreated = await _db.Tickets.CountAsync(t => t.CreatedAt >= from && t.CreatedAt < to, ct);
        var ticketsClosed = await _db.Tickets.CountAsync(t =>
            t.UpdatedAt >= from && t.UpdatedAt < to && t.Status == AutotaskTicketStatus.Complete, ct);
        var inProgress = await _db.Tickets.CountAsync(t => t.Status == AutotaskTicketStatus.InProgress, ct);
        var waitingCustomer = await _db.Tickets.CountAsync(t => t.Status == AutotaskTicketStatus.WaitingCustomer, ct);
        var waitingVendor = await _db.Tickets.CountAsync(t => t.Status == AutotaskTicketStatus.WaitingVendor, ct);
        var onHold = await _db.Tickets.CountAsync(t => t.Status == AutotaskTicketStatus.OnHold, ct);
        var notesCreated = await _db.Notes.CountAsync(n => n.CreatedAt >= from && n.CreatedAt < to, ct);

        return new DashboardStats(
            ticketsCreated, ticketsClosed, inProgress, waitingCustomer, waitingVendor, onHold, notesCreated
        );
    }
}
