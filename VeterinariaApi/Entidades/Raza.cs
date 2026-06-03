using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaApi.Entidades;

public class Raza
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdRaza { get; set; }

    public string Nombre { get; set; } = string.Empty;

    // FK TipoAnimal
    public int IdTipoAnimal { get; set; }

    [ForeignKey(nameof(IdTipoAnimal))]
    public TipoAnimal TipoAnimal { get; set; } = null!;
    public ICollection<Animal> Animales { get; set; } = new List<Animal>();
    public string Descripcion { get; set; } = string.Empty;
}