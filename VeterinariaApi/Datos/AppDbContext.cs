using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Datos;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Animal> Animales => Set<Animal>();
    public DbSet<Dueno> Dueños => Set<Dueno>();
    public DbSet<TipoAnimal> TiposAnimales => Set<TipoAnimal>();
    public DbSet<Raza> Razas => Set<Raza>();
    public DbSet<Atencion> Atenciones => Set<Atencion>();
    public DbSet<Medicamento> Medicamentos => Set<Medicamento>();
    public DbSet<Tratamiento> Tratamientos => Set<Tratamiento>();
}
