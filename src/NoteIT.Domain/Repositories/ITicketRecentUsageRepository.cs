using NoteIT.Domain.Entities;

namespace NoteIT.Domain.Repositories;

public interface ITicketRecentUsageRepository
{
    Task AddUsageAsync(long? companyId, string companyName, long? contactId, string contactName, CancellationToken ct = default);
    Task<IReadOnlyList<(long Id, string Name)>> GetRecentCompaniesAsync(int limit = 10, CancellationToken ct = default);
    Task<IReadOnlyList<(long Id, string Name)>> GetRecentContactsAsync(int limit = 10, CancellationToken ct = default);
}
