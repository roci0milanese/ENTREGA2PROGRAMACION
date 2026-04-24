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

    public async Task<bool> Eliminar(int id)
    {
        var m = await _db.Medicamentos.FindAsync(id);
        if (m == null) return false;

        _db.Medicamentos.Remove(m);
        await _db.SaveChangesAsync();
        return true;
    }
}