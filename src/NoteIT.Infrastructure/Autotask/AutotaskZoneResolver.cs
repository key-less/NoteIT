using System.Text.Json;
using NoteIT.Domain.Services;

namespace NoteIT.Infrastructure.Autotask;

/// <summary>
/// Resuelve la zona Autotask según documentación oficial (ZoneInformation).
/// GET https://webservices.autotask.net/atservicesrest/v1.0/zoneInformation?user=apiUser@domain.com
/// No requiere autenticación.
/// </summary>
public class AutotaskZoneResolver : IAutotaskZoneResolver
{
    private const string ZoneInformationBaseUrl = "https://webservices.autotask.net/atservicesrest/v1.0/";
    private readonly HttpClient _http;

    public AutotaskZoneResolver(HttpClient http)
    {
        _http = http;
        _http.BaseAddress = new Uri(ZoneInformationBaseUrl);
        _http.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");
    }

    public async Task<AutotaskZoneInfo?> GetZoneAsync(string apiUserEmail, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(apiUserEmail)) return null;
        var encoded = Uri.EscapeDataString(apiUserEmail.Trim());
        var response = await _http.GetAsync($"zoneInformation?user={encoded}", ct);
        if (!response.IsSuccessStatusCode) return null;
        var body = await response.Content.ReadAsStringAsync(ct);
        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            var zoneName = root.TryGetProperty("zoneName", out var zn) ? zn.GetString() ?? "" : "";
            var url = root.TryGetProperty("url", out var u) ? u.GetString()?.TrimEnd('/') ?? "" : "";
            if (string.IsNullOrEmpty(url)) return null;
            var fullApiBaseUrl = url + "/v1.0/";
            return new AutotaskZoneInfo(zoneName, url, fullApiBaseUrl);
        }
        catch
        {
            return null;
        }
    }
}
