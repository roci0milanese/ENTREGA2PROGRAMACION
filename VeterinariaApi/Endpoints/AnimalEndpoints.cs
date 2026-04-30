using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Endpoints;

public static class AnimalEndpoints
{
    public static void MapAnimales(this IEndpointRouteBuilder app)
    {
        app.MapGet("/animales", async (IMedicamentoService service) =>
        {
            var lista = await service.ObtenerTodos();
            return Results.Ok(lista);
        });
    }
    public static void MapAnimalesPorId(this IEndpointRouteBuilder app)
    {
        app.MapGet("/animales/{id}", async (int id, IMedicamentoService service) =>
        {
            var m = await service.ObtenerPorId(id);
            return m is not null ? Results.Ok(m) : Results.NotFound();
        });
    }
    public static void MapCrearAnimal(this IEndpointRouteBuilder app)
    {
        app.MapPost("/animales", async (Medicamento m, IMedicamentoService service) =>
        {
            var nuevo = await service.Crear(m);
            return Results.Created($"/animales/{nuevo.IdMedicamento}", nuevo);
        });
    }
    public static void MapEliminarAnimal(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/animales/{id}", async (int id, IMedicamentoService service) =>
        {
            var ok = await service.Eliminar(id);
            return ok
                ? Results.Ok(new { mensaje = "Animal eliminado correctamente" })
                : Results.NotFound();
        });
    }
    public static void MapActualizarAnimal(this IEndpointRouteBuilder app)
    {
        app.MapPut("/animales/{id}", async (int id, Medicamento m, IMedicamentoService service) =>
        {
            var actualizado = await service.Actualizar(id, m);
            return actualizado is not null
                ? Results.Ok(actualizado)
                : Results.NotFound();
        });
    }
    public static void MapBuscarAnimalPorNombre(this IEndpointRouteBuilder app)
    {
        app.MapGet("/animales/buscar/{nombre}", async (string nombre, IMedicamentoService service) =>
        {
            var lista = await service.BuscarPorNombre(nombre);
            return Results.Ok(lista);
        });
    }
    public static void MapAtencionesPorAnimal(this IEndpointRouteBuilder app)
    {
        app.MapGet("/animales/{id}/atenciones", async (int id, IMedicamentoService service) =>
        {
            var lista = await service.ObtenerAtencionesPorAnimal(id);
            return Results.Ok(lista);
        });
    }
    public static void MapEliminarAtencionesPorAnimal(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/animales/{id}/atenciones", async (int id, IMedicamentoService service) =>
        {
            var atenciones = await service.ObtenerAtencionesPorAnimal(id);
            if (!atenciones.Any())
                return Results.NotFound(new { mensaje = "No se encontraron atenciones para este animal" });

            var eliminados = 0;
            foreach (var atencion in atenciones)
            {
                var ok = await service.Eliminar(atencion.IdMedicamento);
                if (ok) eliminados++;
            }
            return Results.Ok(new { mensaje = $"{eliminados} atenciones eliminadas para el animal con ID {id}" });
        });
    }
    public static void MapAtencionesPorMedicamento(this IEndpointRouteBuilder app)
    {
        app.MapGet("/medicamentos/{id}/atenciones", async (int id, IMedicamentoService service) =>
        {
            var lista = await service.ObtenerAtencionesPorMedicamento(id);
            return Results.Ok(lista);
        });
    }
   
}

