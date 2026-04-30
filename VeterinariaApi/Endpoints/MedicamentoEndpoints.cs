using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace VeterinariaApi.Endpoints;

public static class MedicamentoEndpoints
{
    public static void MapMedicamentos(this IEndpointRouteBuilder app)
    {
        app.MapGet("/medicamentos", async ([FromServices] IMedicamentoService service) =>
        {
            var lista = await service.ObtenerTodos();
            return Results.Ok(lista);
        });
    }

    public static void MapMedicamentosPorId(this IEndpointRouteBuilder app)
    {
        app.MapGet("/medicamentos/{id}", async (int id, [FromServices] IMedicamentoService service) =>
        {
            var m = await service.ObtenerPorId(id);
            return m is not null ? Results.Ok(m) : Results.NotFound();
        });
    }

    public static void MapCrearMedicamento(this IEndpointRouteBuilder app)
    {
        app.MapPost("/medicamentos", async ([FromBody] Medicamento m,
                                            [FromServices] IMedicamentoService service) =>
        {
            var nuevo = await service.Crear(m);
            return Results.Created($"/medicamentos/{nuevo.IdMedicamento}", nuevo);
        });
    }

    public static void MapEliminarMedicamento(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/medicamentos/{id}", async (int id,
                                                   [FromServices] IMedicamentoService service) =>
        {
            var ok = await service.Eliminar(id);

            return ok
                ? Results.Ok(new { mensaje = "Medicamento eliminado correctamente" })
                : Results.NotFound();
        });
    }

    public static void MapActualizarMedicamento(this IEndpointRouteBuilder app)
    {
        app.MapPut("/medicamentos/{id}", async (int id,
                                                [FromBody] Medicamento m,
                                                [FromServices] IMedicamentoService service) =>
        {
            var actualizado = await service.Actualizar(id, m);

            return actualizado is not null
                ? Results.Ok(actualizado)
                : Results.NotFound();
        });
    }

    public static void MapBuscarMedicamentoPorNombre(this IEndpointRouteBuilder app)
    {
        app.MapGet("/medicamentos/buscar/{nombre}", async (string nombre,
                                                           [FromServices] IMedicamentoService service) =>
        {
            var lista = await service.BuscarPorNombre(nombre);
            return Results.Ok(lista);
        });
    }

    public static void MapAtencionesMedicamentoPorAnimal(this IEndpointRouteBuilder app)
    {
        app.MapGet("/medicamentos/atenciones/animal/{idAnimal}",
            async (int idAnimal,
                   [FromServices] IMedicamentoService service) =>
        {
            var lista = await service.ObtenerAtencionesPorAnimal(idAnimal);
            return Results.Ok(lista);
        });
    }

    public static void MapAtencionesPorMedicamento(this IEndpointRouteBuilder app)
    {
        app.MapGet("/medicamentos/atenciones/medicamento/{idMedicamento}",
            async (int idMedicamento,
                   [FromServices] IMedicamentoService service) =>
        {
            var lista = await service.ObtenerAtencionesPorMedicamento(idMedicamento);
            return Results.Ok(lista);
        });
    }
}