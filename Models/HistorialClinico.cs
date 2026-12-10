using System.ComponentModel.DataAnnotations;

namespace ConsultorioDb.Models;

public class HistorialClinico
{
    public int Id { get; set; }

    [StringLength(2000)]
    public string? Antecedentes { get; set; }

    // Relación 1:1 con Paciente (FK única, se configura en el DbContext)
    public int PacienteId { get; set; }
    public virtual Paciente Paciente { get; set; } = null!;

    public virtual ICollection<Tratamiento> Tratamientos { get; set; } = new HashSet<Tratamiento>();
}
