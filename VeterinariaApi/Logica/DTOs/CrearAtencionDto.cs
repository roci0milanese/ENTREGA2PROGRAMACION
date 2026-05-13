namespace VeterinariaApi.Logica.DTOs;

public class CrearAtencionDto
{
    public int IdMedicamento { get; set; }

    public int IdAnimal { get; set; }

    public DateTime Fecha { get; set; }

    public string Diagnostico { get; set; } = string.Empty;

    public string Tratamiento { get; set; } = string.Empty;
}