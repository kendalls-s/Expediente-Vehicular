using System.Security.Claims;
using ExpedienteWeb.Security;

namespace ExpedienteWeb.Navegacion;

public record ItemMenu(string Titulo, string Pagina, string Icono, string[] Roles, bool Disponible, string? Pantalla = null)
{
    public bool VisiblePara(ClaimsPrincipal usuario) =>
        Pantalla is not null ? Pantallas.Tiene(usuario, Pantalla) : Roles.Length == 0 || Roles.Any(usuario.IsInRole);

    public string Raiz => Pagina.Length > 6 && Pagina.EndsWith("/Index", StringComparison.OrdinalIgnoreCase) ? Pagina[..^6] : Pagina;
}

public static class MenuApp
{
    private const string A = Roles.Administrador;
    private const string C = Roles.CoordinadorOperativo;
    private const string F = Roles.Funcionario;
    private const string Q = Roles.Consulta;

    public static readonly IReadOnlyList<ItemMenu> Items = new[]
    {
        new ItemMenu("Tablero",        "/Index",                 "bi-speedometer2",   new[] { A, C },        true, Pantallas.Tablero),
        new ItemMenu("Vehículos",      "/Vehiculos/Index",       "bi-truck-front",    Array.Empty<string>(), true, Pantallas.Vehiculos),
        new ItemMenu("Conductores",    "/Conductores/Index",     "bi-person-vcard",   new[] { A, C },        true, Pantallas.Conductores),
        new ItemMenu("Bitácoras",      "/Bitacoras/Index",       "bi-journal-text",   new[] { A, C, F, Q },  true, Pantallas.Bitacoras),
        new ItemMenu("Mantenimientos", "/Mantenimientos/Index",  "bi-tools",          Array.Empty<string>(), true, Pantallas.Mantenimientos),
        new ItemMenu("Vencimientos",   "/Vencimientos/Index",    "bi-calendar-event", new[] { A, C, Q },     true, Pantallas.Vencimientos),
        new ItemMenu("Reportes",       "/Reportes/Index",        "bi-file-earmark-bar-graph", new[] { A, C, Q }, true, Pantallas.Reportes),
        new ItemMenu("Usuarios",       "/Usuarios/Index",        "bi-people",         new[] { A },           true),
        new ItemMenu("Servicios",      "/Diagnostico",           "bi-hdd-network",    new[] { A },           true),
    };

    public static string? PrimeraDisponible(ClaimsPrincipal usuario) =>
        Items.FirstOrDefault(i => i.Pagina != "/Index" && i.Disponible && i.VisiblePara(usuario))?.Pagina;
}
