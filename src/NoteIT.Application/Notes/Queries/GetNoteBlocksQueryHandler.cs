using MediatR;
using NoteIT.Application.Common.Models;
using NoteIT.Domain.Repositories;

namespace NoteIT.Application.Notes.Queries;

public class GetNoteBlocksQueryHandler : IRequestHandler<GetNoteBlocksQuery, IReadOnlyList<NoteBlockDto>>
{
    private readonly INoteBlockRepository _blockRepo;
    private readonly INoteRepository _noteRepo;

    public GetNoteBlocksQueryHandler(INoteBlockRepository blockRepo, INoteRepository noteRepo)
    {
        _blockRepo = blockRepo;
        _noteRepo = noteRepo;
    }

    public async Task<IReadOnlyList<NoteBlockDto>> Handle(GetNoteBlocksQuery request, CancellationToken ct)
    {
        var blocks = await _blockRepo.GetAllAsync(ct);
        var result = new List<NoteBlockDto>();
        foreach (var b in blocks)
        {
            var notes = await _noteRepo.GetByBlockIdAsync(b.Id, ct);
            result.Add(new NoteBlockDto(b.Id, b.Title, b.CreatedAt, b.UpdatedAt, notes.Count));
        }
        return result.OrderByDescending(x => x.CreatedAt).ToList();
    }
}
