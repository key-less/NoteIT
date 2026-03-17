using MediatR;
using NoteIT.Domain.Repositories;
using NoteIT.Domain.Services;

namespace NoteIT.Application.Notes.Commands;

public class AttachNoteToAutotaskTicketCommandHandler : IRequestHandler<AttachNoteToAutotaskTicketCommand, bool>
{
    private readonly INoteRepository _noteRepo;
    private readonly IAutotaskService _autotask;

    public AttachNoteToAutotaskTicketCommandHandler(INoteRepository noteRepo, IAutotaskService autotask)
    {
        _noteRepo = noteRepo;
        _autotask = autotask;
    }

    public async Task<bool> Handle(AttachNoteToAutotaskTicketCommand request, CancellationToken ct)
    {
        var note = await _noteRepo.GetByIdAsync(request.NoteId, ct);
        if (note == null) return false;

        await _autotask.AddNoteToTicketAsync(request.AutotaskTicketId, note.Content, "NoteIT", ct);

        note.LinkedAutotaskTicketId = request.AutotaskTicketId;
        note.LinkedAt = DateTime.UtcNow;
        note.UpdatedAt = DateTime.UtcNow;
        await _noteRepo.UpdateAsync(note, ct);
        return true;
    }
}
