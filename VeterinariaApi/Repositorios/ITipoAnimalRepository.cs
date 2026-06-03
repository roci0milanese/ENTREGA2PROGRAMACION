using VeterinariaApi.Entidades;

namespace VeterinariaApi.Logica;

public interface ITipoAnimalRepository
{
    Task<IEnumerable<TipoAnimal>> ObtenerTodos();
    Task<TipoAnimal?> ObtenerPorId(int id);
    Task<TipoAnimal> Crear(TipoAnimal t);
    Task<bool> Eliminar(int id);
    Task<TipoAnimal?> Actualizar(int id, TipoAnimal t);

    // Consultas
    Task<IEnumerable<TipoAnimal>> BuscarPorNombre(string nombre);
    Task<IEnumerable<Animal>> ObtenerAnimalesPorTipoAnimal(int idTipoAnimal);
}