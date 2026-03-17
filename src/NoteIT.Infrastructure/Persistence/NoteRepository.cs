using Microsoft.EntityFrameworkCore;
using NoteIT.Domain.Entities;
using NoteIT.Domain.Repositories;

namespace NoteIT.Infrastructure.Persistence;

public class NoteRepository : INoteRepository
{
    private readonly NoteITDbContext _db;

    public NoteRepository(NoteITDbContext db) => _db = db;

    public async Task<Note?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Notes.FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Note>> GetByBlockIdAsync(Guid blockId, CancellationToken ct = default) =>
        await _db.Notes.Where(x => x.NoteBlockId == blockId).OrderByDescending(x => x.CreatedAt).ToListAsync(ct);

    public async Task<IReadOnlyList<Note>> SearchAsync(string searchTerm, Guid? blockId, string? tag, int limit, CancellationToken ct = default)
    {
        var term = searchTerm.Trim().ToLower();
        var query = _db.Notes.Include(x => x.NoteBlock).Where(x => x.Content.ToLower().Contains(term));
        if (blockId.HasValue)
            query = query.Where(x => x.NoteBlockId == blockId.Value);
        if (!string.IsNullOrWhiteSpace(tag))
        {
            var t = tag.Trim().ToLower();
            query = query.Where(x => x.Tags != null && x.Tags.ToLower().Contains(t));
        }
        return await query.OrderByDescending(x => x.CreatedAt).Take(limit).ToListAsync(ct);
    }

    public async Task<Note> AddAsync(Note entity, CancellationToken ct = default)
    {
        _db.Notes.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateAsync(Note entity, CancellationToken ct = default)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _db.Notes.Update(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Note entity, CancellationToken ct = default)
    {
        _db.Notes.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }
}
