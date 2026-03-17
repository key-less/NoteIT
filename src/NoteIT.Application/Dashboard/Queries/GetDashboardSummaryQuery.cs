using MediatR;

namespace NoteIT.Application.Dashboard.Queries;

public record GetDashboardSummaryQuery(DateTime? From = null, DateTime? To = null) : IRequest<DashboardSummaryDto>;

public record DashboardSummaryDto(
    int TicketsCreatedToday,
    int TicketsClosedToday,
    int TicketsInProgress,
    int TicketsWaitingCustomer,
    int TicketsWaitingVendor,
    int TicketsOnHold,
    int NotesCreatedToday
);
