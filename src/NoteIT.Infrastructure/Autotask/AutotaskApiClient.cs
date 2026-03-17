using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using NoteIT.Domain.Entities;
using NoteIT.Domain.Enums;
using NoteIT.Domain.Services;

namespace NoteIT.Infrastructure.Autotask;

/// <summary>
/// Cliente REST para Autotask según documentación oficial.
/// Rutas de entidades (base: /atservicesrest/v1.0/):
/// - Tickets (query POST, GET by id, POST create, PATCH update)
/// - TicketNotes (POST create) — https://www.autotask.net/help/developerhelp/Content/APIs/REST/Entities/TicketNotesEntity.htm
/// - Companies/query, Contacts/query, Resources/query
/// </summary>
public class AutotaskApiClient : IAutotaskService, IAutotaskLookupService
{
    private static readonly HttpStatusCode TooManyRequests = (HttpStatusCode)429;
    private static readonly SemaphoreSlim AutotaskThrottle = new(2, 2);
    private const int TicketNoteDescriptionMaxLength = 32000;
    private const int TicketNoteTitleMaxLength = 250;
    /// <summary>publish = 1: All Autotask Users (documentación TicketNotes).</summary>
    private const int TicketNotePublishAll = 1;

    private readonly HttpClient _http;
    private readonly AutotaskOptions _options;
    private readonly IMemoryCache _cache;
    private readonly IAutotaskZoneResolver _zoneResolver;
    private readonly SemaphoreSlim _zoneLock = new(1, 1);
    private bool _zoneResolved;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    private static readonly string[] TicketIncludeFields =
    {
        "id",
        "TicketNumber",
        "CompanyID",
        "ContactID",
        "AssignedResourceID",
        "Status",
        "DueDateTime",
        "Title",
        "Description"
    };

    /// <summary>TTL para listados que cambian poco (Resources).</summary>
    private static readonly TimeSpan CacheResources = TimeSpan.FromMinutes(15);

    /// <summary>TTL para búsquedas (Companies, Contacts) para no golpear la API en cada tecla.</summary>
    private static readonly TimeSpan CacheLookup = TimeSpan.FromMinutes(5);

    public AutotaskApiClient(HttpClient http, IOptions<AutotaskOptions> options, IMemoryCache cache, IAutotaskZoneResolver zoneResolver)
    {
        _http = http;
        _options = options.Value;
        _cache = cache;
        _zoneResolver = zoneResolver;
        // Documentación Autotask REST: headers obligatorios UserName, Secret, ApiIntegrationCode (Tracking Identifier)
        _http.DefaultRequestHeaders.Add("UserName", _options.ApiUsername);
        _http.DefaultRequestHeaders.Add("Secret", _options.ApiPassword);
        _http.DefaultRequestHeaders.Add("ApiIntegrationCode", _options.TrackingIdentifier);
        _http.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");
        if (_options.ResourceID.HasValue)
            _http.DefaultRequestHeaders.Add("ImpersonationResourceId", _options.ResourceID.Value.ToString());
        if (!string.IsNullOrWhiteSpace(_options.BaseUrl))
        {
            _http.BaseAddress = new Uri(NormalizeBaseUrl(_options.BaseUrl));
            _zoneResolved = true;
        }
    }

    /// <summary>Lanza con mensaje claro si Autotask devuelve 401 (credenciales incorrectas o usuario API inactivo).</summary>
    private static void ThrowIfUnauthorized(HttpResponseMessage response, string body)
    {
        if (response.StatusCode != HttpStatusCode.Unauthorized) return;
        throw new InvalidOperationException(
            "Autotask rechazó la conexión (401 No autorizado). " +
            "Comprueba en appsettings: ApiUsername (email del usuario API), ApiPassword (secreto) y TrackingIdentifier (ApiIntegrationCode en Admin > API Tracking > Security). " +
            "Opcional: ResourceID (Resource ID del usuario API) para atribuir las acciones.");
    }

    private static void ThrowIfError(HttpResponseMessage response, string body, string context)
    {
        if (response.IsSuccessStatusCode) return;
        ThrowIfUnauthorized(response, body);
        throw new InvalidOperationException($"Autotask {context} error ({(int)response.StatusCode}): {body}");
    }

