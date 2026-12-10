using ConsultorioDb.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsultorioDb.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // LISTA DE TABLAS
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Odontologo> Odontologos { get; set; }
    public DbSet<HorarioAtencion> HorariosAtencion { get; set; }
    public DbSet<Paciente> Pacientes { get; set; }
    public DbSet<HistorialClinico> HistorialesClinicos { get; set; }
    public DbSet<Cita> Citas { get; set; }
    public DbSet<TipoTratamiento> TiposTratamiento { get; set; }
    public DbSet<Tratamiento> Tratamientos { get; set; }
    public DbSet<Pago> Pagos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Los enums se guardan como texto legible en PostgreSQL
        modelBuilder.Entity<Usuario>().Property(u => u.Rol).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<Odontologo>().Property(o => o.Especialidad).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<TipoTratamiento>().Property(t => t.Especialidad).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<Cita>().Property(c => c.Estado).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<Pago>().Property(p => p.Metodo).HasConversion<string>().HasMaxLength(20);

        // Índices únicos
        modelBuilder.Entity<Usuario>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<Odontologo>().HasIndex(o => o.Email).IsUnique();
        modelBuilder.Entity<Paciente>().HasIndex(p => p.Ci).IsUnique();
        modelBuilder.Entity<Paciente>().HasIndex(p => p.Email).IsUnique();
        modelBuilder.Entity<TipoTratamiento>().HasIndex(t => t.Nombre).IsUnique();
        modelBuilder.Entity<HorarioAtencion>()
            .HasIndex(h => new { h.OdontologoId, h.DiaSemana, h.HoraInicio }).IsUnique();
        modelBuilder.Entity<Cita>().HasIndex(c => new { c.OdontologoId, c.Inicio });
        modelBuilder.Entity<Cita>().HasIndex(c => new { c.PacienteId, c.Inicio });

        // Relaciones 1:1
        modelBuilder.Entity<HistorialClinico>()
            .HasOne(h => h.Paciente).WithOne(p => p.Historial)
            .HasForeignKey<HistorialClinico>(h => h.PacienteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Odontologo>()
            .HasOne(o => o.Usuario).WithOne(u => u.Odontologo)
            .HasForeignKey<Odontologo>(o => o.UsuarioId)
            .OnDelete(DeleteBehavior.SetNull);

        // Comportamiento al borrar: no se pierde historial ni dinero por accidente
        modelBuilder.Entity<HorarioAtencion>()
            .HasOne(h => h.Odontologo).WithMany(o => o.Horarios).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Cita>()
            .HasOne(c => c.Paciente).WithMany(p => p.Citas).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Cita>()
            .HasOne(c => c.Odontologo).WithMany(o => o.Citas).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Tratamiento>()
            .HasOne(t => t.Cita).WithMany(c => c.Tratamientos).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Tratamiento>()
            .HasOne(t => t.HistorialClinico).WithMany(h => h.Tratamientos).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Tratamiento>()
            .HasOne(t => t.TipoTratamiento).WithMany(t => t.Tratamientos).OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<Pago>()
            .HasOne(p => p.Paciente).WithMany(pa => pa.Pagos).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Pago>()
            .HasOne(p => p.Cita).WithMany(c => c.Pagos).OnDelete(DeleteBehavior.SetNull);

        // Reglas de integridad a nivel de base de datos (restricciones CHECK)
        modelBuilder.Entity<HorarioAtencion>(e =>
        {
            e.ToTable(t => t.HasCheckConstraint("ck_horarios_dia_valido", "\"DiaSemana\" BETWEEN 1 AND 7"));
            e.ToTable(t => t.HasCheckConstraint("ck_horarios_rango_valido", "\"HoraFin\" > \"HoraInicio\""));
        });
        modelBuilder.Entity<Cita>(e =>
        {
            e.ToTable(t => t.HasCheckConstraint("ck_citas_bloques_validos", "\"Bloques\" BETWEEN 1 AND 4"));
            e.ToTable(t => t.HasCheckConstraint("ck_citas_fin_mayor_inicio", "\"Fin\" > \"Inicio\""));
        });
        modelBuilder.Entity<Tratamiento>()
            .ToTable(t => t.HasCheckConstraint("ck_tratamientos_costo_valido", "\"Costo\" >= 0"));
        modelBuilder.Entity<Pago>()
            .ToTable(t => t.HasCheckConstraint("ck_pagos_monto_positivo", "\"Monto\" > 0"));
        modelBuilder.Entity<TipoTratamiento>()
            .ToTable(t => t.HasCheckConstraint("ck_tipos_costo_valido", "\"CostoReferencial\" >= 0"));

        // Fechas y horas de cita sin zona horaria (hora local del consultorio)
        modelBuilder.Entity<Cita>().Property(c => c.Inicio).HasColumnType("timestamp without time zone");
        modelBuilder.Entity<Cita>().Property(c => c.Fin).HasColumnType("timestamp without time zone");
        modelBuilder.Entity<Cita>().Property(c => c.InicioOriginal).HasColumnType("timestamp without time zone");

        // Precisión de decimales (dinero): 18 dígitos, 2 decimales, evita errores de redondeo (ODS 8)
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var properties = entityType.GetProperties()
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?));

            foreach (var property in properties)
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }
        }
    }
}
