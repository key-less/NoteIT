namespace NoteIT.Application.Common.Models;

public record TicketDto(
    Guid Id,
    Guid? NoteId,
    string CompanyName,
    string Resource,
    string Contact,
    string Status,
    string Priority,
    DateTime? DueDate,
    string Description,
    string? StepsToReproduce,
    long? AutotaskTicketId,
    DateTime CreatedAt,
    DateTime? LastSyncedAt,
    bool IsClosed
);
