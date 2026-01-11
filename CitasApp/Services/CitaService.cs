using BibliotecaClases.Data;
using BibliotecaClases.Entities;
using CitasApp.Components.Pages;
using Microsoft.EntityFrameworkCore;

namespace CitasApp.Services;

public class CitaService
{
    private readonly ApplicationDbContext _context;

    public CitaService(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Cita> GetCitasAsync(int ProfesionalId, int PacienteId)
    {
        return _context.Citas
            .Include(h => h.Profesional)
            .Include(h => h.Paciente)
            .Where(h => h.ProfesionalId == ProfesionalId && h.PacienteId == PacienteId && (h.EstadoId == 1 || h.EstadoId == 2))
            .OrderBy(h => h.Fecha)
            .ThenBy(h => h.HoraInicio)
            .ToList();
    }

    public void Create(Cita cita)
    {
        _context.Citas.Add(cita);
        _context.SaveChanges();
    }

    public void Update(Cita cita)
    {
        _context.Entry(cita).State = EntityState.Modified;
        _context.SaveChanges();
    }

    public List<Profesional> GetProfesionales()
    {
        return _context.Profesionales
            .Include(p => p.Especialidad)
            .OrderByDescending(p => p.FechaRegistro)
            .ToList();
    }

    public List<Paciente> GetPacientes()
    {
        return _context.Pacientes
            .Include(p => p.Citas)
            .OrderByDescending(p => p.FechaRegistro)
            .ToList();
    }
}