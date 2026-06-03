using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace VeterinariaApi.Entidades;

public class Dueno
{
   [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]   
    public int IdDueno { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public ICollection<Animal> Animales { get; set; } = new List<Animal>();
}