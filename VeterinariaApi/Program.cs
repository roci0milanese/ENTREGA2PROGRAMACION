using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Datos;
using VeterinariaApi.Repositorios;
using VeterinariaApi.Logica;
using VeterinariaApi.Entidades;
using VeterinariaApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Base de datos
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Inyección de dependencias
builder.Services.AddScoped<IMedicamentoRepository, MedicamentoRepository>();
builder.Services.AddScoped<IMedicamentoService, MedicamentoService>();

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Documentación
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();


// GET todos
app.MapGet("/medicamentos", async (IMedicamentoService service) =>
{
    var lista = await service.ObtenerTodos();
    return Results.Ok(lista);
});

// GET por ID
app.MapGet("/medicamentos/{id}", async (int id, IMedicamentoService service) =>
{
    var m = await service.ObtenerPorId(id);
    return m is not null ? Results.Ok(m) : Results.NotFound();
});

// POST
app.MapPost("/medicamentos", async (Medicamento m, IMedicamentoService service) =>
{
    var nuevo = await service.Crear(m);
    return Results.Created($"/medicamentos/{nuevo.IdMedicamento}", nuevo);
});

// DELETE
app.MapDelete("/medicamentos/{id}", async (int id, IMedicamentoService service) =>
{
    var ok = await service.Eliminar(id);
    return ok
        ? Results.Ok(new { mensaje = "Medicamento eliminado correctamente" })
        : Results.NotFound();
});


// GET todos
app.MapGet("/tratamientos", async (AppDbContext db) =>
    await db.Tratamientos.ToListAsync());

// POST
app.MapPost("/tratamientos", async (VeterinariaApi.Entidades.Tratamiento t, AppDbContext db) =>
{
    db.Tratamientos.Add(t);
    await db.SaveChangesAsync();
    return Results.Created($"/tratamientos/{t.IdTratamiento}", t);
});

app.Run();