using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaApi.Entidades;

public class Tratamiento
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdTratamiento { get; set; }

    public string Descripcion { get; set; } = string.Empty;

    // FK Animal
    public int IdAnimal { get; set; }

    [ForeignKey(nameof(IdAnimal))]
    public Animal Animal { get; set; } = null!;

    // FK Medicamento
    public int IdMedicamento { get; set; }

    [ForeignKey(nameof(IdMedicamento))]
    public Medicamento Medicamento { get; set; } = null!;

    public DateTime Fecha { get; set; }
}