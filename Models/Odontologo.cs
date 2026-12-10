using System.ComponentModel.DataAnnotations;

namespace ConsultorioDb.Models;

public class Odontologo // Entidad Padre de horarios y citas
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Apellido { get; set; } = string.Empty;

    [Required, StringLength(120), EmailAddress]
    public string Email { get; set; } = string.Empty;

    public Especialidad Especialidad { get; set; }

    public bool Activo { get; set; } = true;

    // Cuenta de acceso (opcional, única)
    public int? UsuarioId { get; set; }
    public virtual Usuario? Usuario { get; set; }

    // Propiedades de navegación: un odontólogo tiene muchos horarios y muchas citas
    public virtual ICollection<HorarioAtencion> Horarios { get; set; } = new HashSet<HorarioAtencion>();
    public virtual ICollection<Cita> Citas { get; set; } = new HashSet<Cita>();
}
