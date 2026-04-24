using System.ComponentModel.DataAnnotations;

namespace VeterinariaApi.Entidades;

public class Animal
{
    [Key]
    public int IdAnimal { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public int Edad { get; set; }

    public int IdTipoAnimal { get; set; }
    public int IdDueno { get; set; }
}