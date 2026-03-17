namespace NoteIT.Application.Common.Models;

public record NoteBlockDto(
    Guid Id,
    string Title,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    int NotesCount
);
