using BibliotecaClases.Data;
using BibliotecaClases.Entities;
using Microsoft.EntityFrameworkCore;

namespace CitasApp.Services;

public class EstadoCitaService
{
    private readonly ApplicationDbContext _context;

    public EstadoCitaService(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<EstadoCita> GetEstadosCita()
    {
        return _context.EstadosCita.OrderBy(e => e.Id).ToList();
    }
}