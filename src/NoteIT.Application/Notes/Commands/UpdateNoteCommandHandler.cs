using MediatR;
using NoteIT.Domain.Repositories;

namespace NoteIT.Application.Notes.Commands;

public class UpdateNoteCommandHandler : IRequestHandler<UpdateNoteCommand, bool>
{
    private readonly INoteRepository _repo;

    public UpdateNoteCommandHandler(INoteRepository repo) => _repo = repo;

    public async Task<bool> Handle(UpdateNoteCommand request, CancellationToken ct)
    {
        var note = await _repo.GetByIdAsync(request.NoteId, ct);
        if (note == null) return false;
        if (request.Content != null) note.Content = request.Content;
        if (request.Tags != null) note.Tags = request.Tags;
        if (request.AttachmentUrl != null) note.AttachmentUrl = request.AttachmentUrl;
        await _repo.UpdateAsync(note, ct);
        return true;
    }
}
