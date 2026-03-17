using MediatR;
using NoteIT.Domain.Repositories;

namespace NoteIT.Application.Templates.Commands;

public class DeleteTemplateCommandHandler : IRequestHandler<DeleteTemplateCommand, bool>
{
    private readonly ITemplateRepository _repo;

    public DeleteTemplateCommandHandler(ITemplateRepository repo) => _repo = repo;

    public async Task<bool> Handle(DeleteTemplateCommand request, CancellationToken ct)
    {
        var t = await _repo.GetByIdAsync(request.Id, ct);
        if (t == null) return false;
        await _repo.DeleteAsync(t, ct);
        return true;
    }
}