    private static async Task<HttpResponseMessage> SendWithThrottleAsync(Func<Task<HttpResponseMessage>> send, CancellationToken ct)
    {
        var delayMs = 500;
        for (var attempt = 0; attempt < 3; attempt++)
        {
            await AutotaskThrottle.WaitAsync(ct).ConfigureAwait(false);
            try
            {
                var response = await send().ConfigureAwait(false);
                if (response.StatusCode != TooManyRequests)
                    return response;
                response.Dispose();
            }
            finally
            {
                AutotaskThrottle.Release();
            }

            await Task.Delay(delayMs, ct).ConfigureAwait(false);
            delayMs *= 2;
        }

        await AutotaskThrottle.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            return await send().ConfigureAwait(false);
        }
        finally
        {
            AutotaskThrottle.Release();
        }
    }

    private static string NormalizeBaseUrl(string url)
    {
        var u = url.TrimEnd('/');
        if (!u.EndsWith("/v1.0", StringComparison.OrdinalIgnoreCase))
            u += "/v1.0";
        return u + "/";
    }

    private async Task EnsureZoneResolvedAsync(CancellationToken ct)
    {
        if (_zoneResolved) return;
        await _zoneLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (_zoneResolved) return;
            if (!string.IsNullOrWhiteSpace(_options.BaseUrl))
            {
                _http.BaseAddress ??= new Uri(NormalizeBaseUrl(_options.BaseUrl));
                _zoneResolved = true;
                return;
            }
            var zone = await _zoneResolver.GetZoneAsync(_options.ApiUsername, ct).ConfigureAwait(false);
            if (zone != null)
            {
                _http.BaseAddress = new Uri(zone.FullApiBaseUrl);
                _zoneResolved = true;
            }
            else
            {
                _http.BaseAddress ??= new Uri("https://webservices.autotask.net/atservicesrest/v1.0/");
                _zoneResolved = true;
            }
        }
        finally { _zoneLock.Release(); }
    }

    public async Task<long> CreateTicketAsync(Ticket ticket, long? queueId = null, CancellationToken ct = default)
    {
        await EnsureZoneResolvedAsync(ct).ConfigureAwait(false);
        var due = ticket.DueDate ?? DateTime.UtcNow.AddDays(3);
        var effectiveQueueId = queueId ?? _options.DefaultQueueId ?? _options.LevelIQueueId;
        var payload = new Dictionary<string, object?>
        {
            ["companyID"] = ticket.AutotaskCompanyId,
            ["queueID"] = effectiveQueueId,
            ["dueDateTime"] = due.ToString("yyyy-MM-ddTHH:mm:ssZ"),
            ["priority"] = (int)ticket.Priority,
            ["description"] = ticket.Description,
            ["title"] = $"NoteIT: {ticket.CompanyName} - {ticket.Contact}"
        };
        if (ticket.AutotaskResourceId.HasValue)
            payload["assignedResourceID"] = ticket.AutotaskResourceId.Value;
        if (ticket.AutotaskContactId.HasValue)
            payload["contactID"] = ticket.AutotaskContactId.Value;
        if (!string.IsNullOrWhiteSpace(ticket.StepsToReproduce))
            payload["description"] = ticket.Description + "\n\nPasos a seguir:\n" + ticket.StepsToReproduce;

        var json = JsonSerializer.Serialize(payload, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await SendWithThrottleAsync(() => _http.PostAsync("Tickets", content, ct), ct).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        ThrowIfError(response, body, "Tickets");
        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        if (root.TryGetProperty("itemId", out var idEl) || root.TryGetProperty("ItemId", out idEl))
            return idEl.GetInt64();
        throw new InvalidOperationException("Autotask did not return itemId: " + body);
    }

    public async Task<Ticket?> GetTicketByIdAsync(long autotaskTicketId, CancellationToken ct = default)
    {
        await EnsureZoneResolvedAsync(ct).ConfigureAwait(false);
        var response = await SendWithThrottleAsync(() => _http.GetAsync($"Tickets/{autotaskTicketId}", ct), ct).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        ThrowIfError(response, body, "Tickets");
        return ParseTicketFromJson(body, autotaskTicketId);
    }

    public async Task<IReadOnlyList<Ticket>> QueryTicketsByStatusAsync(string[] statuses, CancellationToken ct = default)
    {
        await EnsureZoneResolvedAsync(ct).ConfigureAwait(false);
        var list = new List<Ticket>();
        var seen = new HashSet<long>();
        var allNumeric = statuses.All(s => int.TryParse(s, out _));

        if (allNumeric && statuses.Length > 0)
        {
            foreach (var status in statuses)
            {
                // Autotask REST filters are case-sensitive and generally use PascalCase field names.
                var filter = new
                {
                    filter = new[] { new { op = "eq", field = "Status", value = int.Parse(status) } },
                    includeFields = TicketIncludeFields,
                    maxRecords = 50
                };
                var json = JsonSerializer.Serialize(filter, JsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await SendWithThrottleAsync(() => _http.PostAsync("Tickets/query", content, ct), ct).ConfigureAwait(false);
                var body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
                ThrowIfError(response, body, "Tickets/query");
                try
                {
                    using var doc = JsonDocument.Parse(body);
                    if (!doc.RootElement.TryGetProperty("items", out var items)) continue;
                    foreach (var item in items.EnumerateArray())
                    {
                        var id = item.GetProperty("id").GetInt64();
                        if (!seen.Add(id)) continue;
                        var t = ParseTicketElement(item, id);
                        if (t != null) list.Add(t);
                    }
                }
                catch { /* ignore parse errors per status */ }
            }
        }
        if (list.Count == 0)
        {
            var anyFilter = new
            {
                filter = new[] { new { op = "exist", field = "id" } },
                includeFields = TicketIncludeFields,
                maxRecords = 50
            };
            var anyJson = JsonSerializer.Serialize(anyFilter, JsonOptions);
            var anyContent = new StringContent(anyJson, Encoding.UTF8, "application/json");
            var anyResponse = await SendWithThrottleAsync(() => _http.PostAsync("Tickets/query", anyContent, ct), ct).ConfigureAwait(false);
            var anyBody = await anyResponse.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            ThrowIfError(anyResponse, anyBody, "Tickets/query");
            if (anyResponse.IsSuccessStatusCode)
            {
                try
                {
                    using var doc = JsonDocument.Parse(anyBody);
                    if (doc.RootElement.TryGetProperty("items", out var items))
                    {
                        foreach (var item in items.EnumerateArray())
                        {
                            var id = item.GetProperty("id").GetInt64();
                            var t = ParseTicketElement(item, id, acceptAnyStatus: true);
                            if (t != null) list.Add(t);
                        }
                    }
                }
                catch { /* ignore */ }
            }
        }
        return list;
    }

    public async Task<IReadOnlyList<Ticket>> QueryTicketsByNumberAsync(string ticketNumber, CancellationToken ct = default)
    {
        await EnsureZoneResolvedAsync(ct).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(ticketNumber))
            return Array.Empty<Ticket>();

        var value = ticketNumber.Trim();
        // Autotask REST API usa PascalCase en filtros (ej. CompanyName). Probamos TicketNumber y ticketNumber.
        var filterExact = new { filter = new[] { new { op = "eq", field = "TicketNumber", value } }, includeFields = TicketIncludeFields, maxRecords = 50 };
        var list = await QueryTicketsWithFilterAsync(filterExact, acceptAnyStatus: true, ct);
        if (list.Count > 0)
        {
            await EnrichTicketNamesAsync(list, ct).ConfigureAwait(false);
            return list;
        }

        var filterExactCamel = new { filter = new[] { new { op = "eq", field = "ticketNumber", value } }, includeFields = TicketIncludeFields, maxRecords = 50 };
        list = await QueryTicketsWithFilterAsync(filterExactCamel, acceptAnyStatus: true, ct);
        if (list.Count > 0)
        {
            await EnrichTicketNamesAsync(list, ct).ConfigureAwait(false);
            return list;
        }

        var filterContains = new { filter = new[] { new { op = "contains", field = "TicketNumber", value } }, includeFields = TicketIncludeFields, maxRecords = 50 };
        list = await QueryTicketsWithFilterAsync(filterContains, acceptAnyStatus: true, ct);
        if (list.Count > 0)
            await EnrichTicketNamesAsync(list, ct).ConfigureAwait(false);
        if (list.Count > 0) return list;

        // Fallback: buscar por prefijo (antes del punto) y filtrar en memoria
        var prefix = value;
        var dotIndex = value.IndexOf('.');
        if (dotIndex > 0)
            prefix = value[..dotIndex];

        if (!string.IsNullOrWhiteSpace(prefix) && prefix.Length >= 4)
        {
            var filterStartsWith = new
            {
                filter = new[] { new { op = "startsWith", field = "TicketNumber", value = prefix } },
                includeFields = TicketIncludeFields,
                maxRecords = 50
            };
            var prefList = await QueryTicketsWithFilterAsync(filterStartsWith, acceptAnyStatus: true, ct);
            if (prefList.Count > 0)
            {
                await EnrichTicketNamesAsync(prefList, ct).ConfigureAwait(false);
                var match = prefList
                    .Where(t => !string.IsNullOrWhiteSpace(t.TicketNumber))
                    .Where(t => string.Equals(t.TicketNumber, value, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                return match.Count > 0 ? match : prefList;
            }
        }

        // Último fallback: probar sin la "T" inicial y/o sin punto
        var compact = value.Replace(".", "", StringComparison.Ordinal);
        var noT = value.StartsWith("T", StringComparison.OrdinalIgnoreCase) ? value[1..] : value;
        var filterContainsCompact = new
        {
            filter = new[] { new { op = "contains", field = "TicketNumber", value = compact } },
            includeFields = TicketIncludeFields,
            maxRecords = 50
        };
        list = await QueryTicketsWithFilterAsync(filterContainsCompact, acceptAnyStatus: true, ct);
        if (list.Count == 0 && !string.Equals(noT, value, StringComparison.OrdinalIgnoreCase))
        {
            var filterContainsNoT = new
            {
                filter = new[] { new { op = "contains", field = "TicketNumber", value = noT } },
                includeFields = TicketIncludeFields,
                maxRecords = 50
            };
            list = await QueryTicketsWithFilterAsync(filterContainsNoT, acceptAnyStatus: true, ct);
        }
        if (list.Count > 0)
            await EnrichTicketNamesAsync(list, ct).ConfigureAwait(false);
        return list;
    }

    private async Task<List<Ticket>> QueryTicketsWithFilterAsync(object filter, bool acceptAnyStatus, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(filter, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await SendWithThrottleAsync(() => _http.PostAsync("Tickets/query", content, ct), ct).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(ct);
        ThrowIfError(response, body, "Tickets/query");
        var list = new List<Ticket>();
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (!doc.RootElement.TryGetProperty("items", out var items)) return list;
            foreach (var item in items.EnumerateArray())
            {
                var id = item.GetProperty("id").GetInt64();
                var t = ParseTicketElement(item, id, acceptAnyStatus);
                if (t != null) list.Add(t);
            }
        }
        catch
        {
            // ignore parse errors
        }
        return list;
    }

    /// <summary>Actualiza el estado de un ticket (PATCH Tickets). Doc: usar itemId en el body.</summary>
    public async Task UpdateTicketStatusAsync(long autotaskTicketId, string status, CancellationToken ct = default)
    {
        await EnsureZoneResolvedAsync(ct).ConfigureAwait(false);
        var payload = new Dictionary<string, object> { ["itemId"] = autotaskTicketId, ["status"] = status };
        var json = JsonSerializer.Serialize(payload, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await SendWithThrottleAsync(() => _http.PatchAsync("Tickets", content, ct), ct).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        ThrowIfError(response, body, "PATCH Tickets");
    }

    /// <summary>Crea una nota en un ticket (TicketNotes). Doc: TicketNotesEntity — description 32000, title 250, publish respetado.</summary>
    public async Task AddNoteToTicketAsync(long autotaskTicketId, string description, string? title = null, CancellationToken ct = default)
    {
        await EnsureZoneResolvedAsync(ct).ConfigureAwait(false);
        var payload = new Dictionary<string, object>
        {
            ["ticketID"] = autotaskTicketId,
            ["description"] = description.Length > TicketNoteDescriptionMaxLength ? description[..TicketNoteDescriptionMaxLength] : description,
            ["title"] = string.IsNullOrWhiteSpace(title) ? "NoteIT" : (title.Length > TicketNoteTitleMaxLength ? title[..TicketNoteTitleMaxLength] : title),
            ["publish"] = TicketNotePublishAll,
            ["noteType"] = _options.TicketNoteTypeId ?? 1
        };
        var json = JsonSerializer.Serialize(payload, JsonOptions);

        async Task<HttpResponseMessage> PostAsync(string path)
        {
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            return await SendWithThrottleAsync(() => _http.PostAsync(path, content, ct), ct).ConfigureAwait(false);
        }

        // Algunos tenants devuelven 404 en TicketNotes; probamos variantes conocidas.
        var response = await PostAsync("TicketNotes").ConfigureAwait(false);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            response.Dispose();
            response = await PostAsync("TicketNote").ConfigureAwait(false);
        }
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            response.Dispose();
            response = await PostAsync($"Tickets/{autotaskTicketId}/Notes").ConfigureAwait(false);
        }

        var body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        ThrowIfError(response, body, "TicketNotes");
    }

    public async Task<AutotaskTicketsDiagnosticResult> GetTicketsQueryDiagnosticAsync(CancellationToken ct = default)
    {
        await EnsureZoneResolvedAsync(ct).ConfigureAwait(false);
            var filter = new { filter = new[] { new { op = "exist", field = "id" } }, maxRecords = 1 };
        var json = JsonSerializer.Serialize(filter, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await SendWithThrottleAsync(() => _http.PostAsync("Tickets/query", content, ct), ct).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        return new AutotaskTicketsDiagnosticResult(response.IsSuccessStatusCode, (int)response.StatusCode, body);
    }

    private static Ticket? ParseTicketFromJson(string body, long id)
    {
        using var doc = JsonDocument.Parse(body);
        return ParseTicketElement(doc.RootElement, id);
    }

    private static Ticket? ParseTicketElement(JsonElement item, long id, bool acceptAnyStatus = false)
    {
        try
        {
            var status = GetStringOrNumber(item, "status", "Status") ?? "";
            if (!acceptAnyStatus && !AutotaskTicketStatus.All.Contains(status, StringComparer.OrdinalIgnoreCase))
                return null;
            return new Ticket
            {
                AutotaskTicketId = id,
                TicketNumber = GetString(item, "ticketNumber", "TicketNumber"),
                CompanyName = GetString(item, "companyName", "CompanyName") ?? "",
                AutotaskCompanyId = GetLong(item, "companyID", "CompanyID"),
                Contact = GetString(item, "contactName", "ContactName") ?? "",
                AutotaskContactId = GetLong(item, "contactID", "ContactID"),
                Resource = GetString(item, "assignedResourceName", "AssignedResourceName") ?? "",
                AutotaskResourceId = GetLong(item, "assignedResourceID", "AssignedResourceID"),
                Status = status,
                DueDate = GetDateTime(item, "dueDateTime", "DueDateTime"),
                Description = GetString(item, "description", "Description") ?? "",
                Priority = TicketPriority.Normal
            };
        }
        catch
        {
            return null;
        }
    }

    private static string? GetString(JsonElement e, string camel, string pascal)
    {
        if (e.TryGetProperty(camel, out var p)) return p.GetString();
        if (e.TryGetProperty(pascal, out p)) return p.GetString();
        return null;
    }

    /// <summary>Obtiene un valor como string aunque la API devuelva número (ej. status como picklist ID).</summary>
    private static string? GetStringOrNumber(JsonElement e, string camel, string pascal)
    {
        if (!e.TryGetProperty(camel, out var p)) e.TryGetProperty(pascal, out p);
        if (p.ValueKind == JsonValueKind.String) return p.GetString();
        if (p.ValueKind == JsonValueKind.Number && p.TryGetInt32(out var num)) return num.ToString();
        return null;
    }

    private static DateTime? GetDateTime(JsonElement e, string camel, string pascal)
    {
        if (e.TryGetProperty(camel, out var p) && p.ValueKind != JsonValueKind.Null) return p.GetDateTime();
        if (e.TryGetProperty(pascal, out p) && p.ValueKind != JsonValueKind.Null) return p.GetDateTime();
        return null;
    }

    public async Task<IReadOnlyList<CompanyLookupDto>> SearchCompaniesAsync(string? searchTerm, int limit = 20, CancellationToken ct = default)
    {
        await EnsureZoneResolvedAsync(ct).ConfigureAwait(false);
        var key = $"autotask:companies:{searchTerm?.Trim() ?? ""}:{limit}";
        return await _cache.GetOrCreateAsync(key, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheLookup;
            var filter = new List<object>();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                filter.Add(new { op = "contains", field = "CompanyName", value = searchTerm.Trim() });
            }
            filter.Add(new { op = "eq", field = "IsActive", value = true });
            var body = new { filter, maxRecords = limit };
            var json = JsonSerializer.Serialize(body, JsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await SendWithThrottleAsync(() => _http.PostAsync("Companies/query", content, ct), ct).ConfigureAwait(false);
            var responseBody = await response.Content.ReadAsStringAsync(ct);
            ThrowIfError(response, responseBody, "Companies/query");
            return ParseCompaniesResponse(responseBody, limit);
        }) ?? Array.Empty<CompanyLookupDto>();
    }

    public async Task<IReadOnlyList<ContactLookupDto>> GetContactsByCompanyAsync(long companyId, string? searchTerm, int limit = 30, CancellationToken ct = default)
    {
        await EnsureZoneResolvedAsync(ct).ConfigureAwait(false);
        var key = $"autotask:contacts:{companyId}:{searchTerm?.Trim() ?? ""}:{limit}";
        return await _cache.GetOrCreateAsync(key, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheLookup;
            var filter = new List<object> { new { op = "eq", field = "CompanyID", value = companyId } };
            if (!string.IsNullOrWhiteSpace(searchTerm))
                filter.Add(new { op = "contains", field = "FirstName", value = searchTerm.Trim() });
            var body = new { filter, maxRecords = limit };
            var json = JsonSerializer.Serialize(body, JsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await SendWithThrottleAsync(() => _http.PostAsync("Contacts/query", content, ct), ct).ConfigureAwait(false);
            var responseBody = await response.Content.ReadAsStringAsync(ct);
            ThrowIfError(response, responseBody, "Contacts/query");
            return ParseContactsResponse(responseBody, limit);
        }) ?? Array.Empty<ContactLookupDto>();
    }

    public async Task<IReadOnlyList<ResourceLookupDto>> GetResourcesAsync(int limit = 100, CancellationToken ct = default)
    {
        await EnsureZoneResolvedAsync(ct).ConfigureAwait(false);
        var key = $"autotask:resources:{limit}";
        return await _cache.GetOrCreateAsync(key, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheResources;
            var filter = new[] { new { op = "eq", field = "IsActive", value = true } };
            var body = new { filter, maxRecords = limit };
            var json = JsonSerializer.Serialize(body, JsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await SendWithThrottleAsync(() => _http.PostAsync("Resources/query", content, ct), ct).ConfigureAwait(false);
            var responseBody = await response.Content.ReadAsStringAsync(ct);
            ThrowIfError(response, responseBody, "Resources/query");
            return ParseResourcesResponse(responseBody, limit);
        }) ?? Array.Empty<ResourceLookupDto>();
    }

    private static IReadOnlyList<CompanyLookupDto> ParseCompaniesResponse(string body, int max)
    {
        var list = new List<CompanyLookupDto>();
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (!doc.RootElement.TryGetProperty("items", out var items)) return list;
            foreach (var item in items.EnumerateArray().Take(max))
            {
                var id = GetLong(item, "id", "Id");
                var name = GetString(item, "companyName", "CompanyName") ?? "";
                if (id.HasValue) list.Add(new CompanyLookupDto(id.Value, name));
            }
        }
        catch { /* ignore */ }
        return list;
    }

    private static IReadOnlyList<ContactLookupDto> ParseContactsResponse(string body, int max)
    {
        var list = new List<ContactLookupDto>();
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (!doc.RootElement.TryGetProperty("items", out var items)) return list;
            foreach (var item in items.EnumerateArray().Take(max))
            {
                var id = GetLong(item, "id", "Id");
                var first = GetString(item, "firstName", "FirstName") ?? "";
                var last = GetString(item, "lastName", "LastName") ?? "";
                var email = GetString(item, "emailAddress", "EmailAddress");
                if (id.HasValue) list.Add(new ContactLookupDto(id.Value, first, last, email));
            }
        }
        catch { /* ignore */ }
        return list;
    }

    private static IReadOnlyList<ResourceLookupDto> ParseResourcesResponse(string body, int max)
    {
        var list = new List<ResourceLookupDto>();
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (!doc.RootElement.TryGetProperty("items", out var items)) return list;
            foreach (var item in items.EnumerateArray().Take(max))
            {
                var id = GetLong(item, "id", "Id");
                var name = GetString(item, "userName", "UserName") ?? GetString(item, "firstName", "FirstName") ?? "";
                if (id.HasValue) list.Add(new ResourceLookupDto(id.Value, name));
            }
        }
        catch { /* ignore */ }
        return list;
    }

    private static long? GetLong(JsonElement e, string camel, string pascal)
    {
        if (e.TryGetProperty(camel, out var p)) return p.GetInt64();
        if (e.TryGetProperty(pascal, out p)) return p.GetInt64();
        return null;
    }

    private async Task<string?> GetCompanyNameByIdAsync(long companyId, CancellationToken ct)
    {
        var key = $"autotask:company:{companyId}";
        return await _cache.GetOrCreateAsync(key, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheLookup;
            var filter = new
            {
                filter = new[] { new { op = "eq", field = "id", value = companyId } },
                includeFields = new[] { "id", "CompanyName" },
                maxRecords = 1
            };
            var json = JsonSerializer.Serialize(filter, JsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await SendWithThrottleAsync(() => _http.PostAsync("Companies/query", content, ct), ct).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            ThrowIfError(response, body, "Companies/query");
            try
            {
                using var doc = JsonDocument.Parse(body);
                if (!doc.RootElement.TryGetProperty("items", out var items)) return null;
                var item = items.EnumerateArray().FirstOrDefault();
                if (item.ValueKind == JsonValueKind.Undefined) return null;
                return GetString(item, "companyName", "CompanyName");
            }
            catch
            {
                return null;
            }
        });
    }

    private async Task<string?> GetContactNameByIdAsync(long contactId, CancellationToken ct)
    {
        var key = $"autotask:contact:{contactId}";
        return await _cache.GetOrCreateAsync(key, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheLookup;
            var filter = new
            {
                filter = new[] { new { op = "eq", field = "id", value = contactId } },
                includeFields = new[] { "id", "FirstName", "LastName" },
                maxRecords = 1
            };
            var json = JsonSerializer.Serialize(filter, JsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await SendWithThrottleAsync(() => _http.PostAsync("Contacts/query", content, ct), ct).ConfigureAwait(false);
            var body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            ThrowIfError(response, body, "Contacts/query");
            try
            {
                using var doc = JsonDocument.Parse(body);
                if (!doc.RootElement.TryGetProperty("items", out var items)) return null;
                var item = items.EnumerateArray().FirstOrDefault();
                if (item.ValueKind == JsonValueKind.Undefined) return null;
                var first = GetString(item, "firstName", "FirstName") ?? "";
                var last = GetString(item, "lastName", "LastName") ?? "";
                var name = (first + " " + last).Trim();
                return string.IsNullOrWhiteSpace(name) ? null : name;
            }
            catch
            {
                return null;
            }
        });
    }

    private async Task EnrichTicketNamesAsync(IReadOnlyList<Ticket> tickets, CancellationToken ct)
    {
        foreach (var t in tickets)
        {
            if (string.IsNullOrWhiteSpace(t.CompanyName) && t.AutotaskCompanyId.HasValue)
            {
                var name = await GetCompanyNameByIdAsync(t.AutotaskCompanyId.Value, ct).ConfigureAwait(false);
                if (!string.IsNullOrWhiteSpace(name))
                    t.CompanyName = name;
            }

            if (string.IsNullOrWhiteSpace(t.Contact) && t.AutotaskContactId.HasValue)
            {
                var name = await GetContactNameByIdAsync(t.AutotaskContactId.Value, ct).ConfigureAwait(false);
                if (!string.IsNullOrWhiteSpace(name))
                    t.Contact = name;
            }
        }
    }
}
