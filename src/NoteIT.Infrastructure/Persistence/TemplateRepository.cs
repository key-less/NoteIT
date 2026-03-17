using Microsoft.EntityFrameworkCore;
using NoteIT.Domain.Entities;
using NoteIT.Domain.Repositories;

namespace NoteIT.Infrastructure.Persistence;

public class TemplateRepository : ITemplateRepository
{
    private readonly NoteITDbContext _db;

    public TemplateRepository(NoteITDbContext db) => _db = db;

    public async Task<Template?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Templates.FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Template>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Templates.OrderBy(x => x.Title).ToListAsync(ct);

    public async Task<Template> AddAsync(Template entity, CancellationToken ct = default)
    {
        _db.Templates.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateAsync(Template entity, CancellationToken ct = default)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _db.Templates.Update(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Template entity, CancellationToken ct = default)
    {
        _db.Templates.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }
}
