using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Endpoints;
public static class TipoAnimalEndpoints
{
    public static void MapTipoAnimales(this IEndpointRouteBuilder app)
    {
        app.MapGet("/tipoanimales", async (ITipoAnimalService service) =>
        {
            var lista = await service.ObtenerTodos();
            return Results.Ok(lista);
        });
    }

    public static void MapTipoAnimalesPorId(this IEndpointRouteBuilder app)
    {
        app.MapGet("/tipoanimales/{id}", async (int id, ITipoAnimalService service) =>
        {
            var t = await service.ObtenerPorId(id);
            return t is not null ? Results.Ok(t) : Results.NotFound();
        });
    }

    public static void MapCrearTipoAnimal(this IEndpointRouteBuilder app)
    {
        app.MapPost("/tipoanimales", async (TipoAnimal t, ITipoAnimalService service) =>
        {
            var nuevo = await service.Crear(t);
            return Results.Created($"/tipoanimales/{nuevo.IdTipoAnimal}", nuevo);
        });
    }

    public static void MapEliminarTipoAnimal(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/tipoanimales/{id}", async (int id, ITipoAnimalService service) =>
        {
            var ok = await service.Eliminar(id);
            return ok
                ? Results.Ok(new { mensaje = "Tipo de animal eliminado correctamente" })
                : Results.NotFound();
        });
    }
    public static void MapActualizarTipoAnimal(this IEndpointRouteBuilder app)
    {
        app.MapPut("/tipoanimales/{id}", async (int id, TipoAnimal t, ITipoAnimalService service) =>
        {
            var actualizado = await service.Actualizar(id, t);
            return actualizado is not null
                ? Results.Ok(actualizado)
                : Results.NotFound();
        });
    }
    public static void MapBuscarTipoAnimalPorNombre(this IEndpointRouteBuilder app)
    {
        app.MapGet("/tipoanimales/buscar/{nombre}", async (string nombre, ITipoAnimalService service) =>
        {
            var lista = await service.BuscarPorNombre(nombre);
            return Results.Ok(lista);
        });
    }
    public static void MapAnimalesPorTipoAnimal(this IEndpointRouteBuilder app)
    {
        app.MapGet("/tipoanimales/{id}/animales", async (int id, ITipoAnimalService service) =>
        {
            var lista = await service.ObtenerAnimalesPorTipoAnimal(id);
            return Results.Ok(lista);
        });
    }
    
}