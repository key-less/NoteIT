using MediatR;
using NoteIT.Application.Common.Models;
using NoteIT.Domain.Repositories;

namespace NoteIT.Application.Templates.Queries;

public class GetTemplatesQueryHandler : IRequestHandler<GetTemplatesQuery, IReadOnlyList<TemplateDto>>
{
    private readonly ITemplateRepository _repo;

    public GetTemplatesQueryHandler(ITemplateRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<TemplateDto>> Handle(GetTemplatesQuery request, CancellationToken ct)
    {
        var list = await _repo.GetAllAsync(ct);
        return list.Select(t => new TemplateDto(t.Id, t.Title, t.Body, t.Steps, t.Category, t.CreatedAt)).ToList();
    }
}
