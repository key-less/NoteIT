using MediatR;
using NoteIT.Application.Common.Models;

namespace NoteIT.Application.Notes.Queries;

public record SearchNotesQuery(string? Q, Guid? BlockId, string? Tag = null, int Limit = 50) : IRequest<IReadOnlyList<NoteSearchResultDto>>;

public record NoteSearchResultDto(Guid NoteId, Guid NoteBlockId, string BlockTitle, string ContentSnippet, DateTime CreatedAt);
