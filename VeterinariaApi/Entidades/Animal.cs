using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaApi.Entidades;

public class Animal
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdAnimal { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public int Edad { get; set; }

    // FK TipoAnimal
    public int IdTipoAnimal { get; set; }

    [ForeignKey(nameof(IdTipoAnimal))]
    public TipoAnimal TipoAnimal { get; set; } = null!;

    // FK Dueño
    public int IdDueno { get; set; }

    [ForeignKey(nameof(IdDueno))]
    public Dueno Dueno { get; set; } = null!;

    // FK Raza
    public int IdRaza { get; set; }

    [ForeignKey(nameof(IdRaza))]
    public Raza Raza { get; set; } = null!;

    public ICollection<Atencion> Atenciones { get; set; } = new List<Atencion>();
}
