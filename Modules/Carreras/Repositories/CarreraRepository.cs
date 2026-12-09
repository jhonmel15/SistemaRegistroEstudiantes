using Microsoft.EntityFrameworkCore;
using SistemaRegistroEstudiantes.Data;
using SistemaRegistroEstudiantes.Modules.Carreras.Entities;

namespace SistemaRegistroEstudiantes.Modules.Carreras.Repositories;

public class CarreraRepository
{
    private readonly AppDbContext _context;

    public CarreraRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Carrera>> ObtenerTodas()
    {
        return await _context.Carreras
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Carrera?> ObtenerPorUuid(Guid uuid)
    {
        return await _context.Carreras
            .FirstOrDefaultAsync(c => c.Uuid == uuid);
    }

    public async Task<Carrera?> ObtenerPorCodigo(string codigo)
    {
        return await _context.Carreras
            .FirstOrDefaultAsync(c => c.Codigo == codigo);
    }

    public async Task<bool> TieneEstudiantes(int carreraId)
    {
        return await _context.Estudiantes
            .AnyAsync(e => e.CarreraId == carreraId);
    }

    public async Task Crear(Carrera carrera)
    {
        await _context.Carreras.AddAsync(carrera);
        await _context.SaveChangesAsync();
    }

    public async Task Eliminar(Carrera carrera)
    {
        _context.Carreras.Remove(carrera);
        await _context.SaveChangesAsync();
    }
}