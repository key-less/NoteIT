using MediatR;
using NoteIT.Domain.Entities;
using NoteIT.Domain.Repositories;

namespace NoteIT.Application.Notes.Commands;

public class CreateNoteFromTemplateCommandHandler : IRequestHandler<CreateNoteFromTemplateCommand, Guid?>
{
    private readonly INoteRepository _noteRepo;
    private readonly ITemplateRepository _templateRepo;

    public CreateNoteFromTemplateCommandHandler(INoteRepository noteRepo, ITemplateRepository templateRepo)
    {
        _noteRepo = noteRepo;
        _templateRepo = templateRepo;
    }

    public async Task<Guid?> Handle(CreateNoteFromTemplateCommand request, CancellationToken ct)
    {
        var template = await _templateRepo.GetByIdAsync(request.TemplateId, ct);
        if (template == null) return null;
        var content = template.Body;
        if (!string.IsNullOrWhiteSpace(template.Steps))
            content += "\n\nPasos:\n" + template.Steps;
        var note = new Note
        {
            Id = Guid.NewGuid(),
            NoteBlockId = request.NoteBlockId,
            Content = content,
            CreatedAt = DateTime.UtcNow
        };
        await _noteRepo.AddAsync(note, ct);
        return note.Id;
    }
}
