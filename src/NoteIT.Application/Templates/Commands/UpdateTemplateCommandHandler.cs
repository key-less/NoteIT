using MediatR;
using NoteIT.Application.Common.Models;
using NoteIT.Domain.Repositories;

namespace NoteIT.Application.Templates.Commands;

public class UpdateTemplateCommandHandler : IRequestHandler<UpdateTemplateCommand, TemplateDto?>
{
    private readonly ITemplateRepository _repo;

    public UpdateTemplateCommandHandler(ITemplateRepository repo) => _repo = repo;

    public async Task<TemplateDto?> Handle(UpdateTemplateCommand request, CancellationToken ct)
    {
        var t = await _repo.GetByIdAsync(request.Id, ct);
        if (t == null) return null;
        t.Title = request.Title;
        t.Body = request.Body;
        t.Steps = request.Steps;
        t.Category = request.Category;
        await _repo.UpdateAsync(t, ct);
        return new TemplateDto(t.Id, t.Title, t.Body, t.Steps, t.Category, t.CreatedAt);
    }
}
