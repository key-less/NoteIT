namespace NoteIT.Application.Common.Models;

public record NoteDto(
    Guid Id,
    Guid NoteBlockId,
    string Content,
    string? Tags,
    string? AttachmentUrl,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    bool ConvertedToTicket,
    long? LinkedAutotaskTicketId = null,
    DateTime? LinkedAt = null
);
