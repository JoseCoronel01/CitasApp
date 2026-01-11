using BibliotecaClases.Data;
using BibliotecaClases.Entities;
using Microsoft.EntityFrameworkCore;

namespace CitasApp.Services;

public class ProfesionalService
{
    private readonly ApplicationDbContext _context;

    public ProfesionalService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Profesional>> GetLastProfesionalesAsync()
    {
        return await _context.Profesionales
            .Include(p => p.Especialidad)
            .OrderByDescending(p => p.FechaRegistro)
            .ToListAsync();
    }

    public async Task<Profesional?> GetProfesionalByIdAsync(int id)
    {
        return await _context.Profesionales
            .Include(p => p.Especialidad)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Profesional> CreateProfesionalAsync(Profesional profesional)
    {
        _context.Profesionales.Add(profesional);
        await _context.SaveChangesAsync();
        return profesional;
    }

    public async Task UpdateProfesionalAsync(Profesional profesional)
    {
        _context.Entry(profesional).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteProfesionalAsync(int id)
    {
        var profesional = await _context.Profesionales.FindAsync(id);
        if (profesional != null)
        {
            _context.Profesionales.Remove(profesional);
            await _context.SaveChangesAsync();
        }
    }
}