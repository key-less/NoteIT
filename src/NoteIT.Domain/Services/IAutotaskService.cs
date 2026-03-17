using NoteIT.Domain.Entities;

namespace NoteIT.Domain.Services;

/// <summary>
/// Servicio para crear y consultar tickets en Autotask.
/// </summary>
public interface IAutotaskService
{
    Task<long> CreateTicketAsync(Ticket ticket, long? queueId = null, CancellationToken ct = default);
    Task<Ticket?> GetTicketByIdAsync(long autotaskTicketId, CancellationToken ct = default);
    Task<IReadOnlyList<Ticket>> QueryTicketsByStatusAsync(string[] statuses, CancellationToken ct = default);
    /// <summary>Busca tickets por número de ticket (por ejemplo T20250930.0020).</summary>
    Task<IReadOnlyList<Ticket>> QueryTicketsByNumberAsync(string ticketNumber, CancellationToken ct = default);
    Task UpdateTicketStatusAsync(long autotaskTicketId, string status, CancellationToken ct = default);
    /// <summary>Agrega una nota (TicketNote) a un ticket existente en Autotask.</summary>
    Task AddNoteToTicketAsync(long autotaskTicketId, string description, string? title = null, CancellationToken ct = default);
    /// <summary>Ejecuta una consulta mínima a Tickets/query para diagnóstico (status code y cuerpo de respuesta).</summary>
    Task<AutotaskTicketsDiagnosticResult> GetTicketsQueryDiagnosticAsync(CancellationToken ct = default);
}

public record AutotaskTicketsDiagnosticResult(bool Success, int StatusCode, string? ResponseBody);
