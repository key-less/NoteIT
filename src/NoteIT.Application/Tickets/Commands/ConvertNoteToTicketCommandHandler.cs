using MediatR;
using NoteIT.Application.Common.Models;
using NoteIT.Domain.Entities;
using NoteIT.Domain.Enums;
using NoteIT.Domain.Repositories;
using NoteIT.Domain.Services;

namespace NoteIT.Application.Tickets.Commands;

public class ConvertNoteToTicketCommandHandler : IRequestHandler<ConvertNoteToTicketCommand, TicketDto?>
{
    private readonly INoteRepository _noteRepo;
    private readonly ITicketRepository _ticketRepo;
    private readonly IAutotaskService _autotask;
    private readonly IAiAgentService _ai;
    private readonly ITicketRecentUsageRepository _recentUsage;

    public ConvertNoteToTicketCommandHandler(
        INoteRepository noteRepo,
        ITicketRepository ticketRepo,
        IAutotaskService autotask,
        IAiAgentService ai,
        ITicketRecentUsageRepository recentUsage)
    {
        _noteRepo = noteRepo;
        _ticketRepo = ticketRepo;
        _autotask = autotask;
        _ai = ai;
        _recentUsage = recentUsage;
    }

    public async Task<TicketDto?> Handle(ConvertNoteToTicketCommand request, CancellationToken ct)
    {
        var note = await _noteRepo.GetByIdAsync(request.NoteId, ct);
        if (note == null) return null;

        var existing = await _ticketRepo.GetByNoteIdAsync(note.Id, ct);
        if (existing?.AutotaskTicketId != null)
            return MapToDto(existing);

        string description = note.Content;
        string? steps = null;
        if (request.UseAiToEnrich)
        {
            var enriched = await _ai.EnrichNoteToTicketAsync(note.Content, ct);
            description = enriched.ClearDescription;
            steps = enriched.StepsToReproduce;
        }

        var ticket = existing ?? new Ticket
        {
            Id = Guid.NewGuid(),
            NoteId = note.Id,
            CompanyName = request.CompanyName,
            AutotaskCompanyId = request.CompanyId,
            Resource = request.Resource,
            AutotaskResourceId = request.ResourceId,
            Contact = request.Contact,
            AutotaskContactId = request.ContactId,
            Status = request.Status,
            Priority = request.Priority,
            Description = description,
            StepsToReproduce = steps,
            DueDate = request.DueDate,
            CreatedAt = DateTime.UtcNow
        };
        if (existing != null)
        {
            ticket.CompanyName = request.CompanyName;
            ticket.AutotaskCompanyId = request.CompanyId;
            ticket.Resource = request.Resource;
            ticket.AutotaskResourceId = request.ResourceId;
            ticket.Contact = request.Contact;
            ticket.AutotaskContactId = request.ContactId;
            ticket.Status = request.Status;
            ticket.Priority = request.Priority;
            ticket.Description = description;
            ticket.StepsToReproduce = steps;
            ticket.DueDate = request.DueDate;
        }

        try
        {
            var autotaskId = await _autotask.CreateTicketAsync(ticket, request.QueueId, ct);
            ticket.AutotaskTicketId = autotaskId;
            ticket.LastSyncedAt = DateTime.UtcNow;
        }
        catch
        {
            if (existing == null)
                await _ticketRepo.AddAsync(ticket, ct);
            else
                await _ticketRepo.UpdateAsync(ticket, ct);
            note.ConvertedToTicket = true;
            note.UpdatedAt = DateTime.UtcNow;
            await _noteRepo.UpdateAsync(note, ct);
            await _recentUsage.AddUsageAsync(request.CompanyId, request.CompanyName, request.ContactId, request.Contact, ct);
            return MapToDto(ticket);
        }

        if (existing == null)
            await _ticketRepo.AddAsync(ticket, ct);
        else
            await _ticketRepo.UpdateAsync(ticket, ct);

        note.ConvertedToTicket = true;
        note.UpdatedAt = DateTime.UtcNow;
        await _noteRepo.UpdateAsync(note, ct);

        await _recentUsage.AddUsageAsync(request.CompanyId, request.CompanyName, request.ContactId, request.Contact, ct);

        return MapToDto(ticket);
    }

    private static TicketDto MapToDto(Ticket t) => new(
        t.Id,
        t.NoteId,
        t.CompanyName,
        t.Resource,
        t.Contact,
        t.Status,
        t.Priority.ToString(),
        t.DueDate,
        t.Description,
        t.StepsToReproduce,
        t.AutotaskTicketId,
        t.CreatedAt,
        t.LastSyncedAt,
        AutotaskTicketStatus.IsClosed(t.Status)
    );
}
