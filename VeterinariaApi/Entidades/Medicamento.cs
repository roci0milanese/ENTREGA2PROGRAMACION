using System.ComponentModel.DataAnnotations;

public class Medicamento
{
    [Key]
    public int IdMedicamento { get; set; }
    public double Precio { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int Stock { get; set; }
}