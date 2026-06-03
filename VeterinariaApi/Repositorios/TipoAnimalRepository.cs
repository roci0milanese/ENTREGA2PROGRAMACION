using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Datos;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Logica;

public class TipoAnimalRepository : ITipoAnimalRepository
{
    private readonly AppDbContext _context;

    public TipoAnimalRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TipoAnimal>> ObtenerTodos()
    {
        return await _context.TiposAnimales.ToListAsync();
    }

    public async Task<TipoAnimal?> ObtenerPorId(int id)
    {
        return await _context.TiposAnimales
            .FirstOrDefaultAsync(t => t.IdTipoAnimal == id);
    }

    public async Task<TipoAnimal> Crear(TipoAnimal t)
    {
        _context.TiposAnimales.Add(t);
        await _context.SaveChangesAsync();
        return t;
    }

    public async Task<bool> Eliminar(int id)
    {
        var tipo = await _context.TiposAnimales
            .FirstOrDefaultAsync(t => t.IdTipoAnimal == id);

        if (tipo == null)
            return false;

        _context.TiposAnimales.Remove(tipo);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<TipoAnimal?> Actualizar(int id, TipoAnimal t)
    {
        var tipoExistente = await _context.TiposAnimales
            .FirstOrDefaultAsync(x => x.IdTipoAnimal == id);

        if (tipoExistente == null)
            return null;

        tipoExistente.Nombre = t.Nombre;

        await _context.SaveChangesAsync();

        return tipoExistente;
    }

    public async Task<IEnumerable<TipoAnimal>> BuscarPorNombre(string nombre)
    {
        return await _context.TiposAnimales
            .Where(t => t.Nombre.Contains(nombre))
            .ToListAsync();
    }

    public async Task<IEnumerable<Animal>> ObtenerAnimalesPorTipoAnimal(int idTipoAnimal)
    {
        return await _context.Animales
            .Where(a => a.IdTipoAnimal == idTipoAnimal)
            .ToListAsync();
    }
}