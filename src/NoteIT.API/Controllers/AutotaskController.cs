using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using NoteIT.Domain.Enums;
using NoteIT.Domain.Repositories;
using NoteIT.Domain.Services;
using NoteIT.Infrastructure.Autotask;

namespace NoteIT.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutotaskController : ControllerBase
{
    private readonly IAutotaskLookupService _lookup;
    private readonly IAutotaskService _autotask;
    private readonly IAutotaskZoneResolver _zoneResolver;
    private readonly ITicketRecentUsageRepository _recentUsage;
    private readonly AutotaskOptions _options;

    public AutotaskController(IAutotaskLookupService lookup, IAutotaskService autotask, IAutotaskZoneResolver zoneResolver, ITicketRecentUsageRepository recentUsage, IOptions<AutotaskOptions> options)
    {
        _lookup = lookup;
        _autotask = autotask;
        _zoneResolver = zoneResolver;
        _recentUsage = recentUsage;
        _options = options.Value;
    }

    /// <summary>
    /// Obtiene la zona y URL correcta para el usuario API (ZoneInformation). No requiere autenticación.
    /// Usa esta URL en Autotask:BaseUrl si no estás seguro de tu zona.
    /// </summary>
    [HttpGet("zone")]
    public async Task<IActionResult> GetZone(CancellationToken ct)
    {
        var zone = await _zoneResolver.GetZoneAsync(_options.ApiUsername, ct);
        if (zone == null)
            return NotFound(new { error = "No se pudo obtener la zona. Verifica ApiUsername (email del usuario API)." });
        return Ok(new { zoneName = zone.ZoneName, url = zone.Url, fullApiBaseUrl = zone.FullApiBaseUrl });
    }

    /// <summary>
    /// Diagnóstico: zona + resultado de una consulta mínima a Tickets/query. Muestra el error exacto de Autotask si falla.
    /// </summary>
    [HttpGet("diagnostic")]
    public async Task<IActionResult> GetDiagnostic(CancellationToken ct)
    {
        var zone = await _zoneResolver.GetZoneAsync(_options.ApiUsername, ct);
        var ticketsDiag = await _autotask.GetTicketsQueryDiagnosticAsync(ct);
        return Ok(new
        {
            zone = zone == null ? null : new { zone.ZoneName, zone.Url, zone.FullApiBaseUrl },
            configuredBaseUrl = string.IsNullOrWhiteSpace(_options.BaseUrl) ? "(resolver por zona)" : _options.BaseUrl,
            ticketsQuery = new
            {
                success = ticketsDiag.Success,
                statusCode = ticketsDiag.StatusCode,
                message = ticketsDiag.Success ? null : ticketsDiag.ResponseBody
            }
        });
    }

    [HttpGet("companies")]
    public async Task<IActionResult> SearchCompanies([FromQuery] string? q, [FromQuery] int limit = 20, CancellationToken ct = default)
    {
        try
        {
            return Ok(await _lookup.SearchCompaniesAsync(q, limit, ct));
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(502, new { error = ex.Message });
        }
    }

    [HttpGet("companies/{companyId:long}/contacts")]
    public async Task<IActionResult> GetContacts(long companyId, [FromQuery] string? q, [FromQuery] int limit = 30, CancellationToken ct = default)
    {
        try
        {
            return Ok(await _lookup.GetContactsByCompanyAsync(companyId, q, limit, ct));
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(502, new { error = ex.Message });
        }
    }

    [HttpGet("resources")]
    public async Task<IActionResult> GetResources([FromQuery] int limit = 100, CancellationToken ct = default)
    {
        try
        {
            return Ok(await _lookup.GetResourcesAsync(limit, ct));
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(502, new { error = ex.Message });
        }
    }

    /// <summary>Colas configuradas (Level I Support, Level II Support) para asignar al crear tickets.</summary>
    [HttpGet("queues")]
    public IActionResult GetQueues()
    {
        var list = new List<object>();
        if (_options.LevelIQueueId is > 0)
            list.Add(new { id = _options.LevelIQueueId!.Value, name = "Level I Support" });
        if (_options.LevelIIQueueId is > 0)
            list.Add(new { id = _options.LevelIIQueueId!.Value, name = "Level II Support" });
        if (list.Count == 0 && _options.DefaultQueueId is > 0)
            list.Add(new { id = _options.DefaultQueueId!.Value, name = "Default" });
        return Ok(list);
    }

    [HttpGet("recent")]
    public async Task<IActionResult> GetRecent(CancellationToken ct = default)
    {
        var companies = await _recentUsage.GetRecentCompaniesAsync(10, ct);
        var contacts = await _recentUsage.GetRecentContactsAsync(10, ct);
        return Ok(new
        {
            companies = companies.Select(c => new { id = c.Id, name = c.Name }),
            contacts = contacts.Select(c => new { id = c.Id, name = c.Name })
        });
    }

    /// <summary>
    /// Lista tickets existentes en Autotask para poder anexar una anotación como nota al ticket.
    /// Si se indica ticketNumber, se busca por número de ticket (ej. T20250930.0020) ignorando el filtro de estado.
    /// </summary>
    [HttpGet("tickets")]
    public async Task<IActionResult> GetTickets(
        [FromQuery] string? status,
        [FromQuery] string? ticketNumber,
        [FromQuery] int limit = 50,
        CancellationToken ct = default)
    {
        IReadOnlyList<Domain.Entities.Ticket> tickets;

        try
        {
            if (!string.IsNullOrWhiteSpace(ticketNumber))
            {
                tickets = await _autotask.QueryTicketsByNumberAsync(ticketNumber, ct);
            }
            else
            {
                var statuses = string.IsNullOrWhiteSpace(status)
                    ? (_options.OpenStatusIds.Length > 0
                        ? _options.OpenStatusIds.Select(x => x.ToString()).ToArray()
                        : new[]
                        {
                            AutotaskTicketStatus.InProgress,
                            AutotaskTicketStatus.OnHold,
                            AutotaskTicketStatus.WaitingCustomer,
                            AutotaskTicketStatus.WaitingVendor
                        })
                    : new[] { status.Trim() };
                tickets = await _autotask.QueryTicketsByStatusAsync(statuses, ct);
            }
        }
        catch (InvalidOperationException ex)
        {
            return StatusCode(502, new { error = ex.Message });
        }

        var filtered = tickets;
        if (_options.OpenStatusIds.Length > 0)
        {
            var openSet = new HashSet<int>(_options.OpenStatusIds);
            filtered = tickets
                .Where(t => int.TryParse(t.Status, out var statusId) && openSet.Contains(statusId))
                .ToList();
        }

        var list = filtered
            .Take(limit)
            .Select(t =>
            {
                string? statusLabel = null;
                if (int.TryParse(t.Status, out var statusId) && _options.StatusNameMap != null && _options.StatusNameMap.TryGetValue(statusId, out var label))
                    statusLabel = label;
                return new
                {
                    id = t.AutotaskTicketId!.Value,
                    ticketNumber = t.TicketNumber,
                    companyName = t.CompanyName,
                    contact = t.Contact,
                    status = t.Status,
                    statusLabel
                };
            });
        return Ok(list);
    }

}
