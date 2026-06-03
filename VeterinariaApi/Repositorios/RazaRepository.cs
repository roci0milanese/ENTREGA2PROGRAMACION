using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Datos;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public class RazaRepository : IRazaRepository
{
    private readonly AppDbContext _context;

    public RazaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Raza>> ObtenerTodos()
    {
        return await _context.Razas.ToListAsync();
    }

    public async Task<Raza?> ObtenerPorId(int id)
    {
        return await _context.Razas
            .FirstOrDefaultAsync(r => r.IdRaza == id);
    }

    public async Task<Raza> Crear(Raza r)
    {
        _context.Razas.Add(r);
        await _context.SaveChangesAsync();
        return r;
    }

    public async Task<bool> Actualizar(Raza r)
    {
        var razaExistente = await _context.Razas
            .FirstOrDefaultAsync(x => x.IdRaza == r.IdRaza);

        if (razaExistente == null)
            return false;

        razaExistente.Nombre = r.Nombre;
        razaExistente.Descripcion = r.Descripcion;
        razaExistente.IdTipoAnimal = r.IdTipoAnimal;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Eliminar(int id)
    {
        var raza = await _context.Razas
            .FirstOrDefaultAsync(r => r.IdRaza == id);

        if (raza == null)
            return false;

        _context.Razas.Remove(raza);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<Raza>> BuscarPorNombre(string nombre)
    {
        return await _context.Razas
            .Where(r => r.Nombre.Contains(nombre))
            .ToListAsync();
    }

    public async Task<IEnumerable<Animal>> ObtenerAnimalesPorRaza(int razaId)
    {
        return await _context.Animales
            .Where(a => a.IdRaza == razaId)
            .ToListAsync();
    }

    public async Task<IEnumerable<TipoAnimal>> ObtenerTipoAnimalesPorRaza(int razaId)
    {
        return await _context.Razas
            .Where(r => r.IdRaza == razaId)
            .Select(r => r.TipoAnimal)
            .ToListAsync();
    }

    public async Task<IEnumerable<Dueno>> ObtenerDuenosPorRaza(int razaId)
    {
        return await _context.Animales
            .Where(a => a.IdRaza == razaId)
            .Select(a => a.Dueno)
            .Distinct()
            .ToListAsync();
    }

    public async Task<IEnumerable<Atencion>> ObtenerAtencionesPorRaza(int razaId)
    {
        return await _context.Atenciones
            .Where(a => a.Animal.IdRaza == razaId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Raza>> ObtenerRazasPorTipoAnimal(int tipoAnimalId)
    {
        return await _context.Razas
            .Where(r => r.IdTipoAnimal == tipoAnimalId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Raza>> ObtenerRazasPorTipoAnimalNombre(string nombre)
    {
        return await _context.Razas
            .Where(r => r.TipoAnimal.Nombre.Contains(nombre))
            .ToListAsync();
    }
}