using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public interface ITratamientoRepository
{
    Task<IEnumerable<Tratamiento>> ObtenerTodos();

    Task<Tratamiento?> ObtenerPorId(int id);

    Task<Tratamiento> Crear(Tratamiento tratamiento);

    Task<Tratamiento?> Actualizar(int id, Tratamiento tratamiento);

    Task<bool> Eliminar(int id);
}