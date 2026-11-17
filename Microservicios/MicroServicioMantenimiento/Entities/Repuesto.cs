namespace MicroServicioMantenimiento.Entities;

public class Repuesto
{
    public int Id { get; set; }
    public int MantenimientoId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal Costo { get; set; }
}
