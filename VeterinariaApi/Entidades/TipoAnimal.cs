using System.ComponentModel.DataAnnotations;
namespace VeterinariaApi.Entidades;

public class TipoAnimal
{
    [Key]
    public int IdTipoAnimal { get; set; }
    public string Descripcion { get; set; } = string.Empty;
}