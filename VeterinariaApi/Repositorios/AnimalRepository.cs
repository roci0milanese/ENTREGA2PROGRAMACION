using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Datos;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public class AnimalRepository : IAnimalRepository
{
    private readonly AppDbContext _db;

    public AnimalRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Animal>> ObtenerTodos()
    {
        return await _db.Animales.ToListAsync();
    }

    public async Task<Animal?> ObtenerPorId(int id)
    {
        return await _db.Animales.FindAsync(id);
    }

    public async Task<Animal> Crear(Animal a)
    {
        _db.Animales.Add(a);

        await _db.SaveChangesAsync();

        return a;
    }

    public async Task<bool> Eliminar(int id)
    {
        var animal = await _db.Animales.FindAsync(id);

        if (animal is null)
            return false;

        _db.Animales.Remove(animal);

        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<Animal?> Actualizar(int id, Animal a)
    {
        var animal = await _db.Animales.FindAsync(id);

        if (animal is null)
            return null;

        animal.Nombre = a.Nombre;
        animal.Edad = a.Edad;
        animal.IdDueno = a.IdDueno;
        animal.IdTipoAnimal = a.IdTipoAnimal;
        animal.IdRaza = a.IdRaza;

        await _db.SaveChangesAsync();

        return animal;
    }
    public async Task<IEnumerable<Animal>> BuscarPorNombre(string nombre)
    {
        return await _db.Animales
            .Where(a => a.Nombre.Contains(nombre))
            .ToListAsync();
    }
    public async Task<IEnumerable<Atencion>> ObtenerAtencionesPorAnimal(int idAnimal)
    {
        return await _db.Atenciones
            .Where(at => at.IdAnimal == idAnimal)
            .ToListAsync();
    }
    public async Task<IEnumerable<Dueno>> ObtenerDuenosPorAnimal(int idAnimal)
    {
        var animal = await _db.Animales.FindAsync(idAnimal);

        if (animal is null)
            return Enumerable.Empty<Dueno>();

        return await _db.Duenos
            .Where(d => d.IdDueno == animal.IdDueno)
            .ToListAsync();
    }
    public async Task<IEnumerable<TipoAnimal>> ObtenerTipoAnimalesPorAnimal(int idAnimal)
    {
        var animal = await _db.Animales.FindAsync(idAnimal);
        if (animal is null)
            return Enumerable.Empty<TipoAnimal>();

        var tipoAnimal = await _db.TiposAnimales.FindAsync(animal.IdTipoAnimal);

        if (tipoAnimal is null)
            return Enumerable.Empty<TipoAnimal>();

        return new List<TipoAnimal> { tipoAnimal };
    }
       
        
    
}