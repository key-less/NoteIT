namespace NoteIT.Domain.Services;

/// <summary>
/// Respuesta de la IA al enriquecer una anotación para ticket.
/// </summary>
public record EnrichedTicketDto(
    string ClearDescription,
    string StepsToReproduce
);

/// <summary>
/// Agente de IA (estilo Copilot) con contexto de anotaciones para consultas y generación de tickets.
/// </summary>
public interface IAiAgentService
{
    /// <summary>
    /// Enriquecer una anotación en descripción clara y pasos a seguir para el ticket.
    /// </summary>
    Task<EnrichedTicketDto> EnrichNoteToTicketAsync(string noteContent, CancellationToken ct = default);

    /// <summary>
    /// Consulta sobre las anotaciones (sin crear ticket). Usa contexto guardado para respuestas más certeras.
    /// </summary>
    Task<string> QueryAboutNotesAsync(string userQuery, IReadOnlyList<string> recentNotes, IReadOnlyList<string> conversationHistory, CancellationToken ct = default);
}
