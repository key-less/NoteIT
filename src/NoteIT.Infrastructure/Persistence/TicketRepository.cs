using Microsoft.EntityFrameworkCore;
using NoteIT.Domain.Entities;
using NoteIT.Domain.Repositories;

namespace NoteIT.Infrastructure.Persistence;

public class TicketRepository : ITicketRepository
{
    private readonly NoteITDbContext _db;

    public TicketRepository(NoteITDbContext db) => _db = db;

    public async Task<Ticket?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Tickets.FindAsync(new object[] { id }, ct);

    public async Task<Ticket?> GetByAutotaskIdAsync(long autotaskTicketId, CancellationToken ct = default) =>
        await _db.Tickets.FirstOrDefaultAsync(x => x.AutotaskTicketId == autotaskTicketId, ct);

    public async Task<Ticket?> GetByNoteIdAsync(Guid noteId, CancellationToken ct = default) =>
        await _db.Tickets.FirstOrDefaultAsync(x => x.NoteId == noteId, ct);

    public async Task<IReadOnlyList<Ticket>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Tickets.OrderByDescending(x => x.CreatedAt).ToListAsync(ct);

    public async Task<IReadOnlyList<Ticket>> GetByStatusAsync(string? status, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(status))
            return await GetAllAsync(ct);
        return await _db.Tickets.Where(x => x.Status == status).OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
    }

    public async Task<Ticket> AddAsync(Ticket entity, CancellationToken ct = default)
    {
        _db.Tickets.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateAsync(Ticket entity, CancellationToken ct = default)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _db.Tickets.Update(entity);
        await _db.SaveChangesAsync(ct);
    }
}
