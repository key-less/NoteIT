namespace NoteIT.Domain.Repositories;

public interface IDashboardStatsRepository
{
    Task<DashboardStats> GetStatsAsync(DateTime from, DateTime to, CancellationToken ct = default);
}

public record DashboardStats(
    int TicketsCreatedInPeriod,
    int TicketsClosedInPeriod,
    int TicketsInProgress,
    int TicketsWaitingCustomer,
    int TicketsWaitingVendor,
    int TicketsOnHold,
    int NotesCreatedInPeriod
);
