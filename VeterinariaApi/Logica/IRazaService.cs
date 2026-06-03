using VeterinariaApi.Entidades;

namespace VeterinariaApi.Logica;

public interface IRazaService
{
    Task<IEnumerable<Raza>> ObtenerTodos();
    Task<Raza?> ObtenerPorId(int id);
    Task<Raza> Crear(Raza r);
    Task<bool> Eliminar(int id);

    Task<Raza?> Actualizar(int id, Raza r);

    // Consultas
    Task<IEnumerable<Raza>> BuscarPorNombre(string nombre);
    Task<IEnumerable<Animal>> ObtenerAnimalesPorRaza(int idRaza);
    Task<IEnumerable<TipoAnimal>> ObtenerTipoAnimalesPorRaza(int idRaza);
    Task<IEnumerable<Dueno>> ObtenerDuenosPorRaza(int idRaza);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorRaza(int idRaza);
    Task<IEnumerable<Raza>> ObtenerRazasPorTipoAnimal(int idTipoAnimal);
    Task<IEnumerable<Raza>> ObtenerRazasPorTipoAnimalNombre(string nombreTipoAnimal);
}