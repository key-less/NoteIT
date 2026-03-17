using MediatR;
using NoteIT.Domain.Services;

namespace NoteIT.Application.Ai.Commands;

public record EnrichNoteCommand(string NoteContent) : IRequest<EnrichedTicketDto>;
