using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienteWeb.Pages.Usuarios;

[Authorize(Policy = Policies.Admin)]
public class PermisosModel : BasePageModel
{
    private readonly UsuariosApiClient _usuarios;
    private readonly PermisosApiClient _permisos;
    private readonly ILogger<PermisosModel> _log;
    public PermisosModel(UsuariosApiClient usuarios, PermisosApiClient permisos, ILogger<PermisosModel> log) { _usuarios = usuarios; _permisos = permisos; _log = log; }

    [BindProperty(SupportsGet = true)] public int Id { get; set; }
    [BindProperty] public List<string> Seleccion { get; set; } = new();

    public Usuario? Cuenta { get; private set; }
    public string Rol { get; private set; } = string.Empty;
    public bool Personalizado { get; private set; }
    public bool EsAdministrador => Rol == Roles.Administrador;

    public async Task<IActionResult> OnGetAsync()
    {
        if (!await CargarCuentaAsync()) return NotFound();
        var propias = await _permisos.ObtenerAsync(Id);
        Personalizado = propias.Count > 0;
        Seleccion = Pantallas.Efectivas(Rol, propias).ToList();
        return Page();
    }

    public async Task<IActionResult> OnPostGuardarAsync()
    {
        if (!await CargarCuentaAsync()) return NotFound();
        if (EsAdministrador) return RedirectToPage(new { id = Id });

        var validas = Seleccion.Where(s => Pantallas.Asignables.Any(a => a.Clave == s)).Distinct().ToList();
        if (validas.Count == 0)
        {
            Fallo("Marque al menos una pantalla, o use «Restablecer según el rol».");
            return RedirectToPage(new { id = Id });
        }
        await _permisos.GuardarAsync(Id, validas);
        _log.LogInformation("Pantallas de la cuenta {Cuenta} cambiadas por el usuario {Admin}: {Pantallas}", Id, UsuarioId, string.Join(",", validas));
        Exito("Pantallas actualizadas. Se aplican la próxima vez que la persona inicie sesión.");
        return RedirectToPage(new { id = Id });
    }

    public async Task<IActionResult> OnPostRestablecerAsync()
    {
        if (!await CargarCuentaAsync()) return NotFound();
        await _permisos.GuardarAsync(Id, Array.Empty<string>());
        _log.LogInformation("Pantallas de la cuenta {Cuenta} restablecidas por el usuario {Admin}", Id, UsuarioId);
        Exito("La cuenta volvió a usar las pantallas de su rol. Se aplica en su próximo inicio de sesión.");
        return RedirectToPage(new { id = Id });
    }

    private async Task<bool> CargarCuentaAsync()
    {
        Cuenta = await _usuarios.Usuarios.ObtenerAsync(Id);
        if (Cuenta is null) return false;
        var roles = await _usuarios.Roles.ListarAsync();
        Rol = roles.FirstOrDefault(r => r.Id == Cuenta.RolId)?.Nombre ?? string.Empty;
        return true;
    }
}
