using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinariaApi.Entidades;

public class Atencion
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int IdAtencion { get; set; }

    // FK Medicamento
    public int IdMedicamento { get; set; }

    [ForeignKey(nameof(IdMedicamento))]
    public Medicamento Medicamento { get; set; } = null!;

    // FK Animal
    public int IdAnimal { get; set; }

    [ForeignKey(nameof(IdAnimal))]
    public Animal Animal { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public string Diagnostico { get; set; } = string.Empty;

    public string Tratamiento { get; set; } = string.Empty;
}