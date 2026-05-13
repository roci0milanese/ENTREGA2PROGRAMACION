using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;
using Microsoft.AspNetCore.Mvc;
using VeterinariaApi.Logica.DTOs;
namespace VeterinariaApi.Endpoints;

public static class TipoAnimalEndpoints
{
    public static void MapTipoAnimales(this IEndpointRouteBuilder app)
    {
        app.MapGet("/tipoanimales",
            async ([FromServices] ITipoAnimalService service) =>
        {
            var tiposAnimal = await service.ObtenerTodos();

            return Results.Ok(tiposAnimal);
        });
    }

    public static void MapTipoAnimalesPorId(this IEndpointRouteBuilder app)
    {
        app.MapGet("/tipoanimales/{id}",
            async (int id,
                   [FromServices] ITipoAnimalService service) =>
        {
            var tipoAnimal = await service.ObtenerPorId(id);

            return tipoAnimal is not null
                ? Results.Ok(tipoAnimal)
                : Results.NotFound();
        });
    }

   public static void MapCrearTipoAnimal(this IEndpointRouteBuilder app)
{
    app.MapPost("/tipoanimales",
        async ([FromBody] CrearTipoAnimalDto dto,
               [FromServices] ITipoAnimalService service) =>
    {
        var tipoAnimal = new TipoAnimal
        {
            Descripcion = dto.Descripcion
        };

        var nuevo = await service.Crear(tipoAnimal);

        return Results.Created(
            $"/tipoanimales/{nuevo.IdTipoAnimal}",
            nuevo
        );
    });
}

    public static void MapEliminarTipoAnimal(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/tipoanimales/{id}",
            async (int id,
                   [FromServices] ITipoAnimalService service) =>
        {
            var eliminado = await service.Eliminar(id);

            return eliminado
                ? Results.Ok(new
                {
                    mensaje = "Tipo de animal eliminado correctamente"
                })
                : Results.NotFound();
        });
    }

    public static void MapActualizarTipoAnimal(this IEndpointRouteBuilder app)
{
    app.MapPut("/tipoanimales/{id}",
        async (int id,
               [FromBody] ActualizarTipoAnimalDto dto,
               [FromServices] ITipoAnimalService service) =>
    {
        var tipoAnimal = new TipoAnimal
        {
            Descripcion = dto.Descripcion
        };

        var actualizado = await service.Actualizar(id, tipoAnimal);

        return actualizado is not null
            ? Results.Ok(actualizado)
            : Results.NotFound();
    });
}

    public static void MapBuscarTipoAnimalPorNombre(this IEndpointRouteBuilder app)
    {
        app.MapGet("/tipoanimales/buscar/{nombre}",
            async (string nombre,
                   [FromServices] ITipoAnimalService service) =>
        {
            var tiposAnimal = await service.BuscarPorNombre(nombre);

            return Results.Ok(tiposAnimal);
        });
    }

    public static void MapAnimalesPorTipoAnimal(this IEndpointRouteBuilder app)
    {
        app.MapGet("/tipoanimales/{id}/animales",
            async (int id,
                   [FromServices] ITipoAnimalService service) =>
        {
            var animales = await service.ObtenerAnimalesPorTipoAnimal(id);

            return Results.Ok(animales);
        });
    }
}