using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public interface IRazaRepository
{
    Task<IEnumerable<Raza>> ObtenerTodos();
    Task<Raza?> ObtenerPorId(int id);
    Task<Raza> Crear(Raza r);
    Task<bool> Actualizar(Raza r);
    Task<bool> Eliminar(int id);

    Task<IEnumerable<Raza>> BuscarPorNombre(string nombre);
    Task<IEnumerable<Animal>> ObtenerAnimalesPorRaza(int razaId);
    Task<IEnumerable<TipoAnimal>> ObtenerTipoAnimalesPorRaza(int razaId);
    Task<IEnumerable<Dueno>> ObtenerDuenosPorRaza(int razaId);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorRaza(int razaId);
    Task<IEnumerable<Raza>> ObtenerRazasPorTipoAnimal(int tipoAnimalId);
    Task<IEnumerable<Raza>> ObtenerRazasPorTipoAnimalNombre(string nombre);
}