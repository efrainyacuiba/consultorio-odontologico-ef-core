using System.ComponentModel.DataAnnotations;

namespace ConsultorioDb.Models;

public class Paciente
{
    public int Id { get; set; }

    [Required, StringLength(20)]
    public string Ci { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Apellido { get; set; } = string.Empty;

    public DateOnly FechaNacimiento { get; set; }

    [StringLength(20)]
    public string? Telefono { get; set; }

    [StringLength(120), EmailAddress]
    public string? Email { get; set; }

    [StringLength(150)]
    public string? Direccion { get; set; }

    // Un paciente tiene un historial (1:1), muchas citas y muchos pagos
    public virtual HistorialClinico? Historial { get; set; }
    public virtual ICollection<Cita> Citas { get; set; } = new HashSet<Cita>();
    public virtual ICollection<Pago> Pagos { get; set; } = new HashSet<Pago>();
}
