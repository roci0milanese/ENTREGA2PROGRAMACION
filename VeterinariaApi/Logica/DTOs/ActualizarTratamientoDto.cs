namespace VeterinariaApi.Logica.DTOs;

public class ActualizarTratamientoDto
{
    public string Descripcion { get; set; } = string.Empty;

    public int IdAnimal { get; set; }

    public int IdMedicamento { get; set; }

    public DateTime Fecha { get; set; }
}