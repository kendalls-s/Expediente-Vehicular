namespace ExpedienteWeb.Models;

public class Mantenimiento
{
    public int Id { get; set; }
    public int VehiculoId { get; set; }
    public int SistemaId { get; set; }
    public int? TallerId { get; set; }
    public string EstadoOrden { get; set; } = Catalogos.OrdenSolicitada;
    public int? AutorizadoPor { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public decimal Lectura { get; set; }
    public decimal Costo { get; set; }
    public string? FacturaUrl { get; set; }
    public string? Resolucion { get; set; }
}

public class Repuesto
{
    public int Id { get; set; }
    public int MantenimientoId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal Costo { get; set; }
}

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

public class Taller
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Telefono { get; set; }
}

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
