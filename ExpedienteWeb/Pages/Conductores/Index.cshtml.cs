using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienteWeb.Pages.Conductores;

public class IndexModel : BasePageModel
{
    private readonly ConductoresApiClient _api;
    public IndexModel(ConductoresApiClient api) => _api = api;

    [BindProperty(SupportsGet = true)] public string? Buscar { get; set; }
    [BindProperty(SupportsGet = true)] public int Pagina { get; set; } = 1;
    public Paginado<Conductor> Lista { get; private set; } = new(Array.Empty<Conductor>(), 1);
    public ILookup<int, Licencia> Licencias { get; private set; } = Array.Empty<Licencia>().ToLookup(l => l.Cedula);

    public async Task OnGetAsync()
    {
        var tC = _api.Conductores.ListarAsync();
        var tL = _api.Licencias.ListarAsync();
        await Task.WhenAll(tC, tL);
        Licencias = tL.Result.ToLookup(l => l.Cedula);
        var q = tC.Result.AsEnumerable();
        Buscar = Validacion.Limpiar(Buscar, 50);
        if (Buscar.Length > 0)
            q = q.Where(c => c.Nombre.Contains(Buscar, StringComparison.OrdinalIgnoreCase) || c.Cedula.ToString().Contains(Buscar));
        Lista = new Paginado<Conductor>(q.OrderBy(c => c.Nombre), Pagina);
    }
}
