using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace VeterinariaApi.Endpoints;

public static class TratamientosEndpoints
{
    public static void MapTratamientosEndpoints(this WebApplication app)
    {
        app.MapGet("/tratamientos",
            async ([FromServices] IMedicamentoService medicamentoService) =>
        {
            var medicamentos = await medicamentoService.ObtenerTodos();

            return Results.Ok(medicamentos);
        });

        app.MapGet("/tratamientos/{id}",
            async (int id,
                   [FromServices] IMedicamentoService medicamentoService) =>
        {
            var medicamento = await medicamentoService.ObtenerPorId(id);

            return medicamento is not null
                ? Results.Ok(medicamento)
                : Results.NotFound();
        });

        app.MapPost("/tratamientos",
            async ([FromBody] Medicamento medicamento,
                   [FromServices] IMedicamentoService medicamentoService) =>
        {
            var nuevoMedicamento = await medicamentoService.Crear(medicamento);

            return Results.Created(
                $"/tratamientos/{nuevoMedicamento.IdMedicamento}",
                nuevoMedicamento
            );
        });

        app.MapPut("/tratamientos/{id}",
            async (int id,
                   [FromBody] Medicamento medicamento,
                   [FromServices] IMedicamentoService medicamentoService) =>
        {
            var medicamentoActualizado =
                await medicamentoService.Actualizar(id, medicamento);

            return medicamentoActualizado is not null
                ? Results.Ok(medicamentoActualizado)
                : Results.NotFound();
        });

        app.MapDelete("/tratamientos/{id}",
            async (int id,
                   [FromServices] IMedicamentoService medicamentoService) =>
        {
            var eliminado = await medicamentoService.Eliminar(id);

            return eliminado
                ? Results.NoContent()
                : Results.NotFound();
        });
    }
}