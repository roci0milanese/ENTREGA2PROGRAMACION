using Microsoft.EntityFrameworkCore;
using VeterinariaApi.Entidades;

namespace VeterinariaApi.Datos;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Animal> Animales => Set<Animal>();
    public DbSet<Atencion> Atenciones => Set<Atencion>();
    public DbSet<Dueno> Duenos => Set<Dueno>();
    public DbSet<TipoAnimal> TiposAnimales => Set<TipoAnimal>();
    public DbSet<Raza> Razas => Set<Raza>();
    public DbSet<Medicamento> Medicamentos => Set<Medicamento>();
    public DbSet<Tratamiento> Tratamientos => Set<Tratamiento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Raza>()
            .HasOne(r => r.TipoAnimal)
            .WithMany()
            .HasForeignKey(r => r.IdTipoAnimal)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Animal>()
            .HasOne(a => a.Raza)
            .WithMany()
            .HasForeignKey(a => a.IdRaza)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Animal>()
            .HasOne(a => a.TipoAnimal)
            .WithMany()
            .HasForeignKey(a => a.IdTipoAnimal)
            .OnDelete(DeleteBehavior.NoAction);
    }
}