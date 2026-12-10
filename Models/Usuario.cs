using System.ComponentModel.DataAnnotations;

namespace ConsultorioDb.Models;

// Cuenta de acceso al sistema (control de acceso por roles)
public class Usuario
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(120), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(255)]
    public string PasswordHash { get; set; } = string.Empty;   // nunca la contraseña en texto plano

    public RolUsuario Rol { get; set; } = RolUsuario.Recepcionista;

    public bool Activo { get; set; } = true;

    // Solo para el rol Odontologo: su ficha profesional (0..1)
    public virtual Odontologo? Odontologo { get; set; }
}
