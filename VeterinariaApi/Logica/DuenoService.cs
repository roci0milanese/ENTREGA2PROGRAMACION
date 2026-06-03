using VeterinariaApi.Entidades;
using VeterinariaApi.Repositorios;

namespace VeterinariaApi.Logica;

public class DuenoService : IDuenoService
{
    private readonly IDuenoRepository _repo;

    public DuenoService(IDuenoRepository repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<Dueno>> ObtenerTodos()
        => _repo.ObtenerTodos();

    public Task<Dueno?> ObtenerPorId(int id)
        => _repo.ObtenerPorId(id);

    public Task<Dueno?> ObtenerPorNombre(string nombre)
        => _repo.ObtenerPorNombre(nombre);

    public Task<IEnumerable<Dueno>> BuscarPorNombre(string nombre)
        => _repo.BuscarPorNombre(nombre);

    public Task<Dueno> Crear(Dueno d)
        => _repo.Crear(d);

    public Task<bool> Eliminar(int id)
        => _repo.Eliminar(id);

    public Task<Dueno?> Actualizar(int id, Dueno d)
        => _repo.Actualizar(id, d);

    public Task<IEnumerable<Animal>> ObtenerAnimalesPorDueno(int idDueno)
        => _repo.ObtenerAnimalesPorDueno(idDueno);

    public Task<IEnumerable<Atencion>> ObtenerAtencionesPorDueno(int idDueno)
        => _repo.ObtenerAtencionesPorDueno(idDueno);

    public Task<IEnumerable<Dueno>> ObtenerDuenosPorAnimal(int idAnimal)
        => _repo.ObtenerDuenosPorAnimal(idAnimal);
}