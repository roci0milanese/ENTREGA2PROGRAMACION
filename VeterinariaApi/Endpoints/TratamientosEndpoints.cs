using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;
using VeterinariaApi.Logica.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace VeterinariaApi.Endpoints;

public static class TratamientosEndpoints
{
    public static void MapTratamientosEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/tratamientos",
            async ([FromServices] ITratamientoService service) =>
        {
            var lista = await service.ObtenerTodos();

            return Results.Ok(lista);
        });

        app.MapGet("/tratamientos/{id}",
            async (int id,
                   [FromServices] ITratamientoService service) =>
        {
            var tratamiento = await service.ObtenerPorId(id);

            return tratamiento is not null
                ? Results.Ok(tratamiento)
                : Results.NotFound();
        });

        app.MapPost("/tratamientos",
            async ([FromBody] CrearTratamientoDto dto,
                   [FromServices] ITratamientoService service) =>
        {
            var tratamiento = new Tratamiento
            {
                Descripcion = dto.Descripcion,
                IdAnimal = dto.IdAnimal,
                IdMedicamento = dto.IdMedicamento,
                Fecha = dto.Fecha
            };

            var nuevo = await service.Crear(tratamiento);

            return Results.Created(
                $"/tratamientos/{nuevo.IdTratamiento}",
                nuevo
            );
        });

        app.MapPut("/tratamientos/{id}",
            async (int id,
                   [FromBody] ActualizarTratamientoDto dto,
                   [FromServices] ITratamientoService service) =>
        {
            var tratamiento = new Tratamiento
            {
                Descripcion = dto.Descripcion,
                IdAnimal = dto.IdAnimal,
                IdMedicamento = dto.IdMedicamento,
                Fecha = dto.Fecha
            };

            var actualizado = await service.Actualizar(id, tratamiento);

            return actualizado is not null
                ? Results.Ok(actualizado)
                : Results.NotFound();
        });

        app.MapDelete("/tratamientos/{id}",
            async (int id,
                   [FromServices] ITratamientoService service) =>
        {
            var eliminado = await service.Eliminar(id);

            return eliminado
                ? Results.Ok(new
                {
                    mensaje = "Tratamiento eliminado correctamente"
                })
                : Results.NotFound();
        });
    }
}