using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Endpoints;
public static class RazaEndpoints
{
    public static void MapRazas(this IEndpointRouteBuilder app)
    {
        app.MapGet("/razas", async (IMedicamentoService service) =>
        {
            var lista = await service.ObtenerTodos();
            return Results.Ok(lista);
        });
    }

    public static void MapRazasPorId(this IEndpointRouteBuilder app)
    {
        app.MapGet("/razas/{id}", async (int id, IMedicamentoService service) =>
        {
            var m = await service.ObtenerPorId(id);
            return m is not null ? Results.Ok(m) : Results.NotFound();
        });
    }

    public static void MapCrearRaza(this IEndpointRouteBuilder app)
    {
        app.MapPost("/razas", async (Medicamento m, IMedicamentoService service) =>
        {
            var nuevo = await service.Crear(m);
            return Results.Created($"/razas/{nuevo.IdMedicamento}", nuevo);
        });
    }

    public static void MapEliminarRaza(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/razas/{id}", async (int id, IMedicamentoService service) =>
        {
            var ok = await service.Eliminar(id);
            return ok
                ? Results.Ok(new { mensaje = "Raza eliminada correctamente" })
                : Results.NotFound();
        });
    }
      public static void MapActualizarRaza(this IEndpointRouteBuilder app)
    {
        app.MapPut("/razas/{id}", async (int id, Medicamento m, IMedicamentoService service) =>
        {
            var actualizado = await service.Actualizar(id, m);
            return actualizado is not null
                ? Results.Ok(actualizado)
                : Results.NotFound();
        });
    }
    public static void MapBuscarRazaPorNombre(this IEndpointRouteBuilder app)
    {
        app.MapGet("/razas/buscar/{nombre}", async (string nombre, IMedicamentoService service) =>
        {
            var lista = await service.BuscarPorNombre(nombre);
            return Results.Ok(lista);
        });
    }
}
  