using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Datos;
using VeterinariaApi.Repositorios;
using VeterinariaApi.Logica;
using VeterinariaApi.Endpoints;


var builder = WebApplication.CreateBuilder(args);

// Base de datos
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// =========================
// Repositorios
// =========================

builder.Services.AddScoped<IMedicamentoRepository, MedicamentoRepository>();
builder.Services.AddScoped<ITratamientoRepository, TratamientoRepository>();
builder.Services.AddScoped<IAnimalRepository, AnimalRepository>();
builder.Services.AddScoped<IDuenoRepository, DuenoRepository>();
builder.Services.AddScoped<IRazaRepository, RazaRepository>();
builder.Services.AddScoped<ITipoAnimalRepository, TipoAnimalRepository>();
builder.Services.AddScoped<IAtencionRepository, AtencionRepository>();



// =========================
// Servicios
// =========================

builder.Services.AddScoped<IMedicamentoService, MedicamentoService>();
builder.Services.AddScoped<ITratamientoService, TratamientoService>();
builder.Services.AddScoped<IAnimalService, AnimalService>();
builder.Services.AddScoped<IDuenoService, DuenoService>();
builder.Services.AddScoped<IRazaService, RazaService>();
builder.Services.AddScoped<ITipoAnimalService, TipoAnimalService>();
builder.Services.AddScoped<IAtencionService, AtencionService>();
builder.Services.AddScoped<IAnimalService, AnimalService>();

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// =========================
// Documentación
// =========================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

// =========================
// Tratamientos
// =========================

app.MapTratamientosEndpoints();

// =========================
// Razas
// =========================

app.MapRazas();
app.MapRazasPorId();
app.MapCrearRaza();
app.MapEliminarRaza();
app.MapActualizarRaza();
app.MapBuscarRazaPorNombre();

// =========================
// TipoAnimal
// =========================

app.MapTipoAnimales();
app.MapTipoAnimalesPorId();
app.MapCrearTipoAnimal();
app.MapEliminarTipoAnimal();
app.MapActualizarTipoAnimal();
app.MapBuscarTipoAnimalPorNombre();
app.MapAnimalesPorTipoAnimal();

// =========================
// Animales
// =========================

app.MapAnimales();
app.MapAnimalesPorId();
app.MapCrearAnimal();
app.MapEliminarAnimal();
app.MapActualizarAnimal();
app.MapBuscarAnimalPorNombre();
app.MapAtencionesPorAnimal();

// =========================
// Dueños
// =========================

app.MapDuenos();
app.MapDuenosPorId();
app.MapCrearDueno();
app.MapEliminarDueno();
app.MapActualizarDueno();
app.MapBuscarDuenoPorNombre();
app.MapAnimalesPorDueno();
app.MapAtencionesPorDueno();

// =========================
// Medicamentos
// =========================

app.MapMedicamentos();
app.MapMedicamentosPorId();
app.MapCrearMedicamento();
app.MapEliminarMedicamento();
app.MapActualizarMedicamento();
app.MapBuscarMedicamentoPorNombre();
app.MapAtencionesMedicamentoPorAnimal();
app.MapAtencionesMedicamento();

// =========================
// Atenciones
// =========================

app.MapAtenciones();
app.MapAtencionesPorId();
app.MapCrearAtencion();
app.MapEliminarAtencion();
app.MapActualizarAtencion();
app.MapBuscarAtencionPorNombre();
app.MapEliminarAtencionesPorAnimal();
app.MapAtencionesPorAnimales();

app.Run();