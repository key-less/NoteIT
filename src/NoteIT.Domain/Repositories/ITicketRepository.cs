using NoteIT.Domain.Entities;

namespace NoteIT.Domain.Repositories;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Ticket?> GetByAutotaskIdAsync(long autotaskTicketId, CancellationToken ct = default);
    Task<Ticket?> GetByNoteIdAsync(Guid noteId, CancellationToken ct = default);
    Task<IReadOnlyList<Ticket>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Ticket>> GetByStatusAsync(string? status, CancellationToken ct = default);
    Task<Ticket> AddAsync(Ticket entity, CancellationToken ct = default);
    Task UpdateAsync(Ticket entity, CancellationToken ct = default);
}
