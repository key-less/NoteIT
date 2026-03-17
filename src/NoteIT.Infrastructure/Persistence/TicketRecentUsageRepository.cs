using Microsoft.EntityFrameworkCore;
using NoteIT.Domain.Entities;
using NoteIT.Domain.Repositories;

namespace NoteIT.Infrastructure.Persistence;

public class TicketRecentUsageRepository : ITicketRecentUsageRepository
{
    private readonly NoteITDbContext _db;

    public TicketRecentUsageRepository(NoteITDbContext db) => _db = db;

    public async Task AddUsageAsync(long? companyId, string companyName, long? contactId, string contactName, CancellationToken ct = default)
    {
        _db.TicketRecentUsages.Add(new TicketRecentUsage
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            CompanyName = companyName,
            ContactId = contactId,
            ContactName = contactName,
            UsedAt = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<(long Id, string Name)>> GetRecentCompaniesAsync(int limit = 10, CancellationToken ct = default)
    {
        var list = await _db.TicketRecentUsages
            .Where(x => x.CompanyId != null)
            .OrderByDescending(x => x.UsedAt)
            .Take(50)
            .Select(x => new { x.CompanyId, x.CompanyName })
            .ToListAsync(ct);
        var seen = new HashSet<long>();
        var result = new List<(long, string)>();
        foreach (var x in list)
        {
            if (x.CompanyId == null || !seen.Add(x.CompanyId.Value)) continue;
            result.Add((x.CompanyId.Value, x.CompanyName ?? ""));
            if (result.Count >= limit) break;
        }
        return result;
    }

    public async Task<IReadOnlyList<(long Id, string Name)>> GetRecentContactsAsync(int limit = 10, CancellationToken ct = default)
    {
        var list = await _db.TicketRecentUsages
            .Where(x => x.ContactId != null)
            .OrderByDescending(x => x.UsedAt)
            .Take(50)
            .Select(x => new { x.ContactId, x.ContactName })
            .ToListAsync(ct);
        var seen = new HashSet<long>();
        var result = new List<(long, string)>();
        foreach (var x in list)
        {
            if (x.ContactId == null || !seen.Add(x.ContactId.Value)) continue;
            result.Add((x.ContactId.Value, x.ContactName ?? ""));
            if (result.Count >= limit) break;
        }
        return result;
    }
}
