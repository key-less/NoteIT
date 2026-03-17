using MediatR;
using NoteIT.Application.Common.Models;

namespace NoteIT.Application.Tickets.Commands;

public record RetryAutotaskCreateCommand(Guid TicketId) : IRequest<TicketDto?>;
