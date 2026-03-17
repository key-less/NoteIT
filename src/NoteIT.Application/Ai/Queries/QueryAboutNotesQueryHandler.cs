using MediatR;
using NoteIT.Domain.Entities;
using NoteIT.Domain.Repositories;
using NoteIT.Domain.Services;

namespace NoteIT.Application.Ai.Queries;

public class QueryAboutNotesQueryHandler : IRequestHandler<QueryAboutNotesQuery, string>
{
    private readonly INoteRepository _noteRepo;
    private readonly IAiConversationContextRepository _contextRepo;
    private readonly IAiAgentService _ai;

    public QueryAboutNotesQueryHandler(
        INoteRepository noteRepo,
        IAiConversationContextRepository contextRepo,
        IAiAgentService ai)
    {
        _noteRepo = noteRepo;
        _contextRepo = contextRepo;
        _ai = ai;
    }

    public async Task<string> Handle(QueryAboutNotesQuery request, CancellationToken ct)
    {
        var recentNotes = new List<string>();
        if (request.NoteBlockId.HasValue)
            recentNotes = (await _noteRepo.GetByBlockIdAsync(request.NoteBlockId.Value, ct))
                .OrderByDescending(n => n.CreatedAt)
                .Take(20)
                .Select(n => n.Content)
                .ToList();

        var conversationHistory = (await _contextRepo.GetByNoteBlockIdAsync(request.NoteBlockId, 30, ct))
            .Select(c => $"{c.Role}: {c.Content}")
            .ToList();

        var answer = await _ai.QueryAboutNotesAsync(request.UserQuery, recentNotes, conversationHistory, ct);

        // Guardar en memoria (estilo Copilot) para que las próximas consultas sean más certeras
        await _contextRepo.AddAsync(new AiConversationContext
        {
            Id = Guid.NewGuid(),
            NoteBlockId = request.NoteBlockId,
            Role = "User",
            Content = request.UserQuery,
            CreatedAt = DateTime.UtcNow
        }, ct);
        await _contextRepo.AddAsync(new AiConversationContext
        {
            Id = Guid.NewGuid(),
            NoteBlockId = request.NoteBlockId,
            Role = "Assistant",
            Content = answer,
            CreatedAt = DateTime.UtcNow
        }, ct);

        return answer;
    }
}
