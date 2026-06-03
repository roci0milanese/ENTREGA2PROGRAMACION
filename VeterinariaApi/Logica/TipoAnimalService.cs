using VeterinariaApi.Entidades;
namespace VeterinariaApi.Logica;
public class TipoAnimalService : ITipoAnimalService
{
    private readonly ITipoAnimalRepository _tipoAnimalRepository;
    public TipoAnimalService(ITipoAnimalRepository tipoAnimalRepository)
    {
        _tipoAnimalRepository = tipoAnimalRepository;
    }

    public async Task<TipoAnimal> Crear(TipoAnimal t)
    {
        return await _tipoAnimalRepository.Crear(t);
    }

    public async Task<bool> Eliminar(int id)
    {
        return await _tipoAnimalRepository.Eliminar(id);
    }

    public async Task<IEnumerable<TipoAnimal>> ObtenerTodos()
    {
        return await _tipoAnimalRepository.ObtenerTodos();
    }

    public async Task<TipoAnimal?> ObtenerPorId(int id)
    {
        return await _tipoAnimalRepository.ObtenerPorId(id);
    }

    public async Task<IEnumerable<TipoAnimal>> BuscarPorNombre(string nombre)
    {
        var tiposAnimales = await _tipoAnimalRepository.ObtenerTodos();
        return tiposAnimales.Where(t => t.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<TipoAnimal?> Actualizar(int id, TipoAnimal t)
    {
        var tipoExistente = await _tipoAnimalRepository.ObtenerPorId(id);
        if (tipoExistente == null) return null;

        tipoExistente.Nombre = t.Nombre;
        return await _tipoAnimalRepository.Actualizar(id, tipoExistente);
    }

    public async Task<IEnumerable<Animal>> ObtenerAnimalesPorTipoAnimal(int idTipoAnimal)
    {
        var tipo = await _tipoAnimalRepository.ObtenerPorId(idTipoAnimal);
        return tipo?.Animales ?? new List<Animal>();
    }
}