using ConsultorioDb.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registrar el contexto de base de datos mediante Inyección de Dependencias
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Comprobación rápida de la conexión: GET /salud
app.MapGet("/salud", async (ApplicationDbContext db) =>
    await db.Database.CanConnectAsync()
        ? Results.Ok(new { estado = "conectado", pacientes = await db.Pacientes.CountAsync() })
        : Results.Problem("No se pudo conectar a PostgreSQL"));

app.Run();
