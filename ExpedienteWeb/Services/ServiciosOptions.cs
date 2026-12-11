namespace ExpedienteWeb.Services;

public class ServiciosOptions
{
    public string Auth { get; set; } = string.Empty;
    public string Usuarios { get; set; } = string.Empty;
    public string Vehiculos { get; set; } = string.Empty;
    public string Conductores { get; set; } = string.Empty;
    public string Bitacoras { get; set; } = string.Empty;
    public string Mantenimiento { get; set; } = string.Empty;
    public string Vencimientos { get; set; } = string.Empty;
    public string Permisos { get; set; } = string.Empty;

    public IEnumerable<(string Nombre, string Url)> Listar() => new[]
    {
        ("Autenticación", Auth), ("Usuarios", Usuarios), ("Vehículos", Vehiculos),
        ("Conductores", Conductores), ("Bitácoras", Bitacoras),
        ("Mantenimiento", Mantenimiento), ("Vencimientos y alertas", Vencimientos),
        ("Permisos", Permisos)
    };
}
