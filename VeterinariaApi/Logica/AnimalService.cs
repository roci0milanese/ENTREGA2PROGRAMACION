using VeterinariaApi.Entidades;
using VeterinariaApi.Repositorios;

namespace VeterinariaApi.Logica;

public class AnimalService : IAnimalService
{
    private readonly IAnimalRepository _repo;

    public AnimalService(IAnimalRepository repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<Animal>> ObtenerTodos()
        => _repo.ObtenerTodos();

    public Task<Animal?> ObtenerPorId(int id)
        => _repo.ObtenerPorId(id);

    public Task<Animal> Crear(Animal a)
        => _repo.Crear(a);

    public Task<bool> Eliminar(int id)
        => _repo.Eliminar(id);

    public Task<Animal?> Actualizar(int id, Animal a)
        => _repo.Actualizar(id, a);

    public Task<IEnumerable<Animal>> BuscarPorNombre(string nombre)
        => _repo.BuscarPorNombre(nombre);

    public Task<IEnumerable<Atencion>> ObtenerAtencionesPorAnimal(int idAnimal)
        => _repo.ObtenerAtencionesPorAnimal(idAnimal);

    public Task<IEnumerable<Dueno>> ObtenerDuenosPorAnimal(int idAnimal)
        => _repo.ObtenerDuenosPorAnimal(idAnimal);

    public Task<IEnumerable<TipoAnimal>> ObtenerTipoAnimalesPorAnimal(int idAnimal)
        => _repo.ObtenerTipoAnimalesPorAnimal(idAnimal);
}