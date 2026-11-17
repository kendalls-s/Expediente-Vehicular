namespace MicroServicioMantenimiento.Entities;

public class Accidente
{
    public int Id { get; set; }
    public int MantenimientoId { get; set; }
    public DateTime Fecha { get; set; }
    public string? NumeroParteTransito { get; set; }
    public string? NumeroCasoIns { get; set; }
    public string? CubreDano { get; set; }
    public string? FotoDanoUrl { get; set; }
}
