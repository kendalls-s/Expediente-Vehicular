namespace ExpedienteWeb.Models;

public class Conductor
{
    public int Cedula { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
}

public class Licencia
{
    public string Id { get; set; } = string.Empty;
    public int Cedula { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string FotoLicencia { get; set; } = string.Empty;
    public DateTime FechaVencimiento { get; set; }
}
