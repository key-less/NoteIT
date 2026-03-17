using MediatR;

namespace NoteIT.Application.Notes.Commands;

public record CreateNoteCommand(Guid NoteBlockId, string Content, string? Tags = null, string? AttachmentUrl = null) : IRequest<Guid>;
