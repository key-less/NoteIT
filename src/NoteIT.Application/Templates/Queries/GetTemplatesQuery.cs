using MediatR;
using NoteIT.Application.Common.Models;

namespace NoteIT.Application.Templates.Queries;

public record GetTemplatesQuery : IRequest<IReadOnlyList<TemplateDto>>;
