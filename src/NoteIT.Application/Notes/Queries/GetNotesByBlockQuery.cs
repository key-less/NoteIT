using MediatR;
using NoteIT.Application.Common.Models;

namespace NoteIT.Application.Notes.Queries;

public record GetNotesByBlockQuery(Guid NoteBlockId) : IRequest<IReadOnlyList<NoteDto>>;
