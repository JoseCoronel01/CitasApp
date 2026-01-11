using System.ComponentModel.DataAnnotations;

namespace BibliotecaClases.Entities;

public class EstadoCita
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(100)]
    public string Descripcion { get; set; } = string.Empty;

    public virtual ICollection<Cita> Citas { get; set; } = new List<Cita>();
}