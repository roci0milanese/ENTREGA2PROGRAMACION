using System.ComponentModel.DataAnnotations;
namespace VeterinariaApi.Entidades;

public class Dueno
{
    [Key]
    public int IdDueno { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
}