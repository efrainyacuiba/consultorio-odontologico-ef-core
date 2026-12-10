using System.ComponentModel.DataAnnotations;

namespace ConsultorioDb.Models;

public class Cita
{
    public int Id { get; set; }

    public DateTime Inicio { get; set; }

    public DateTime Fin { get; set; }

    [Range(1, 4)]   // cantidad de bloques de 30 minutos
    public int Bloques { get; set; } = 1;

    public EstadoCita Estado { get; set; } = EstadoCita.Agendada;

    public DateTime? InicioOriginal { get; set; }   // fecha original si se reprogramó

    public int Reprogramaciones { get; set; }

    [StringLength(150)]
    public string? Motivo { get; set; }

    public int PacienteId { get; set; }
    public virtual Paciente Paciente { get; set; } = null!;

    public int OdontologoId { get; set; }
    public virtual Odontologo Odontologo { get; set; } = null!;

    public virtual ICollection<Tratamiento> Tratamientos { get; set; } = new HashSet<Tratamiento>();
    public virtual ICollection<Pago> Pagos { get; set; } = new HashSet<Pago>();
}
