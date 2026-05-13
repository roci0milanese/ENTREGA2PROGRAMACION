namespace VeterinariaApi.Logica.DTOs;

public class ActualizarMedicamentoDto
{
    public double Precio { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public int Stock { get; set; }
}