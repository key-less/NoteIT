using MediatR;

namespace NoteIT.Application.Notes.Commands;

public record AttachNoteToAutotaskTicketCommand(Guid NoteId, long AutotaskTicketId) : IRequest<bool>;
