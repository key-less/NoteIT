using MediatR;

namespace NoteIT.Application.Notes.Commands;

public record UpdateNoteCommand(Guid NoteId, string? Content, string? Tags, string? AttachmentUrl) : IRequest<bool>;
