namespace NoteIT.Domain.Entities;

/// <summary>
/// Bloque de notas (agrupación de anotaciones).
/// </summary>
public class NoteBlock
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ICollection<Note> Notes { get; set; } = new List<Note>();
}
