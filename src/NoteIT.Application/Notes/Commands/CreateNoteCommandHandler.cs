using MediatR;
using NoteIT.Domain.Entities;
using NoteIT.Domain.Repositories;

namespace NoteIT.Application.Notes.Commands;

public class CreateNoteCommandHandler : IRequestHandler<CreateNoteCommand, Guid>
{
    private readonly INoteRepository _repo;

    public CreateNoteCommandHandler(INoteRepository repo) => _repo = repo;

    public async Task<Guid> Handle(CreateNoteCommand request, CancellationToken ct)
    {
        var note = new Note
        {
            Id = Guid.NewGuid(),
            NoteBlockId = request.NoteBlockId,
            Content = request.Content,
            Tags = request.Tags,
            AttachmentUrl = request.AttachmentUrl,
            CreatedAt = DateTime.UtcNow
        };
        await _repo.AddAsync(note, ct);
        return note.Id;
    }
}
