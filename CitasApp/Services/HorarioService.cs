using BibliotecaClases.Data;
using BibliotecaClases.Entities;
using Microsoft.EntityFrameworkCore;

namespace CitasApp.Services;

public class HorarioService
{
    private readonly ApplicationDbContext _context;

    public HorarioService(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Horario> GetHorarioByProfesionalAsync(int ProfesionalId)
    {
        return _context.Horarios
            .Include(h => h.Profesional)
            .Where(h => h.ProfesionalId == ProfesionalId)
            .OrderBy(h => h.Profesional.Nombre)
            .ThenBy(h => h.DiaSemana)
            .ThenBy(h => h.HoraInicio)
            .ToList();
    }

    public Horario CreateAsync(Horario horario)
    {
        _context.Horarios.Add(horario);
        _context.SaveChanges();
        return horario;
    }

    public void UpdateAsync(Horario horario)
    {
        _context.Entry(horario).State = EntityState.Modified;
        _context.SaveChanges();
    }

    public List<Profesional> GetProfesionales()
    {
        return _context.Profesionales
            .Include(p => p.Especialidad)
            .OrderByDescending(p => p.FechaRegistro)
            .ToList();
    }
}