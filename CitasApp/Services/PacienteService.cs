using BibliotecaClases.Entities;
using Microsoft.EntityFrameworkCore;
using BibliotecaClases.Data;

namespace CitasApp.Services;

public class PacienteService
{
    private readonly ApplicationDbContext _context;

    public PacienteService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Paciente>> GetPacientesAsync()
    {
        return await _context.Pacientes
            .Include(p => p.Citas)
            .OrderByDescending(p => p.FechaRegistro)
            .ToListAsync();
    }

    public async Task<Paciente?> GetPacienteByIdAsync(int id)
    {
        return await _context.Pacientes
            .Include(p => p.Citas)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Paciente> CreatePacienteAsync(Paciente paciente)
    {
        _context.Pacientes.Add(paciente);
        await _context.SaveChangesAsync();
        return paciente;
    }

    public async Task UpdatePacienteAsync(Paciente paciente)
    {
        _context.Entry(paciente).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeletePacienteAsync(int id)
    {
        var paciente = await _context.Pacientes.FindAsync(id);
        if (paciente != null)
        {
            _context.Pacientes.Remove(paciente);
            await _context.SaveChangesAsync();
        }
    }
}