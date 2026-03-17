using Microsoft.EntityFrameworkCore;
using NoteIT.Domain.Entities;
using NoteIT.Domain.Repositories;

namespace NoteIT.Infrastructure.Persistence;

public class AiConversationContextRepository : IAiConversationContextRepository
{
    private readonly NoteITDbContext _db;

    public AiConversationContextRepository(NoteITDbContext db) => _db = db;

    public async Task<IReadOnlyList<AiConversationContext>> GetByNoteBlockIdAsync(Guid? noteBlockId, int limit = 50, CancellationToken ct = default)
    {
        var query = _db.AiConversationContexts.AsQueryable();
        if (noteBlockId.HasValue)
            query = query.Where(x => x.NoteBlockId == noteBlockId.Value);
        return await query.OrderByDescending(x => x.CreatedAt).Take(limit).OrderBy(x => x.CreatedAt).ToListAsync(ct);
    }

    public async Task<AiConversationContext> AddAsync(AiConversationContext entity, CancellationToken ct = default)
    {
        _db.AiConversationContexts.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task ClearForBlockAsync(Guid noteBlockId, CancellationToken ct = default)
    {
        await _db.AiConversationContexts.Where(x => x.NoteBlockId == noteBlockId).ExecuteDeleteAsync(ct);
    }
}
