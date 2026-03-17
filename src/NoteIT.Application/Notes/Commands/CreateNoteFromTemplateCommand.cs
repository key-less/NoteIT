using MediatR;

namespace NoteIT.Application.Notes.Commands;

public record CreateNoteFromTemplateCommand(Guid NoteBlockId, Guid TemplateId) : IRequest<Guid?>;
