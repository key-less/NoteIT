namespace NoteIT.Domain.Entities;

/// <summary>
/// Contexto de conversación con la IA (estilo Copilot: memoria de anotaciones para respuestas más certeras).
/// </summary>
public class AiConversationContext
{
    public Guid Id { get; set; }
    public Guid? NoteBlockId { get; set; }
    public string Role { get; set; } = "User"; // User | Assistant | System
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
