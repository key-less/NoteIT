using MediatR;
using NoteIT.Domain.Services;

namespace NoteIT.Application.Ai.Commands;

public class EnrichNoteCommandHandler : IRequestHandler<EnrichNoteCommand, EnrichedTicketDto>
{
    private readonly IAiAgentService _ai;

    public EnrichNoteCommandHandler(IAiAgentService ai) => _ai = ai;

    public async Task<EnrichedTicketDto> Handle(EnrichNoteCommand request, CancellationToken ct) =>
        await _ai.EnrichNoteToTicketAsync(request.NoteContent, ct);
}
