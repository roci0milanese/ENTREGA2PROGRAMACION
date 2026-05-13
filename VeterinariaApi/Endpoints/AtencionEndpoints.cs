using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;
using Microsoft.AspNetCore.Mvc;
using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Endpoints;

public static class AtencionEndpoints
{
    public static void MapAtenciones(this IEndpointRouteBuilder app)
    {
        app.MapGet("/atenciones",
            async ([FromServices] IAtencionService service) =>
        {
            var lista = await service.ObtenerTodos();
            return Results.Ok(lista);
        });
    }

    public static void MapAtencionesPorId(this IEndpointRouteBuilder app)
    {
        app.MapGet("/atenciones/{id}",
            async (int id,
                   [FromServices] IAtencionService service) =>
        {
            var atencion = await service.ObtenerPorId(id);

            return atencion is not null
                ? Results.Ok(atencion)
                : Results.NotFound();
        });
    }
    public static void MapCrearAtencion(this IEndpointRouteBuilder app)
{
    app.MapPost("/atenciones",
        async ([FromBody] CrearAtencionDto dto,
               [FromServices] IAtencionService service) =>
    {
        var atencion = new Atencion
        {
            IdMedicamento = dto.IdMedicamento,
            IdAnimal = dto.IdAnimal,
            Fecha = dto.Fecha,
            Diagnostico = dto.Diagnostico,
            Tratamiento = dto.Tratamiento
        };

        var nueva = await service.Crear(atencion);

        return Results.Created($"/atenciones/{nueva.IdAtencion}", nueva);
    });
}

   

    public static void MapEliminarAtencion(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/atenciones/{id}",
            async (int id,
                   [FromServices] IAtencionService service) =>
        {
            var ok = await service.Eliminar(id);

            return ok
                ? Results.Ok(new { mensaje = "Atención eliminada correctamente" })
                : Results.NotFound();
        });
    }

    public static void MapActualizarAtencion(this IEndpointRouteBuilder app)
{
    app.MapPut("/atenciones/{id}",
        async (int id,
               [FromBody] ActualizarAtencionDto dto,
               [FromServices] IAtencionService service) =>
    {
        var atencion = new Atencion
        {
            IdMedicamento = dto.IdMedicamento,
            IdAnimal = dto.IdAnimal,
            Fecha = dto.Fecha,
            Diagnostico = dto.Diagnostico,
            Tratamiento = dto.Tratamiento
        };

        var actualizada = await service.Actualizar(id, atencion);

        return actualizada is not null
            ? Results.Ok(actualizada)
            : Results.NotFound();
    });
}
    public static void MapBuscarAtencionPorNombre(this IEndpointRouteBuilder app)
    {
        app.MapGet("/atenciones/buscar/{nombre}",
            async (string nombre,
                   [FromServices] IAtencionService service) =>
        {
            var lista = await service.BuscarPorNombre(nombre);

            return Results.Ok(lista);
        });
    }

    public static void MapAtencionesPorAnimales(this IEndpointRouteBuilder app)
    {
        app.MapGet("/atenciones/animal/{idAnimal}",
            async (int idAnimal,
                   [FromServices] IAtencionService service) =>
        {
            var lista = await service.ObtenerAtencionesPorAnimal(idAnimal);

            return Results.Ok(lista);
        });
    }

    public static void MapAtencionesMedicamento(this IEndpointRouteBuilder app)
    {
        app.MapGet("/medicamentos/atenciones/medicamento/{idMedicamento}",
            async (int idMedicamento,
                   [FromServices] IAtencionService service) =>
        {
            var lista = await service.ObtenerAtencionesPorMedicamento(idMedicamento);

            return Results.Ok(lista);
        });
    }

    public static void MapEliminarAtencionesPorAnimal(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/atenciones/animal/{idAnimal}",
            async (int idAnimal,
                   [FromServices] IAtencionService service) =>
        {
            var atenciones = await service.ObtenerAtencionesPorAnimal(idAnimal);

            foreach (var atencion in atenciones)
            {
                await service.Eliminar(atencion.IdAtencion);
            }

            return Results.Ok(new
            {
                mensaje = "Atenciones del animal eliminadas correctamente"
            });
        });
    }
}