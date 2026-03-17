using MediatR;
using NoteIT.Application.Common.Models;
using NoteIT.Domain.Repositories;

namespace NoteIT.Application.Notes.Queries;

public class GetNotesByBlockQueryHandler : IRequestHandler<GetNotesByBlockQuery, IReadOnlyList<NoteDto>>
{
    private readonly INoteRepository _repo;

    public GetNotesByBlockQueryHandler(INoteRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<NoteDto>> Handle(GetNotesByBlockQuery request, CancellationToken ct)
    {
        var notes = await _repo.GetByBlockIdAsync(request.NoteBlockId, ct);
        return notes
            .Select(n => new NoteDto(n.Id, n.NoteBlockId, n.Content, n.Tags, n.AttachmentUrl, n.CreatedAt, n.UpdatedAt, n.ConvertedToTicket, n.LinkedAutotaskTicketId, n.LinkedAt))
            .OrderByDescending(n => n.CreatedAt)
            .ToList();
    }
}
