namespace MicroServicioVencimientos.Entities;

public class Vencimiento
{
    public int Id { get; set; }
    public int VehiculoId { get; set; }
    public int TipoVencimientoId { get; set; }
    public DateTime FechaEmision { get; set; }
    public DateTime FechaVencimiento { get; set; }
    public string? ArchivoUrl { get; set; }
}
