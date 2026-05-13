namespace VeterinariaApi.Logica.DTOs;

public class ActualizarAnimalDto
{
    public string Nombre { get; set; } = string.Empty;

    public int Edad { get; set; }

    public int IdRaza { get; set; }

    public int IdDueno { get; set; }

    public int IdTipoAnimal { get; set; }
}