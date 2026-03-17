using MediatR;

namespace NoteIT.Application.Tickets.Commands;

public record SyncTicketsFromAutotaskCommand : IRequest<int>;
