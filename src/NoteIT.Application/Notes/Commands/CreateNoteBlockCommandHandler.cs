using MediatR;
using NoteIT.Domain.Entities;
using NoteIT.Domain.Repositories;

namespace NoteIT.Application.Notes.Commands;

public class CreateNoteBlockCommandHandler : IRequestHandler<CreateNoteBlockCommand, Guid>
{
    private readonly INoteBlockRepository _repo;

    public CreateNoteBlockCommandHandler(INoteBlockRepository repo) => _repo = repo;

    public async Task<Guid> Handle(CreateNoteBlockCommand request, CancellationToken ct)
    {
        var block = new NoteBlock
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            CreatedAt = DateTime.UtcNow
        };
        await _repo.AddAsync(block, ct);
        return block.Id;
    }
}
