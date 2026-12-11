namespace ExpedienteWeb.Models;

public class TipoVencimiento
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public class Vencimiento
{
    public int Id { get; set; }
    public int VehiculoId { get; set; }
    public int TipoVencimientoId { get; set; }
    public DateTime FechaEmision { get; set; }
    public DateTime FechaVencimiento { get; set; }
    public string? ArchivoUrl { get; set; }
}

public class Alerta
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int VehiculoId { get; set; }
    public int? VencimientoId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public DateTime FechaGenerada { get; set; }
    public bool Leida { get; set; }
}
