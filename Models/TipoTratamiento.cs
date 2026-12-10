using System.ComponentModel.DataAnnotations;

namespace ConsultorioDb.Models;

// Catálogo maestro de tratamientos con su precio de referencia
public class TipoTratamiento
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    public Especialidad? Especialidad { get; set; }   // null = tratamiento general

    [Range(0, 99999999)]
    public decimal CostoReferencial { get; set; }      // decimal para dinero (ODS 8)

    public bool Activo { get; set; } = true;

    public virtual ICollection<Tratamiento> Tratamientos { get; set; } = new HashSet<Tratamiento>();
}
