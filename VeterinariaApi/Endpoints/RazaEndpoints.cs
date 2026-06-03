using VeterinariaApi.Logica;
using VeterinariaApi.Logica.DTOs;
using VeterinariaApi.Entidades;
using Microsoft.AspNetCore.Mvc;

namespace VeterinariaApi.Endpoints;

public static class RazaEndpoints
{
    public static void MapRazas(this IEndpointRouteBuilder app)
    {
        app.MapGet("/razas",
            async ([FromServices] IRazaService service) =>
        {
            var razas = await service.ObtenerTodos();

            return Results.Ok(razas);
        });
    }

    public static void MapRazasPorId(this IEndpointRouteBuilder app)
    {
        app.MapGet("/razas/{id}",
            async (int id,
                   [FromServices] IRazaService service) =>
        {
            var raza = await service.ObtenerPorId(id);

            return raza is not null
                ? Results.Ok(raza)
                : Results.NotFound();
        });
    }
    public static void MapCrearRaza(this IEndpointRouteBuilder app)
{
        app.MapPost("/razas",
            async ([FromBody] CrearRazaDto dto,
                   [FromServices] IRazaService service) =>
        {
            var raza = new Raza
            {
                Nombre = dto.Nombre,
                IdTipoAnimal = dto.IdTipoAnimal
            };

            var nueva = await service.Crear(raza);

            return Results.Created(
                $"/razas/{nueva.IdRaza}",
                nueva
            );
        });
        
  
}

  
    public static void MapEliminarRaza(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/razas/{id}",
            async (int id,
                   [FromServices] IRazaService service) =>
        {
            var eliminada = await service.Eliminar(id);

            return eliminada
                ? Results.Ok(new
                {
                    mensaje = "Raza eliminada correctamente"
                })
                : Results.NotFound();
        });
    }

    public static void MapActualizarRaza(this IEndpointRouteBuilder app)
{
    app.MapPut("/razas/{id}",
        async (int id,
               [FromBody] ActualizarRazaDto dto,
               [FromServices] IRazaService service) =>
    {
        var raza = new Raza
        {
            Nombre = dto.Nombre,
            IdTipoAnimal = dto.IdTipoAnimal
        };

        var actualizada = await service.Actualizar(id, raza);

        return actualizada is not null
            ? Results.Ok(actualizada)
            : Results.NotFound();
    });
}

    public static void MapBuscarRazaPorNombre(this IEndpointRouteBuilder app)
    {
        app.MapGet("/razas/buscar/{nombre}",
            async (string nombre,
                   [FromServices] IRazaService service) =>
        {
            var razas = await service.BuscarPorNombre(nombre);

            return Results.Ok(razas);
        });
    }
}