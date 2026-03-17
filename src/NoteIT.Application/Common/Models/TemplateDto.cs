namespace NoteIT.Application.Common.Models;

public record TemplateDto(
    Guid Id,
    string Title,
    string Body,
    string? Steps,
    string? Category,
    DateTime CreatedAt
);
