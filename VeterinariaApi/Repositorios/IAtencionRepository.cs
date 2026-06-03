using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public interface IAtencionRepository
{
    Task<IEnumerable<Atencion>> ObtenerTodos();
    Task<Atencion?> ObtenerPorId(int id);
    Task<Atencion> Crear(Atencion a);
    Task<bool> Eliminar(int id);
    Task<Atencion?> Actualizar(int id, Atencion a);

    // Consultas
    Task<IEnumerable<Atencion>> BuscarPorNombre(string nombre);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorAnimal(int idAnimal);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorMedicamento(int idMedicamento);
}