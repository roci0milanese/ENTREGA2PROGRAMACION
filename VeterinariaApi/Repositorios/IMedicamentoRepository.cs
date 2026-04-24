using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public interface IMedicamentoRepository
{
    Task<IEnumerable<Medicamento>> ObtenerTodos();
    Task<Medicamento?> ObtenerPorId(int id);
    Task<Medicamento> Crear(Medicamento m);
    Task<bool> Eliminar(int id);
}