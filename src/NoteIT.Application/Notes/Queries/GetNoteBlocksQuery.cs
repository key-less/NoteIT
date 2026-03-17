using MediatR;
using NoteIT.Application.Common.Models;

namespace NoteIT.Application.Notes.Queries;

public record GetNoteBlocksQuery : IRequest<IReadOnlyList<NoteBlockDto>>;
