namespace NoteIT.Domain.Entities;

/// <summary>
/// Registro de Company/Contact usados recientemente al crear tickets (para "Recientes" en el formulario).
/// </summary>
public class TicketRecentUsage
{
    public Guid Id { get; set; }
    public long? CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public long? ContactId { get; set; }
    public string ContactName { get; set; } = string.Empty;
    public DateTime UsedAt { get; set; }
}
