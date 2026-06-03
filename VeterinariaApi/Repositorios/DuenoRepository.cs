using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Datos;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public class DuenoRepository : IDuenoRepository
{
    private readonly AppDbContext _db;

    public DuenoRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Dueno>> ObtenerTodos()
    {
        return await _db.Duenos.ToListAsync();
    }

    public async Task<Dueno?> ObtenerPorId(int id)
    {
        return await _db.Duenos.FindAsync(id);
    }

    public async Task<Dueno> Crear(Dueno d)
    {
        _db.Duenos.Add(d);

        await _db.SaveChangesAsync();

        return d;
    }

    public async Task<bool> Eliminar(int id)
    {
        var dueno = await _db.Duenos.FindAsync(id);

        if (dueno is null)
            return false;

        _db.Duenos.Remove(dueno);

        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<Dueno?> Actualizar(int id, Dueno d)
    {
        var dueno = await _db.Duenos.FindAsync(id);

        if (dueno is null)
            return null;

        dueno.Nombre = d.Nombre;
        dueno.Apellido = d.Apellido;
        dueno.Telefono = d.Telefono;

        await _db.SaveChangesAsync();

        return dueno;
    }
    public async Task<IEnumerable<Dueno>> BuscarPorNombre(string nombre)
    {
        return await _db.Duenos
            .Where(d => d.Nombre.Contains(nombre))
            .ToListAsync();
    }
    public async Task<Dueno?> ObtenerPorNombre(string nombre)
    {
        return await _db.Duenos
            .FirstOrDefaultAsync(d => d.Nombre == nombre);
    }
    public async Task<IEnumerable<Animal>> ObtenerAnimalesPorDueno(int idDueno)
    {
        return await _db.Animales
            .Where(a => a.IdDueno == idDueno)
            .ToListAsync();
    }

    public async Task<IEnumerable<Atencion>> ObtenerAtencionesPorDueno(int idDueno)
    {
        return await _db.Atenciones
            .Where(at => at.Animal.IdDueno == idDueno)
            .ToListAsync();
    }
    public async Task<IEnumerable<Dueno>> ObtenerDuenosPorAnimal(int idAnimal)
    {
        return await _db.Duenos
            .Where(d => d.Animales.Any(a => a.IdAnimal == idAnimal))
            .ToListAsync();
    }

}