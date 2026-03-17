using MediatR;
using NoteIT.Application.Common.Models;

namespace NoteIT.Application.Templates.Commands;

public record CreateTemplateCommand(string Title, string Body, string? Steps, string? Category) : IRequest<TemplateDto>;
