namespace NoteIT.Domain.Entities;

/// <summary>
/// Plantilla para crear notas o pre-rellenar tickets (casos repetitivos Capa 8).
/// </summary>
public class Template
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string? Steps { get; set; }
    public string? Category { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
