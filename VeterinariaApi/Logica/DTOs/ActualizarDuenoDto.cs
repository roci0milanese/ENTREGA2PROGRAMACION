using VeterinariaApi.Logica.DTOs;
namespace VeterinariaApi.Logica.DTOs;


public class ActualizarDuenoDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
}