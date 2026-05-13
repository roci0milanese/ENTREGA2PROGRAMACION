using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;
using Microsoft.AspNetCore.Mvc;
using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Endpoints;

public static class AnimalEndpoints
{
    public static void MapAnimales(this IEndpointRouteBuilder app)
    {
        app.MapGet("/animales",
            async ([FromServices] IAnimalService service) =>
        {
            var lista = await service.ObtenerTodos();
            return Results.Ok(lista);
        });
    }

    public static void MapAnimalesPorId(this IEndpointRouteBuilder app)
    {
        app.MapGet("/animales/{id}",
            async (int id,
                   [FromServices] IAnimalService service) =>
        {
            var animal = await service.ObtenerPorId(id);

            return animal is not null
                ? Results.Ok(animal)
                : Results.NotFound();
        });
    }
    public static void MapCrearAnimal(this IEndpointRouteBuilder app)
{
    app.MapPost("/animales",
        async ([FromBody] CrearAnimalDto dto,
               [FromServices] IAnimalService service) =>
    {
        var animal = new Animal
        {
            Nombre = dto.Nombre,
            Edad = dto.Edad,
            IdRaza = dto.IdRaza,
            IdDueno = dto.IdDueno,
            IdTipoAnimal = dto.IdTipoAnimal
        };

        var nuevo = await service.Crear(animal);

        return Results.Created($"/animales/{nuevo.IdAnimal}", nuevo);
    });
}

  
    public static void MapEliminarAnimal(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/animales/{id}",
            async (int id,
                   [FromServices] IAnimalService service) =>
        {
            var ok = await service.Eliminar(id);

            return ok
                ? Results.Ok(new { mensaje = "Animal eliminado correctamente" })
                : Results.NotFound();
        });
    }

   public static void MapActualizarAnimal(this IEndpointRouteBuilder app)
{
    app.MapPut("/animales/{id}",
        async (int id,
               [FromBody] ActualizarAnimalDto dto,
               [FromServices] IAnimalService service) =>
    {
        var animal = new Animal
        {
            Nombre = dto.Nombre,
            Edad = dto.Edad,
            IdRaza = dto.IdRaza,
            IdDueno = dto.IdDueno,
            IdTipoAnimal = dto.IdTipoAnimal
        };

        var actualizado = await service.Actualizar(id, animal);

        return actualizado is not null
            ? Results.Ok(actualizado)
            : Results.NotFound();
    });
}
    public static void MapBuscarAnimalPorNombre(this IEndpointRouteBuilder app)
    {
        app.MapGet("/animales/buscar/{nombre}",
            async (string nombre,
                   [FromServices] IAnimalService service) =>
        {
            var lista = await service.BuscarPorNombre(nombre);

            return Results.Ok(lista);
        });
    }

    public static void MapAtencionesPorAnimal(this IEndpointRouteBuilder app)
    {
        app.MapGet("/animales/{id}/atenciones",
            async (int id,
                   [FromServices] IAnimalService service) =>
        {
            var lista = await service.ObtenerAtencionesPorAnimal(id);

            return Results.Ok(lista);
        });
    }
}