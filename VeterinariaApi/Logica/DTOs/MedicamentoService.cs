using VeterinariaApi.Entidades;
using VeterinariaApi.Repositorios;

namespace VeterinariaApi.Logica;

public class MedicamentoService : IMedicamentoService
{
    private readonly IMedicamentoRepository _repo;

    public MedicamentoService(IMedicamentoRepository repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<Medicamento>> ObtenerTodos()
        => _repo.ObtenerTodos();

    public Task<Medicamento?> ObtenerPorId(int id)
        => _repo.ObtenerPorId(id);

    public Task<Medicamento> Crear(Medicamento m)
        => _repo.Crear(m);

    public Task<bool> Eliminar(int id)
        => _repo.Eliminar(id);
}