using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NoteIT.Application;
using NoteIT.Domain.Entities;
using NoteIT.Infrastructure;
using NoteIT.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(builder.Configuration["Cors:Origins"]?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? new[] { "http://localhost:5173" })
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NoteITDbContext>();
    await db.Database.EnsureCreatedAsync();

    await EnsureNoteAttachmentColumnsAsync(db);

    var defaults = new[]
    {
        new Template { Id = Guid.NewGuid(), Title = "Reset de contraseña", Body = "Usuario solicita restablecimiento de contraseña.", Steps = "1. Verificar identidad\n2. Restablecer en AD/365\n3. Comunicar nueva contraseña temporal", Category = "Contraseña", CreatedAt = DateTime.UtcNow },
        new Template { Id = Guid.NewGuid(), Title = "Cambio de correo", Body = "Solicitud de cambio de dirección de correo electrónico.", Steps = "1. Verificar identidad\n2. Actualizar en directorio\n3. Confirmar envío/recepción", Category = "Correo", CreatedAt = DateTime.UtcNow },
        new Template { Id = Guid.NewGuid(), Title = "Mover/restaurar archivo", Body = "Usuario necesita mover o restaurar un archivo/carpeta.", Steps = "1. Ubicar archivo original\n2. Realizar movimiento o restauración\n3. Verificar permisos", Category = "Archivos", CreatedAt = DateTime.UtcNow },
        new Template { Id = Guid.NewGuid(), Title = "Problema de acceso a carpeta", Body = "Usuario no puede acceder a carpeta compartida o recurso de red.", Steps = "1. Verificar permisos en el recurso\n2. Comprobar conectividad\n3. Ajustar permisos si aplica", Category = "Acceso", CreatedAt = DateTime.UtcNow },
        new Template { Id = Guid.NewGuid(), Title = "No abre aplicación / error al iniciar", Body = "Aplicación no inicia o muestra error al abrir.", Steps = "1. Reproducir el error\n2. Revisar permisos y dependencias\n3. Reinstalar o reparar si aplica", Category = "Software", CreatedAt = DateTime.UtcNow },
    };

    try
    {
        if (!await db.Templates.AnyAsync())
        {
            db.Templates.AddRange(defaults);
            await db.SaveChangesAsync();
        }
    }
    catch (SqliteException ex) when (ex.SqliteErrorCode == 1 && ex.Message.Contains("no such table", StringComparison.OrdinalIgnoreCase))
    {
        await db.Database.EnsureDeletedAsync();
        await db.Database.EnsureCreatedAsync();

        db.Templates.AddRange(defaults);
        await db.SaveChangesAsync();
    }
}

static async Task EnsureNoteAttachmentColumnsAsync(NoteITDbContext db)
{
    // Solo añadir columnas si no existen (evita error y log "fail" en SQLite)
    await using var connection = db.Database.GetDbConnection();
    if (connection.State != System.Data.ConnectionState.Open)
        await connection.OpenAsync();

    async Task<bool> ColumnExistsAsync(string columnName)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM pragma_table_info('Notes') WHERE name=@name";
        var p = cmd.CreateParameter();
        p.ParameterName = "@name";
        p.Value = columnName;
        cmd.Parameters.Add(p);
        var count = Convert.ToInt64(await cmd.ExecuteScalarAsync() ?? 0L);
        return count > 0;
    }

    async Task AddColumnIfMissingAsync(string columnName, string sqlType)
    {
        if (await ColumnExistsAsync(columnName)) return;
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = $"ALTER TABLE Notes ADD COLUMN {columnName} {sqlType} NULL;";
        await cmd.ExecuteNonQueryAsync();
    }

    await AddColumnIfMissingAsync("LinkedAutotaskTicketId", "INTEGER");
    await AddColumnIfMissingAsync("LinkedAt", "TEXT");
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.MapControllers();
app.Run();
