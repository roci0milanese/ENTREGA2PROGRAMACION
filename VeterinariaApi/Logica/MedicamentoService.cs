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
    public Task<IEnumerable<Medicamento>> BuscarPorNombre(string nombre)
        => _repo.BuscarPorNombre(nombre);
    public Task<IEnumerable<Atencion>> ObtenerAtencionesPorAnimal(int idAnimal)
        => _repo.ObtenerAtencionesPorAnimal(idAnimal);
    public Task<IEnumerable<Atencion>> ObtenerAtencionesPorMedicamento(int idMedicamento)
        => _repo.ObtenerAtencionesPorMedicamento(idMedicamento);
    public Task<Medicamento?> Actualizar(int id, Medicamento m)
        => _repo.Actualizar(id, m);
   

    public Task<Medicamento?> ObtenerPorId(int id)
        => _repo.ObtenerPorId(id);

    public Task<Medicamento> Crear(Medicamento m)
        => _repo.Crear(m);

    public Task<bool> Eliminar(int id)
        => _repo.Eliminar(id);
}