using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public interface IAnimalRepository
{
    Task<IEnumerable<Animal>> ObtenerTodos();

    Task<Animal?> ObtenerPorId(int id);

    Task<Animal> Crear(Animal a);

    Task<bool> Eliminar(int id);

    Task<Animal?> Actualizar(int id, Animal a);
    Task<IEnumerable<Animal>> BuscarPorNombre(string nombre);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorAnimal(int idAnimal);
    Task<IEnumerable<Dueno>> ObtenerDuenosPorAnimal(int idAnimal);
    Task<IEnumerable<TipoAnimal>> ObtenerTipoAnimalesPorAnimal(int idAnimal);
}