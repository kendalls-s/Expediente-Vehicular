using System.Security.Claims;

namespace ExpedienteWeb.Security;

public record Pantalla(string Clave, string Titulo);

// Pantallas asignables por cuenta. El administrador ve todas; Usuarios y Servicios son solo suyas.
// Sin lista propia, la cuenta usa las de su rol. El Tablero también es asignable.
public static class Pantallas
{
    public const string Tablero = "Tablero";
    public const string Vehiculos = "Vehiculos";
    public const string Conductores = "Conductores";
    public const string Bitacoras = "Bitacoras";
    public const string Mantenimientos = "Mantenimientos";
    public const string Vencimientos = "Vencimientos";
    public const string Reportes = "Reportes";

    public static readonly IReadOnlyList<Pantalla> Asignables = new[]
    {
        new Pantalla(Tablero, "Tablero"),
        new Pantalla(Vehiculos, "Vehículos"),
        new Pantalla(Conductores, "Conductores"),
        new Pantalla(Bitacoras, "Bitácoras"),
        new Pantalla(Mantenimientos, "Mantenimientos"),
        new Pantalla(Vencimientos, "Vencimientos y alertas"),
        new Pantalla(Reportes, "Reportes"),
    };

    private static readonly string[] Todas = Asignables.Select(p => p.Clave).ToArray();

    public static IReadOnlyList<string> PorDefecto(string rol) => rol switch
    {
        Roles.Administrador or Roles.CoordinadorOperativo => Todas,
        Roles.Funcionario => new[] { Vehiculos, Bitacoras, Mantenimientos },
        Roles.Consulta => new[] { Vehiculos, Bitacoras, Mantenimientos, Vencimientos, Reportes },
        _ => Array.Empty<string>()
    };

    public static IReadOnlyList<string> Efectivas(string rol, IEnumerable<string> propias)
    {
        var validas = propias.Where(p => Todas.Contains(p)).Distinct().ToList();
        return validas.Count == 0 ? PorDefecto(rol) : validas;
    }

    public static bool Tiene(ClaimsPrincipal usuario, string clave) =>
        usuario.IsInRole(Roles.Administrador) || usuario.HasClaim(ClaimsApp.Pantalla, clave);

    public static string? DePagina(string? ruta)
    {
        if (string.Equals(ruta, "/Index", StringComparison.OrdinalIgnoreCase)) return Tablero;
        var carpeta = ruta?.Split('/', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        return carpeta is not null && carpeta != Tablero && Todas.Contains(carpeta) ? carpeta : null;
    }
}
