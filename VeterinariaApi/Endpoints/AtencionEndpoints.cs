using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Endpoints;

public static class AtencionEndpoints
{
    public static void MapAtenciones(this IEndpointRouteBuilder app)
    {
        app.MapGet("/atenciones", async (IMedicamentoService service) =>
        {
            var lista = await service.ObtenerTodos();
            return Results.Ok(lista);
        });
    }

    public static void MapAtencionesPorId(this IEndpointRouteBuilder app)
    {
        app.MapGet("/atenciones/{id}", async (int id, IMedicamentoService service) =>
        {
            var m = await service.ObtenerPorId(id);
            return m is not null ? Results.Ok(m) : Results.NotFound();
        });
    }

    public static void MapCrearAtencion(this IEndpointRouteBuilder app)
    {
        app.MapPost("/atenciones", async (Medicamento m, IMedicamentoService service) =>
        {
            var nuevo = await service.Crear(m);
            return Results.Created($"/atenciones/{nuevo.IdMedicamento}", nuevo);
        });
    }

    public static void MapEliminarAtencion(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/atenciones/{id}", async (int id, IMedicamentoService service) =>
        {
            var ok = await service.Eliminar(id);
            return ok
                ? Results.Ok(new { mensaje = "Atencion eliminada correctamente" })
                : Results.NotFound();
        });
    }
    public static void MapActualizarAtencion(this IEndpointRouteBuilder app)
    {
        app.MapPut("/atenciones/{id}", async (int id, Medicamento m, IMedicamentoService service) =>
        {
            var actualizado = await service.Actualizar(id, m);
            return actualizado is not null
                ? Results.Ok(actualizado)
                : Results.NotFound();
        });
    }
    public static void MapBuscarAtencionPorNombre(this IEndpointRouteBuilder app)
    {
        app.MapGet("/atenciones/buscar/{nombre}", async (string nombre, IMedicamentoService service) =>
        {
            var lista = await service.BuscarPorNombre(nombre);
            return Results.Ok(lista);
        });
    }
    public static void MapAtencionesPorAnimal(this IEndpointRouteBuilder app)
    {
        app.MapGet("/atenciones/animal/{idAnimal}", async (int idAnimal, IMedicamentoService service) =>
        {
            var lista = await service.ObtenerAtencionesPorAnimal(idAnimal);
            return Results.Ok(lista);
        });
    }
    public static void MapAtencionesPorMedicamento(this IEndpointRouteBuilder app)
    {
        app.MapGet("/atenciones/medicamento/{idMedicamento}", async (int idMedicamento, IMedicamentoService service) =>
        {
            var lista = await service.ObtenerAtencionesPorMedicamento(idMedicamento);
            return Results.Ok(lista);
        });
    }
    public static void MapEliminarAtencionesPorAnimal(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/atenciones/animal/{idAnimal}", async (int idAnimal, IMedicamentoService service) =>
        {
            var atenciones = await service.ObtenerAtencionesPorAnimal(idAnimal);
            foreach (var atencion in atenciones)
            {
                await service.Eliminar(atencion.IdAtencion);
            }
            return Results.Ok(new { mensaje = "Atenciones del animal eliminadas correctamente" });
        });
    }
    
}