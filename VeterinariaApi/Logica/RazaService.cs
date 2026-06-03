using VeterinariaApi.Entidades;
using VeterinariaApi.Repositorios;

namespace VeterinariaApi.Logica;

public class RazaService : IRazaService
{
    private readonly IRazaRepository _repo;

    public RazaService(IRazaRepository repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<Raza>> ObtenerTodos()
    {
        return _repo.ObtenerTodos();
    }

    public Task<Raza?> ObtenerPorId(int id)
    {
        return _repo.ObtenerPorId(id);
    }

    public Task<Raza> Crear(Raza raza)
    {
        return _repo.Crear(raza);
    }

    public async Task<Raza?> Actualizar(int id, Raza raza)
    {
        raza.IdRaza = id;

        bool actualizado = await _repo.Actualizar(raza);

        if (!actualizado)
            return null;

        return raza;
    }

    public Task<bool> Eliminar(int id)
    {
        return _repo.Eliminar(id);
    }

    // CONSULTAS

    public Task<IEnumerable<Raza>> BuscarPorNombre(string nombre)
    {
        return _repo.BuscarPorNombre(nombre);
    }

    public Task<IEnumerable<Animal>> ObtenerAnimalesPorRaza(int idRaza)
    {
        return _repo.ObtenerAnimalesPorRaza(idRaza);
    }

    public Task<IEnumerable<TipoAnimal>> ObtenerTipoAnimalesPorRaza(int idRaza)
    {
        return _repo.ObtenerTipoAnimalesPorRaza(idRaza);
    }

    public Task<IEnumerable<Dueno>> ObtenerDuenosPorRaza(int idRaza)
    {
        return _repo.ObtenerDuenosPorRaza(idRaza);
    }

    public Task<IEnumerable<Atencion>> ObtenerAtencionesPorRaza(int idRaza)
    {
        return _repo.ObtenerAtencionesPorRaza(idRaza);
    }

    public Task<IEnumerable<Raza>> ObtenerRazasPorTipoAnimal(int idTipoAnimal)
    {
        return _repo.ObtenerRazasPorTipoAnimal(idTipoAnimal);
    }

    public Task<IEnumerable<Raza>> ObtenerRazasPorTipoAnimalNombre(string nombreTipoAnimal)
    {
        return _repo.ObtenerRazasPorTipoAnimalNombre(nombreTipoAnimal);
    }
}