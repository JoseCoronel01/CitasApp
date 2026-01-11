using System.ComponentModel.DataAnnotations;

namespace BibliotecaClases.Entities;

public class Especialidad
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(100)]
    public string Descripcion { get; set; } = string.Empty;

    public virtual ICollection<Profesional> Profesionales { get; set; } = new List<Profesional>();
}