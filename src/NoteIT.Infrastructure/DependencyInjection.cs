using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoteIT.Domain.Repositories;
using NoteIT.Domain.Services;
using NoteIT.Infrastructure.Autotask;
using NoteIT.Infrastructure.OpenAI;
using NoteIT.Infrastructure.Persistence;

namespace NoteIT.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMemoryCache();

        services.AddDbContext<NoteITDbContext>(options =>
        {
            var conn = configuration.GetConnectionString("DefaultConnection");
            if (!string.IsNullOrEmpty(conn) && conn.Contains("Host=", StringComparison.OrdinalIgnoreCase))
                options.UseNpgsql(conn);
            else
                options.UseSqlite(connectionString: conn ?? "Data Source=noteit.db");
        });

        services.AddScoped<INoteBlockRepository, NoteBlockRepository>();
        services.AddScoped<INoteRepository, NoteRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<IAiConversationContextRepository, AiConversationContextRepository>();
        services.AddScoped<ITemplateRepository, TemplateRepository>();
        services.AddScoped<IDashboardStatsRepository, DashboardStatsRepository>();
        services.AddScoped<ITicketRecentUsageRepository, TicketRecentUsageRepository>();

        services.Configure<AutotaskOptions>(configuration.GetSection(AutotaskOptions.SectionName));
        services.Configure<OpenAiOptions>(configuration.GetSection(OpenAiOptions.SectionName));

        services.AddHttpClient<IAutotaskZoneResolver, AutotaskZoneResolver>();
        services.AddHttpClient<IAutotaskService, AutotaskApiClient>();
        services.AddHttpClient<IAutotaskLookupService, AutotaskApiClient>();
        services.AddHttpClient<IAiAgentService, OpenAiAgentService>();

        return services;
    }
}
