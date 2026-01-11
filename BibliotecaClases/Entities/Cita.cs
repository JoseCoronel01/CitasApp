using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaClases.Entities;

public class Cita
{
    [Key]
    public int Id { get; set; }

    [Column("paciente_id")]
    public int PacienteId { get; set; }

    [Column("profesional_id")]
    public int ProfesionalId { get; set; }

    public DateTime Fecha { get; set; }

    [Column("hora_inicio")]
    public TimeSpan HoraInicio { get; set; }

    [Column("hora_fin")]
    public TimeSpan HoraFin { get; set; }

    [Column("estado_id")]
    public int EstadoId { get; set; }

    [StringLength(255)]
    public string Motivo { get; set; } = string.Empty;

    [StringLength(255)]
    public string Observaciones { get; set; } = string.Empty;

    [Column("fecha_registro")]
    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    [ForeignKey("PacienteId")]
    public virtual Paciente Paciente { get; set; } = null!;

    [ForeignKey("ProfesionalId")]
    public virtual Profesional Profesional { get; set; } = null!;

    [ForeignKey("EstadoId")]
    public virtual EstadoCita Estado { get; set; } = null!;
}