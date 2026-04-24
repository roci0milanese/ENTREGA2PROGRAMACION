using System.ComponentModel.DataAnnotations;
namespace VeterinariaApi.Entidades;

public class Tratamiento
{
    [Key]
    public int IdTratamiento { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int IdAnimal { get; set; }
    public int IdMedicamento { get; set; }
    public DateTime Fecha { get; set; }
}