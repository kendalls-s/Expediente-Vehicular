namespace MicroServicioVencimientos.Entities;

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
