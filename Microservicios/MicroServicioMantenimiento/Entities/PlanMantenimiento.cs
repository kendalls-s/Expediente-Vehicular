namespace MicroServicioMantenimiento.Entities;

public class PlanMantenimiento
{
    public int Id { get; set; }
    public int TipoVehiculoId { get; set; }
    public int SistemaId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int? IntervaloKm { get; set; }
    public int? IntervaloHoras { get; set; }
    public int? IntervaloMeses { get; set; }
}
