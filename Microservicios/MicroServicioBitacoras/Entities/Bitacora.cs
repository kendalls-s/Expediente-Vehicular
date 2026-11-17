namespace MicroServicioBitacoras.Entities;

public class Bitacora
{
    public int Id { get; set; }
    public int VehiculoId { get; set; }
    public int ConductorId { get; set; }
    public int UsuarioId { get; set; }
    public DateTime Fecha { get; set; }
    public decimal LecturaInicial { get; set; }
    public decimal LecturaFinal { get; set; }
    public string Ruta { get; set; } = string.Empty;
    public string? FotoKilometraje { get; set; }
}
