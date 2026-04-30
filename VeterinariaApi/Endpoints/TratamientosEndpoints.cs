using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Endpoints;
public static class TratamientosEndpoints
{
    public static void MapTratamientosEndpoints(this WebApplication app)
    {
        app.MapGet("/tratamientos", async (IMedicamentoService medicamentoService) =>
        {
            var medicamentos = await medicamentoService.ObtenerTodos();
            return Results.Ok(medicamentos);
        });

        app.MapGet("/tratamientos/{id}", async (int id, IMedicamentoService medicamentoService) =>
        {
            var medicamento = await medicamentoService.ObtenerPorId(id);
            return medicamento is not null ? Results.Ok(medicamento) : Results.NotFound();
        });

        app.MapPost("/tratamientos", async (Medicamento m, IMedicamentoService medicamentoService) =>
        {
            var nuevoMedicamento = await medicamentoService.Crear(m);
            return Results.Created($"/tratamientos/{nuevoMedicamento.IdMedicamento}", nuevoMedicamento);
        });

        app.MapPut("/tratamientos/{id}", async (int id, Medicamento m, IMedicamentoService medicamentoService) =>
        {
            var medicamentoActualizado = await medicamentoService.Actualizar(id, m);
            return medicamentoActualizado is not null ? Results.Ok(medicamentoActualizado) : Results.NotFound();
        });

        app.MapDelete("/tratamientos/{id}", async (int id, IMedicamentoService medicamentoService) =>
        {
            var eliminado = await medicamentoService.Eliminar(id);
            return eliminado ? Results.NoContent() : Results.NotFound();
        });
    }
   
}
