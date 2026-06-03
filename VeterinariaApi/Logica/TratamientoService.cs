using VeterinariaApi.Entidades;
using VeterinariaApi.Repositorios;

namespace VeterinariaApi.Logica;

public class TratamientoService : ITratamientoService
{
    private readonly ITratamientoRepository _repository;

    public TratamientoService(ITratamientoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Tratamiento>> ObtenerTodos()
    {
        return await _repository.ObtenerTodos();
    }

    public async Task<Tratamiento?> ObtenerPorId(int id)
    {
        return await _repository.ObtenerPorId(id);
    }

    public async Task<Tratamiento> Crear(Tratamiento tratamiento)
    {
        return await _repository.Crear(tratamiento);
    }

    public async Task<Tratamiento?> Actualizar(int id, Tratamiento tratamiento)
    {
        return await _repository.Actualizar(id, tratamiento);
    }

    public async Task<bool> Eliminar(int id)
    {
        return await _repository.Eliminar(id);
    }
}