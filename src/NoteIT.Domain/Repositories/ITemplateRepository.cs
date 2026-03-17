using NoteIT.Domain.Entities;

namespace NoteIT.Domain.Repositories;

public interface ITemplateRepository
{
    Task<Template?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Template>> GetAllAsync(CancellationToken ct = default);
    Task<Template> AddAsync(Template entity, CancellationToken ct = default);
    Task UpdateAsync(Template entity, CancellationToken ct = default);
    Task DeleteAsync(Template entity, CancellationToken ct = default);
}
