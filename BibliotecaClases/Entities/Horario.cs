using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaClases.Entities;

public class Horario
{
    [Key]
    public int Id { get; set; }

    [Column("profesional_id")]
    public int ProfesionalId { get; set; }

    [Column("dia_semana")]
    public int DiaSemana { get; set; }

    [Column("hora_inicio")]
    public TimeSpan HoraInicio { get; set; }

    [Column("hora_fin")]
    public TimeSpan HoraFin { get; set; }

    [Column("estatus")]
    public byte Estatus { get; set; }

    [ForeignKey("ProfesionalId")]
    public virtual Profesional Profesional { get; set; } = null!;
}