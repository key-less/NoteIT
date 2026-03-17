using Microsoft.EntityFrameworkCore;
using NoteIT.Domain.Entities;
using NoteIT.Domain.Repositories;

namespace NoteIT.Infrastructure.Persistence;

public class NoteBlockRepository : INoteBlockRepository
{
    private readonly NoteITDbContext _db;

    public NoteBlockRepository(NoteITDbContext db) => _db = db;

    public async Task<NoteBlock?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.NoteBlocks.FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<NoteBlock>> GetAllAsync(CancellationToken ct = default) =>
        await _db.NoteBlocks.OrderByDescending(x => x.CreatedAt).ToListAsync(ct);

    public async Task<NoteBlock> AddAsync(NoteBlock entity, CancellationToken ct = default)
    {
        _db.NoteBlocks.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateAsync(NoteBlock entity, CancellationToken ct = default)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _db.NoteBlocks.Update(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(NoteBlock entity, CancellationToken ct = default)
    {
        _db.NoteBlocks.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }
}
