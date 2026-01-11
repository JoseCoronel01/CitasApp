using BibliotecaClases.Data;
using BibliotecaClases.Entities;
using Microsoft.EntityFrameworkCore;

namespace CitasApp.Services;

public class EspecialidadService
{
    private readonly ApplicationDbContext _context;

    public EspecialidadService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Especialidad>> GetEspecialidadesAsync()
    {
        return await _context.Especialidades.OrderBy(e => e.Nombre).ToListAsync();
    }
}