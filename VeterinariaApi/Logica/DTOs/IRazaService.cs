using VeterinariaApi.Entidades;

namespace VeterinariaApi.Logica;
public interface IRazaService
{
    Task<IEnumerable<Raza>> ObtenerTodos();
    Task<Raza?> ObtenerPorId(int id);
    Task<Raza> Crear(Raza r);
    Task<bool> Eliminar(int id);
    Task<Raza?> Actualizar(int id, Raza r);
    Task<IEnumerable<Raza>> BuscarPorNombre(string nombre);
    Task<IEnumerable<Animal>> ObtenerAnimalesPorRaza(int idRaza);
}   