using System.ComponentModel.DataAnnotations;

namespace ConsultorioDb.Models;

public class HorarioAtencion // Entidad Hijo de Odontologo
{
    public int Id { get; set; }

    [Range(1, 7)]   // 1 = lunes ... 7 = domingo (ISO)
    public int DiaSemana { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    // Relación: clave foránea y referencia al padre
    public int OdontologoId { get; set; }
    public virtual Odontologo Odontologo { get; set; } = null!;
}
