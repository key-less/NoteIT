using Microsoft.EntityFrameworkCore;
using NoteIT.Domain.Entities;

namespace NoteIT.Infrastructure.Persistence;

public class NoteITDbContext : DbContext
{
    public NoteITDbContext(DbContextOptions<NoteITDbContext> options) : base(options) { }

    public DbSet<NoteBlock> NoteBlocks => Set<NoteBlock>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<AiConversationContext> AiConversationContexts => Set<AiConversationContext>();
    public DbSet<Template> Templates => Set<Template>();
    public DbSet<TicketRecentUsage> TicketRecentUsages => Set<TicketRecentUsage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NoteBlock>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).HasMaxLength(500);
        });

        modelBuilder.Entity<Note>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.NoteBlock).WithMany(x => x.Notes).HasForeignKey(x => x.NoteBlockId).OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.Content).HasMaxLength(10000);
            e.Property(x => x.Tags).HasMaxLength(500);
            e.Property(x => x.AttachmentUrl).HasMaxLength(2000);
        });
        modelBuilder.Entity<Note>().Property(x => x.LinkedAutotaskTicketId);

        modelBuilder.Entity<Ticket>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Note).WithOne(x => x!.Ticket).HasForeignKey<Ticket>(x => x.NoteId).OnDelete(DeleteBehavior.SetNull);
            e.Property(x => x.CompanyName).HasMaxLength(500);
            e.Property(x => x.Resource).HasMaxLength(500);
            e.Property(x => x.Contact).HasMaxLength(500);
            e.Property(x => x.Status).HasMaxLength(100);
            e.Property(x => x.Description).HasMaxLength(8000);
            e.Property(x => x.StepsToReproduce).HasMaxLength(4000);
        });

        modelBuilder.Entity<AiConversationContext>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Role).HasMaxLength(50);
            e.Property(x => x.Content).HasMaxLength(8000);
        });

        modelBuilder.Entity<Template>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).HasMaxLength(300);
            e.Property(x => x.Body).HasMaxLength(8000);
            e.Property(x => x.Steps).HasMaxLength(4000);
            e.Property(x => x.Category).HasMaxLength(100);
        });

        modelBuilder.Entity<TicketRecentUsage>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.CompanyName).HasMaxLength(500);
            e.Property(x => x.ContactName).HasMaxLength(500);
        });
    }
}
