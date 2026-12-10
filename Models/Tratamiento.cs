using System.ComponentModel.DataAnnotations;

namespace ConsultorioDb.Models;

public class Tratamiento
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Descripcion { get; set; } = string.Empty;

    [Range(0, 99999999)]
    public decimal Costo { get; set; }   // decimal para dinero (ODS 8)

    public int CitaId { get; set; }
    public virtual Cita Cita { get; set; } = null!;

    public int HistorialClinicoId { get; set; }
    public virtual HistorialClinico HistorialClinico { get; set; } = null!;

    // Opcional: la descripción y el costo se conservan aunque el catálogo cambie
    public int? TipoTratamientoId { get; set; }
    public virtual TipoTratamiento? TipoTratamiento { get; set; }
}
