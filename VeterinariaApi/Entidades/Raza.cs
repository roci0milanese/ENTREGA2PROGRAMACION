using System.ComponentModel.DataAnnotations;
namespace VeterinariaApi.Entidades;

public class Raza
{
    [Key]
    public int IdRaza { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int IdTipoAnimal { get; set; }
}