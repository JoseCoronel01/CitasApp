using BibliotecaClases.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaClases.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Paciente> Pacientes { get; set; }
    public DbSet<Especialidad> Especialidades { get; set; }
    public DbSet<Profesional> Profesionales { get; set; }
    public DbSet<EstadoCita> EstadosCita { get; set; }
    public DbSet<Cita> Citas { get; set; }
    public DbSet<Horario> Horarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Paciente>(entity =>
        {
            entity.ToTable("pacientes");
            entity.HasIndex(e => e.Dni).IsUnique();
        });

        modelBuilder.Entity<Especialidad>(entity =>
        {
            entity.ToTable("especialidades");
            entity.HasIndex(e => e.Nombre).IsUnique();
        });

        modelBuilder.Entity<Profesional>(entity =>
        {
            entity.ToTable("profesionales");
            entity.HasIndex(e => e.Dni).IsUnique();
            
            entity.HasOne(d => d.Especialidad)
                .WithMany(p => p.Profesionales)
                .HasForeignKey(d => d.EspecialidadId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EstadoCita>(entity =>
        {
            entity.ToTable("estados_cita");
            entity.HasIndex(e => e.Nombre).IsUnique();
        });

        modelBuilder.Entity<Cita>(entity =>
        {
            entity.ToTable("citas");
            
            entity.HasIndex(e => new { e.ProfesionalId, e.Fecha, e.HoraInicio })
                .IsUnique();

            entity.HasOne(d => d.Paciente)
                .WithMany(p => p.Citas)
                .HasForeignKey(d => d.PacienteId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Profesional)
                .WithMany(p => p.Citas)
                .HasForeignKey(d => d.ProfesionalId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Estado)
                .WithMany(p => p.Citas)
                .HasForeignKey(d => d.EstadoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Horario>(entity =>
        {
            entity.ToTable("horarios");
            
            entity.HasIndex(e => new { e.ProfesionalId, e.DiaSemana, e.HoraInicio })
                .IsUnique();

            entity.HasOne(d => d.Profesional)
                .WithMany(p => p.Horarios)
                .HasForeignKey(d => d.ProfesionalId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}