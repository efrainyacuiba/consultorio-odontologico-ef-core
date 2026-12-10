using System.ComponentModel.DataAnnotations;

namespace ConsultorioDb.Models;

public class Pago
{
    public int Id { get; set; }

    [Range(0.01, 99999999)]
    public decimal Monto { get; set; }   // decimal para dinero (ODS 8)

    public DateOnly FechaPago { get; set; }

    public MetodoPago Metodo { get; set; } = MetodoPago.Efectivo;

    public int PacienteId { get; set; }
    public virtual Paciente Paciente { get; set; } = null!;

    public int? CitaId { get; set; }
    public virtual Cita? Cita { get; set; }
}
