using MediatR;
using NoteIT.Application.Common.Models;
using NoteIT.Domain.Enums;

namespace NoteIT.Application.Tickets.Commands;

public record ConvertNoteToTicketCommand(
    Guid NoteId,
    string CompanyName,
    long? CompanyId,
    string Resource,
    long? ResourceId,
    string Contact,
    long? ContactId,
    string Status,
    TicketPriority Priority,
    bool UseAiToEnrich,
    DateTime? DueDate,
    long? QueueId = null
) : IRequest<TicketDto?>;
