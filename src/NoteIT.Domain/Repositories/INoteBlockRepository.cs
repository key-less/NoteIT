using NoteIT.Domain.Entities;

namespace NoteIT.Domain.Repositories;

public interface INoteBlockRepository
{
    Task<NoteBlock?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<NoteBlock>> GetAllAsync(CancellationToken ct = default);
    Task<NoteBlock> AddAsync(NoteBlock entity, CancellationToken ct = default);
    Task UpdateAsync(NoteBlock entity, CancellationToken ct = default);
    Task DeleteAsync(NoteBlock entity, CancellationToken ct = default);
}
