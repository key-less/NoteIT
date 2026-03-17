using MediatR;

namespace NoteIT.Application.Ai.Queries;

public record QueryAboutNotesQuery(
    Guid? NoteBlockId,
    string UserQuery
) : IRequest<string>;
