using NoteIT.Domain.Entities;

namespace NoteIT.Domain.Repositories;

public interface IAiConversationContextRepository
{
    Task<IReadOnlyList<AiConversationContext>> GetByNoteBlockIdAsync(Guid? noteBlockId, int limit = 50, CancellationToken ct = default);
    Task<AiConversationContext> AddAsync(AiConversationContext entity, CancellationToken ct = default);
    Task ClearForBlockAsync(Guid noteBlockId, CancellationToken ct = default);
}
