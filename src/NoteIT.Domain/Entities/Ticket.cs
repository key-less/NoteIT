using NoteIT.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace NoteIT.Domain.Entities;

/// <summary>
/// Ticket creado desde una anotación, sincronizado con Autotask.
/// </summary>
public class Ticket
{
    public Guid Id { get; set; }
    public Guid? NoteId { get; set; }

    public string CompanyName { get; set; } = string.Empty;
    public long? AutotaskCompanyId { get; set; }
    public string Resource { get; set; } = string.Empty;
    public long? AutotaskResourceId { get; set; }
    public string Contact { get; set; } = string.Empty;
    public long? AutotaskContactId { get; set; }
    public string Status { get; set; } = string.Empty;
    public TicketPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? StepsToReproduce { get; set; }

    [NotMapped]
    public string? TicketNumber { get; set; }

    public long? AutotaskTicketId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? LastSyncedAt { get; set; }

    public Note? Note { get; set; }
}
