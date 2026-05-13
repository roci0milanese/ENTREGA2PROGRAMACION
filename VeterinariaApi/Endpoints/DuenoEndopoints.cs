using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;
using Microsoft.AspNetCore.Mvc;
using VeterinariaApi.Logica.DTOs;   

namespace VeterinariaApi.Endpoints;

public static class DuenoEndpoints
{
    public static void MapDuenos(this IEndpointRouteBuilder app)
    {
        app.MapGet("/duenos",
            async ([FromServices] IDuenoService service) =>
        {
            var lista = await service.ObtenerTodos();
            return Results.Ok(lista);
        });
    }

    public static void MapDuenosPorId(this IEndpointRouteBuilder app)
    {
        app.MapGet("/duenos/{id}",
            async (int id,
                   [FromServices] IDuenoService service) =>
        {
            var dueno = await service.ObtenerPorId(id);

            return dueno is not null
                ? Results.Ok(dueno)
                : Results.NotFound();
        });
    }
    public static void MapCrearDueno(this IEndpointRouteBuilder app)
{
    app.MapPost("/duenos",
        async ([FromBody] CrearDuenoDto dto,
               [FromServices] IDuenoService service) =>
    {
        var dueno = new Dueno
        {
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            Telefono = dto.Telefono
        };

        var nuevo = await service.Crear(dueno);

        return Results.Created($"/duenos/{nuevo.IdDueno}", nuevo);
    });
}



    public static void MapEliminarDueno(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/duenos/{id}",
            async (int id,
                   [FromServices] IDuenoService service) =>
        {
            var ok = await service.Eliminar(id);

            return ok
                ? Results.Ok(new { mensaje = "Dueño eliminado correctamente" })
                : Results.NotFound();
        });
    }
    public static void MapActualizarDueno(this IEndpointRouteBuilder app)
{
    app.MapPut("/duenos/{id}",
        async (int id,
               [FromBody] ActualizarDuenoDto dto,
               [FromServices] IDuenoService service) =>
    {
        var dueno = new Dueno
        {
            Nombre = dto.Nombre,
            Apellido = dto.Apellido,
            Telefono = dto.Telefono
        };

        var actualizado = await service.Actualizar(id, dueno);

        return actualizado is not null
            ? Results.Ok(actualizado)
            : Results.NotFound();
    });
}

   

    public static void MapAnimalesPorDueno(this IEndpointRouteBuilder app)
    {
        app.MapGet("/duenos/{id}/animales",
            async (int id,
                   [FromServices] IDuenoService service) =>
        {
            var lista = await service.ObtenerAnimalesPorDueno(id);

            return Results.Ok(lista);
        });
    }

    public static void MapAtencionesPorDueno(this IEndpointRouteBuilder app)
    {
        app.MapGet("/duenos/{id}/atenciones",
            async (int id,
                   [FromServices] IDuenoService service) =>
        {
            var lista = await service.ObtenerAtencionesPorDueno(id);

            return Results.Ok(lista);
        });
    }

    public static void MapBuscarDuenoPorNombre(this IEndpointRouteBuilder app)
    {
        app.MapGet("/duenos/buscar/{nombre}",
            async (string nombre,
                   [FromServices] IDuenoService service) =>
        {
            var lista = await service.BuscarPorNombre(nombre);

            return Results.Ok(lista);
        });
    }
}