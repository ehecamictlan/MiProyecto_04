using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiProyecto_04.Models;

[Table("Im253e04usuario")]
public partial class Im253e04usuario
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public string Nombre { get; set; } = null!;

    public string? Direccion { get; set; }
    public string? Telefono { get; set; }

    [EmailAddress]
    public string? Correo { get; set; }
}
