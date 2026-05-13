using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Datos;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public class MedicamentoRepository : IMedicamentoRepository
{
    private readonly AppDbContext _db;

    public MedicamentoRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Medicamento>> ObtenerTodos()
    {
        return await _db.Medicamentos.ToListAsync();
    }

    public async Task<Medicamento?> ObtenerPorId(int id)
    {
        return await _db.Medicamentos.FindAsync(id);
    }

    public async Task<Medicamento> Crear(Medicamento m)
    {
        _db.Medicamentos.Add(m);
        await _db.SaveChangesAsync();
        return m;
    }
    public async Task<Medicamento?> Actualizar(int id, Medicamento m)
    {
        var existente = await _db.Medicamentos.FindAsync(id);
        if (existente == null) return null;

        existente.Nombre = m.Nombre;
        existente.Descripcion = m.Descripcion;
        existente.Precio = m.Precio;

        await _db.SaveChangesAsync();
        return existente;
    }
    public async Task<IEnumerable<Medicamento>> BuscarPorNombre(string nombre)
    {
        return await _db.Medicamentos
            .Where(m => m.Nombre.Contains(nombre))
            .ToListAsync();
    }

    public async Task<IEnumerable<Atencion>> ObtenerAtencionesPorAnimal(int idAnimal)
    {
        return await _db.Atenciones
            .Include(a => a.Medicamento)
            .Where(a => a.Animal.IdAnimal == idAnimal)
            .ToListAsync();
    }
  
    public async Task<IEnumerable<Atencion>> ObtenerAtencionesPorMedicamento(int idMedicamento)
        {
            return await _db.Atenciones
                .Include(a => a.Animal)
                .Where(a => a.Medicamento.IdMedicamento == idMedicamento)
                .ToListAsync();
        }
  
    public async Task<bool> Eliminar(int id)
    {
        var m = await _db.Medicamentos.FindAsync(id);
        if (m == null) return false;

        _db.Medicamentos.Remove(m);
        await _db.SaveChangesAsync();
        return true;
    }
}