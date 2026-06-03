using VeterinariaApi.Entidades;
using VeterinariaApi.Repositorios;
namespace VeterinariaApi.Logica;
public class AtencionService : IAtencionService
{
    private readonly IAtencionRepository _atencionRepository;

    public AtencionService(IAtencionRepository atencionRepository)
    {
        _atencionRepository = atencionRepository;
    }

    public Task<Atencion> Crear(Atencion a)
    {
        return _atencionRepository.Crear(a);
    }

    public Task<bool> Eliminar(int id)
    {
        return _atencionRepository.Eliminar(id);
    }

    public Task<IEnumerable<Atencion>> ObtenerTodos()
    {
        return _atencionRepository.ObtenerTodos();
    }

    public Task<Atencion?> ObtenerPorId(int id)
    {
        return _atencionRepository.ObtenerPorId(id);
    }

    public Task<Atencion?> Actualizar(int id, Atencion a)
    {
        return _atencionRepository.Actualizar(id, a);
    }
    public Task<IEnumerable<Atencion>> BuscarPorNombre(string nombre)
 {
        return _atencionRepository.BuscarPorNombre(nombre);
    }
    public Task<IEnumerable<Atencion>> ObtenerAtencionesPorAnimal(int idAnimal)
   {
    return _atencionRepository.ObtenerAtencionesPorAnimal(idAnimal);
   }

    public Task<IEnumerable<Atencion>> ObtenerAtencionesPorMedicamento(int idMedicamento)
   {
    return _atencionRepository.ObtenerAtencionesPorMedicamento(idMedicamento);
   }
}