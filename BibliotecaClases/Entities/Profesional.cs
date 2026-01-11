using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaClases.Entities;

public class Profesional
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(100)]
    public string Apellido { get; set; } = string.Empty;

    [StringLength(20)]
    public string Dni { get; set; } = string.Empty;

    [Column("especialidad_id")]
    public int EspecialidadId { get; set; }

    [StringLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [StringLength(100)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Column("fecha_registro")]
    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    [ForeignKey("EspecialidadId")]
    public virtual Especialidad Especialidad { get; set; } = null!;
    public virtual ICollection<Cita> Citas { get; set; } = new List<Cita>();
    public virtual ICollection<Horario> Horarios { get; set; } = new List<Horario>();
}