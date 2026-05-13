using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Datos;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public class TratamientoRepository : ITratamientoRepository
{
    private readonly AppDbContext _context;

    public TratamientoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Tratamiento>> ObtenerTodos()
    {
        return await _context.Tratamientos
            .Include(t => t.Animal)
            .Include(t => t.Medicamento)
            .ToListAsync();
    }

    public async Task<Tratamiento?> ObtenerPorId(int id)
    {
        return await _context.Tratamientos
            .Include(t => t.Animal)
            .Include(t => t.Medicamento)
            .FirstOrDefaultAsync(t => t.IdTratamiento == id);
    }

    public async Task<Tratamiento> Crear(Tratamiento tratamiento)
    {
        _context.Tratamientos.Add(tratamiento);
        await _context.SaveChangesAsync();

        return tratamiento;
    }

    public async Task<Tratamiento?> Actualizar(int id, Tratamiento tratamiento)
    {
        var existente = await _context.Tratamientos.FindAsync(id);

        if (existente is null)
            return null;

        existente.Descripcion = tratamiento.Descripcion;
        existente.IdAnimal = tratamiento.IdAnimal;
        existente.IdMedicamento = tratamiento.IdMedicamento;
        existente.Fecha = tratamiento.Fecha;

        await _context.SaveChangesAsync();

        return existente;
    }

    public async Task<bool> Eliminar(int id)
    {
        var tratamiento = await _context.Tratamientos.FindAsync(id);

        if (tratamiento is null)
            return false;

        _context.Tratamientos.Remove(tratamiento);

        await _context.SaveChangesAsync();

        return true;
    }
}