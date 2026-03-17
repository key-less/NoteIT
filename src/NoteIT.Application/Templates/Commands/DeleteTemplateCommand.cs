using MediatR;

namespace NoteIT.Application.Templates.Commands;

public record DeleteTemplateCommand(Guid Id) : IRequest<bool>;
