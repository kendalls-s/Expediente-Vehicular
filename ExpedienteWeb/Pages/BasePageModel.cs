using ExpedienteWeb.Security;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExpedienteWeb.Pages;

public abstract class BasePageModel : PageModel
{
    protected int UsuarioId => int.TryParse(User.FindFirst(ClaimsApp.UsuarioId)?.Value, out var id) ? id : 0;
    public bool EsGestion => User.IsInRole(Roles.Administrador) || User.IsInRole(Roles.CoordinadorOperativo);
    public bool EsAdmin => User.IsInRole(Roles.Administrador);
    public bool EsOperativo => EsGestion || User.IsInRole(Roles.Funcionario);

    protected void Exito(string mensaje) => TempData["ok"] = mensaje;
    protected void Fallo(string mensaje) => TempData["error"] = mensaje;
}
