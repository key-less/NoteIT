using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using NoteIT.Domain.Services;

namespace NoteIT.Infrastructure.OpenAI;

public class OpenAiAgentService : IAiAgentService
{
    private readonly HttpClient _http;
    private readonly OpenAiOptions _options;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    public OpenAiAgentService(HttpClient http, IOptions<OpenAiOptions> options)
    {
        _http = http;
        _options = options.Value;
        _http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _options.ApiKey);
        _http.BaseAddress = new Uri("https://api.openai.com/v1/");
    }

    public async Task<EnrichedTicketDto> EnrichNoteToTicketAsync(string noteContent, CancellationToken ct = default)
    {
        var system = @"Eres un asistente que convierte anotaciones breves de soporte TI en descripciones claras para tickets de HelpDesk.
Responde ÚNICAMENTE en JSON con dos campos: ""clear_description"" (descripción clara del problema) y ""steps_to_reproduce"" (pasos a realizar para resolver o reproducir, numerados).
Sé conciso y profesional. Si la anotación ya está clara, mejórala solo un poco.";
        var user = $"Anotación del ingeniero:\n\n{noteContent}";
        var json = await ChatAsync(system, user, ct);
        json = json.Trim();
        if (json.StartsWith("```")) { var start = json.IndexOf('\n') + 1; var end = json.LastIndexOf("```", StringComparison.Ordinal); json = end > start ? json[start..end] : json[start..]; }
        var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var desc = root.TryGetProperty("clear_description", out var d) ? d.GetString() ?? noteContent : noteContent;
        var steps = root.TryGetProperty("steps_to_reproduce", out var s) ? s.GetString() ?? "" : "";
        return new EnrichedTicketDto(desc, steps);
    }

    public async Task<string> QueryAboutNotesAsync(string userQuery, IReadOnlyList<string> recentNotes, IReadOnlyList<string> conversationHistory, CancellationToken ct = default)
    {
        var context = new StringBuilder();
        context.AppendLine("Contexto: anotaciones recientes del bloque de notas (para respuestas más certeras):");
        foreach (var n in recentNotes.Take(15))
            context.AppendLine("- " + n);
        context.AppendLine("\nHistorial reciente de conversación:");
        foreach (var h in conversationHistory.Take(20))
            context.AppendLine(h);
        var system = "Eres un asistente para un ingeniero de soporte/Help Desk. Responde con base en las anotaciones y el historial proporcionados. Sé breve y útil. Responde en el mismo idioma que el usuario.";
        var user = context + "\n\nPregunta del usuario: " + userQuery;
        return await ChatAsync(system, user, ct);
    }

    private async Task<string> ChatAsync(string system, string user, CancellationToken ct)
    {
        var payload = new
        {
            model = _options.Model,
            messages = new[]
            {
                new { role = "system", content = system },
                new { role = "user", content = user }
            },
            max_tokens = 1024
        };
        var json = JsonSerializer.Serialize(payload, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _http.PostAsync("chat/completions", content, ct);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadAsStringAsync(ct);
        using var doc = JsonDocument.Parse(body);
        var choice = doc.RootElement.GetProperty("choices")[0];
        var message = choice.GetProperty("message").GetProperty("content").GetString() ?? "";
        return message.Trim();
    }
}
