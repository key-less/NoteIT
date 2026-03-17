using MediatR;

namespace NoteIT.Application.Notes.Commands;

public record CreateNoteBlockCommand(string Title) : IRequest<Guid>;
