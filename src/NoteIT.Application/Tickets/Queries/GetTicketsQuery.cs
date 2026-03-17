using MediatR;
using NoteIT.Application.Common.Models;

namespace NoteIT.Application.Tickets.Queries;

public record GetTicketsQuery(string? Status = null) : IRequest<IReadOnlyList<TicketDto>>;
