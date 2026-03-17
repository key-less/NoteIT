using NoteIT.Domain.Entities;

namespace NoteIT.Domain.Repositories;

public interface INoteRepository
{
    Task<Note?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Note>> GetByBlockIdAsync(Guid blockId, CancellationToken ct = default);
    Task<IReadOnlyList<Note>> SearchAsync(string searchTerm, Guid? blockId, string? tag = null, int limit = 50, CancellationToken ct = default);
    Task<Note> AddAsync(Note entity, CancellationToken ct = default);
    Task UpdateAsync(Note entity, CancellationToken ct = default);
    Task DeleteAsync(Note entity, CancellationToken ct = default);
}
