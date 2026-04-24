using VeterinariaApi.Entidades;

namespace VeterinariaApi.Logica;

public interface IMedicamentoService
{
    Task<IEnumerable<Medicamento>> ObtenerTodos();
    Task<Medicamento?> ObtenerPorId(int id);
    Task<Medicamento> Crear(Medicamento m);
    Task<bool> Eliminar(int id);
}