using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;
using Microsoft.AspNetCore.Mvc;
using VeterinariaApi.Logica.DTOs;

namespace VeterinariaApi.Endpoints;

public static class MedicamentoEndpoints
{
    public static void MapMedicamentos(this IEndpointRouteBuilder app)
    {
        app.MapGet("/medicamentos",
            async ([FromServices] IMedicamentoService service) =>
        {
            var lista = await service.ObtenerTodos();
            return Results.Ok(lista);
        });
    }

    public static void MapMedicamentosPorId(this IEndpointRouteBuilder app)
    {
        app.MapGet("/medicamentos/{id}",
            async (int id,
                   [FromServices] IMedicamentoService service) =>
        {
            var medicamento = await service.ObtenerPorId(id);

            return medicamento is not null
                ? Results.Ok(medicamento)
                : Results.NotFound();
        });
    }

    public static void MapCrearMedicamento(this IEndpointRouteBuilder app)
    {
        app.MapPost("/medicamentos",
            async ([FromBody] CrearMedicamentoDto dto,
                   [FromServices] IMedicamentoService service) =>
        {
            var medicamento = new Medicamento
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Precio = dto.Precio,
                Stock = dto.Stock
            };

            var nuevo = await service.Crear(medicamento);

            return Results.Created($"/medicamentos/{nuevo.IdMedicamento}", nuevo);
        });
    }

    public static void MapEliminarMedicamento(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/medicamentos/{id}",
            async (int id,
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
        app.MapPut("/medicamentos/{id}",
            async (int id,
                   [FromBody] ActualizarMedicamentoDto dto,
                   [FromServices] IMedicamentoService service) =>
        {
            var medicamento = new Medicamento
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Precio = dto.Precio,
                Stock = dto.Stock
            };

            var actualizado = await service.Actualizar(id, medicamento);

            return actualizado is not null
                ? Results.Ok(actualizado)
                : Results.NotFound();
        });
    }

    public static void MapBuscarMedicamentoPorNombre(this IEndpointRouteBuilder app)
    {
        app.MapGet("/medicamentos/buscar/{nombre}",
            async (string nombre,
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