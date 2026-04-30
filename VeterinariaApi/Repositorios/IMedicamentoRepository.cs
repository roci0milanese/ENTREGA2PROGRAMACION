using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public interface IMedicamentoRepository
{
    Task<IEnumerable<Medicamento>> ObtenerTodos();
    Task<Medicamento?> ObtenerPorId(int id);
    Task<Medicamento> Crear(Medicamento m);
    Task<bool> Eliminar(int id);
    Task<Medicamento?> Actualizar(int id, Medicamento m);
    Task<IEnumerable<Medicamento>> BuscarPorNombre(string nombre);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorAnimal(int idAnimal);
    Task<IEnumerable<Atencion>> ObtenerAtencionesPorMedicamento(int idMedicamento);
}
   