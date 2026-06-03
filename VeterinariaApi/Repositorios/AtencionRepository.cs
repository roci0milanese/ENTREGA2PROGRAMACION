using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Datos;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Repositorios;

public class AtencionRepository : IAtencionRepository
{
    private readonly AppDbContext _context;

    public AtencionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Atencion>> ObtenerTodos()
    {
        return await _context.Atenciones.ToListAsync();
    }

    public async Task<Atencion?> ObtenerPorId(int id)
    {
        return await _context.Atenciones
            .FirstOrDefaultAsync(a => a.IdAtencion == id);
    }

    public async Task<Atencion> Crear(Atencion a)
    {
        _context.Atenciones.Add(a);
        await _context.SaveChangesAsync();
        return a;
    }

    public async Task<bool> Eliminar(int id)
    {
        var atencion = await _context.Atenciones
            .FirstOrDefaultAsync(a => a.IdAtencion == id);

        if (atencion == null)
            return false;

        _context.Atenciones.Remove(atencion);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<Atencion?> Actualizar(int id, Atencion a)
    {
        var atencionExistente = await _context.Atenciones
            .FirstOrDefaultAsync(x => x.IdAtencion == id);

        if (atencionExistente == null)
            return null;

        atencionExistente.IdAnimal = a.IdAnimal;
        atencionExistente.IdMedicamento = a.IdMedicamento;
        atencionExistente.Fecha = a.Fecha;
        atencionExistente.Diagnostico = a.Diagnostico;
        atencionExistente.Tratamiento = a.Tratamiento;

        await _context.SaveChangesAsync();

        return atencionExistente;
    }
    public async Task<IEnumerable<Atencion>> BuscarPorNombre(string nombre)
{
    return await _context.Atenciones
        .Where(a => a.Diagnostico.Contains(nombre))
        .ToListAsync();
}

public async Task<IEnumerable<Atencion>> ObtenerAtencionesPorAnimal(int idAnimal)
{
    return await _context.Atenciones
        .Where(a => a.IdAnimal == idAnimal)
        .ToListAsync();
}

public async Task<IEnumerable<Atencion>> ObtenerAtencionesPorMedicamento(int idMedicamento)
{
    return await _context.Atenciones
        .Where(a => a.IdMedicamento == idMedicamento)
        .ToListAsync();
}
    
}