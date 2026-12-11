using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienteWeb.Pages.Usuarios;

[Authorize(Policy = Policies.Admin)]
public class IndexModel : BasePageModel
{
    private readonly UsuariosApiClient _api;
    public IndexModel(UsuariosApiClient api) => _api = api;

    [BindProperty(SupportsGet = true)] public string? Buscar { get; set; }
    [BindProperty(SupportsGet = true)] public int Pagina { get; set; } = 1;
    public Paginado<Usuario> Lista { get; private set; } = new(Array.Empty<Usuario>(), 1);
    public Dictionary<int, string> Roles { get; private set; } = new();

    public async Task OnGetAsync()
    {
        var tU = _api.Usuarios.ListarAsync();
        var tR = _api.Roles.ListarAsync();
        await Task.WhenAll(tU, tR);
        Roles = tR.Result.ToDictionary(r => r.Id, r => r.Nombre);
        var q = tU.Result.AsEnumerable();
        Buscar = Validacion.Limpiar(Buscar, 50);
        if (Buscar.Length > 0)
            q = q.Where(u => u.Nombre.Contains(Buscar, StringComparison.OrdinalIgnoreCase) || u.Correo.Contains(Buscar, StringComparison.OrdinalIgnoreCase));
        Lista = new Paginado<Usuario>(q.OrderBy(u => u.Nombre), Pagina);
    }
}
