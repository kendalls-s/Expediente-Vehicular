namespace MicroServicioVehiculos.Entities;

public class Vehiculo
{
    public int Id { get; set; }
    public int TipoVehiculoId { get; set; }
    public int? ConductorId { get; set; }
    public string EstadoVehiculo { get; set; } = string.Empty;
    public string Placa { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Anio { get; set; }
    public int CantidadRuedas { get; set; }
    public decimal? CapacidadCargaKg { get; set; }
    public decimal LecturaActual { get; set; }
    public string? FotoUrl { get; set; }
    public string? CodigoQr { get; set; }
    public string? CarpetaOnedrive { get; set; }
}
