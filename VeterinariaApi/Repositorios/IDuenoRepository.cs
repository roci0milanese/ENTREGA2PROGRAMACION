using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public interface IDuenoRepository
{
    Task<IEnumerable<Dueno>> ObtenerTodos();

    Task<Dueno?> ObtenerPorId(int id);

    Task<Dueno> Crear(Dueno d);

    Task<bool> Eliminar(int id);

    Task<Dueno?> Actualizar(int id, Dueno d);
    
    Task<IEnumerable<Dueno>> BuscarPorNombre(string nombre);
    Task<Dueno?> ObtenerPorNombre(string nombre);
    Task<IEnumerable<Animal>> ObtenerAnimalesPorDueno(int idDueno);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorDueno(int idDueno);
    Task<IEnumerable<Dueno>> ObtenerDuenosPorAnimal(int idAnimal);
}