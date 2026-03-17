using MediatR;
using NoteIT.Application.Common.Models;
using NoteIT.Domain.Repositories;

namespace NoteIT.Application.Notes.Queries;

public class SearchNotesQueryHandler : IRequestHandler<SearchNotesQuery, IReadOnlyList<NoteSearchResultDto>>
{
    private readonly INoteRepository _repo;

    public SearchNotesQueryHandler(INoteRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<NoteSearchResultDto>> Handle(SearchNotesQuery request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Q))
            return Array.Empty<NoteSearchResultDto>();

        var notes = await _repo.SearchAsync(request.Q.Trim(), request.BlockId, request.Tag, request.Limit, ct);
        return notes.Select(n =>
        {
            var blockTitle = n.NoteBlock?.Title ?? "";
            var snippet = n.Content.Length > 200 ? n.Content[..200] + "…" : n.Content;
            return new NoteSearchResultDto(n.Id, n.NoteBlockId, blockTitle, snippet, n.CreatedAt);
        }).ToList();
    }
}
