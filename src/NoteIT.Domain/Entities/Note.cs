namespace NoteIT.Domain.Entities;

/// <summary>
/// Una anotación dentro de un bloque de notas.
/// </summary>
public class Note
{
    public Guid Id { get; set; }
    public Guid NoteBlockId { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? Tags { get; set; }
    public string? AttachmentUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool ConvertedToTicket { get; set; }
    /// <summary>ID del ticket de Autotask al que se anexó esta nota (agregada como TicketNote).</summary>
    public long? LinkedAutotaskTicketId { get; set; }
    public DateTime? LinkedAt { get; set; }

    public NoteBlock NoteBlock { get; set; } = null!;
    public Ticket? Ticket { get; set; }
}
