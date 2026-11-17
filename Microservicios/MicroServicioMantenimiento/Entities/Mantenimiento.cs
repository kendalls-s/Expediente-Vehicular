namespace MicroServicioMantenimiento.Entities;

public class Mantenimiento
{
    public int Id { get; set; }
    public int VehiculoId { get; set; }
    public int SistemaId { get; set; }
    public int? TallerId { get; set; }
    public string EstadoOrden { get; set; } = string.Empty;
    public int? AutorizadoPor { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public decimal Lectura { get; set; }
    public decimal Costo { get; set; }
    public string? FacturaUrl { get; set; }
    public string? Resolucion { get; set; }
}
