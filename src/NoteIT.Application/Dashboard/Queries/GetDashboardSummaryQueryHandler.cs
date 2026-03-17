using MediatR;
using NoteIT.Domain.Repositories;

namespace NoteIT.Application.Dashboard.Queries;

public class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
{
    private readonly IDashboardStatsRepository _repo;

    public GetDashboardSummaryQueryHandler(IDashboardStatsRepository repo) => _repo = repo;

    public async Task<DashboardSummaryDto> Handle(GetDashboardSummaryQuery request, CancellationToken ct)
    {
        var from = request.From ?? DateTime.UtcNow.Date;
        var to = (request.To ?? DateTime.UtcNow.Date).Date.AddDays(1);
        var s = await _repo.GetStatsAsync(from, to, ct);
        return new DashboardSummaryDto(
            s.TicketsCreatedInPeriod,
            s.TicketsClosedInPeriod,
            s.TicketsInProgress,
            s.TicketsWaitingCustomer,
            s.TicketsWaitingVendor,
            s.TicketsOnHold,
            s.NotesCreatedInPeriod
        );
    }
}
