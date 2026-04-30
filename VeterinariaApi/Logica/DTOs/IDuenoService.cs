using VeterinariaApi.Entidades;

namespace VeterinariaApi.Logica;
public interface IDuenoService
{
    Task<IEnumerable<Dueno>> ObtenerTodos();
    Task<Dueno?> ObtenerPorId(int id);
    Task<Dueno> Crear(Dueno d);
    Task<bool> Eliminar(int id);
    Task<Dueno?> Actualizar(int id, Dueno d);
    Task<IEnumerable<Animal>> ObtenerAnimalesPorDueno(int idDueno);
}