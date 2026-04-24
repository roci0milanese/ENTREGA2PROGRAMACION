using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Endpoints;

public static class MedicamentoEndpoints
{
    public static void MapMedicamentos(this IEndpointRouteBuilder app)
    {
        app.MapGet("/medicamentos", async (IMedicamentoService service) =>
        {
            var lista = await service.ObtenerTodos();
            return Results.Ok(lista);
        });
    }
}