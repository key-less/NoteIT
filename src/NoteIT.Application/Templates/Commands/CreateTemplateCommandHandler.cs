using MediatR;
using NoteIT.Application.Common.Models;
using NoteIT.Domain.Entities;
using NoteIT.Domain.Repositories;

namespace NoteIT.Application.Templates.Commands;

public class CreateTemplateCommandHandler : IRequestHandler<CreateTemplateCommand, TemplateDto>
{
    private readonly ITemplateRepository _repo;

    public CreateTemplateCommandHandler(ITemplateRepository repo) => _repo = repo;

    public async Task<TemplateDto> Handle(CreateTemplateCommand request, CancellationToken ct)
    {
        var t = new Template
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Body = request.Body,
            Steps = request.Steps,
            Category = request.Category,
            CreatedAt = DateTime.UtcNow
        };
        await _repo.AddAsync(t, ct);
        return new TemplateDto(t.Id, t.Title, t.Body, t.Steps, t.Category, t.CreatedAt);
    }
}
