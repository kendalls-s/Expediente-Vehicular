using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;

namespace ExpedienteWeb.Pages.Vencimientos;

public class IndexModel : BasePageModel
{
    private readonly VencimientosApiClient _api;
    private readonly VehiculosApiClient _veh;
    private readonly IMemoryCache _cache;
    public IndexModel(VencimientosApiClient api, VehiculosApiClient veh, IMemoryCache cache) { _api = api; _veh = veh; _cache = cache; }

    [BindProperty(SupportsGet = true)] public int? TipoId { get; set; }
    [BindProperty(SupportsGet = true)] public int? VehiculoId { get; set; }
    [BindProperty(SupportsGet = true)] public string? Situacion { get; set; }
    [BindProperty(SupportsGet = true)] public int Pagina { get; set; } = 1;
    [BindProperty(SupportsGet = true)] public string? Tab { get; set; }

    public bool VerAlertas => string.Equals(Tab, "alertas", StringComparison.OrdinalIgnoreCase);
    public List<Alerta> Alertas { get; private set; } = new();

    public Paginado<Vencimiento> Lista { get; private set; } = new(Array.Empty<Vencimiento>(), 1);
    public Dictionary<int, Vehiculo> Vehiculos { get; private set; } = new();
    public Dictionary<int, string> Tipos { get; private set; } = new();
    public SelectList TiposLista { get; private set; } = new(Array.Empty<TipoVencimiento>());
    public SelectList VehiculosLista { get; private set; } = new(Array.Empty<Vehiculo>());

    public async Task OnGetAsync()
    {
        var tV = _api.Vencimientos.ListarAsync();
        var tT = _api.Tipos.ListarAsync();
        var tVeh = _veh.Vehiculos.ListarAsync();
        var tA = _api.Alertas.ListarAsync();
        await Task.WhenAll(tV, tT, tVeh, tA);
        Alertas = tA.Result.OrderBy(a => a.Leida).ThenByDescending(a => a.FechaGenerada).Take(200).ToList();
        Vehiculos = tVeh.Result.ToDictionary(v => v.Id);
        Tipos = tT.Result.ToDictionary(t => t.Id, t => t.Nombre);
        TiposLista = new SelectList(tT.Result, "Id", "Nombre", TipoId);
        VehiculosLista = new SelectList(tVeh.Result.OrderBy(v => v.Placa), "Id", "Placa", VehiculoId);

        var q = tV.Result.AsEnumerable();
        if (TipoId.HasValue) q = q.Where(v => v.TipoVencimientoId == TipoId);
        if (VehiculoId.HasValue) q = q.Where(v => v.VehiculoId == VehiculoId);
        q = Situacion switch
        {
            "vencido" => q.Where(v => Semaforo.De(v.FechaVencimiento).Clase == "sem-vencido"),
            "pronto" => q.Where(v => Semaforo.De(v.FechaVencimiento).Clase == "sem-pronto"),
            "vigente" => q.Where(v => Semaforo.De(v.FechaVencimiento).Clase == "sem-ok"),
            _ => q
        };
        Lista = new Paginado<Vencimiento>(q.OrderBy(v => v.FechaVencimiento), Pagina);
    }

    public async Task<IActionResult> OnPostLeidaAsync(int id)
    {
        var a = await _api.Alertas.ObtenerAsync(id);
        if (a is not null && !a.Leida) { a.Leida = true; await _api.Alertas.ActualizarAsync(id, a); }
        _cache.Remove(AlertasService.CacheNoLeidas);
        return RedirectToPage(new { tab = "alertas" });
    }

    public async Task<IActionResult> OnPostTodasAsync()
    {
        foreach (var a in (await _api.Alertas.ListarAsync()).Where(a => !a.Leida))
        {
            a.Leida = true;
            await _api.Alertas.ActualizarAsync(a.Id, a);
        }
        _cache.Remove(AlertasService.CacheNoLeidas);
        Exito("Todas las alertas quedaron como leídas.");
        return RedirectToPage(new { tab = "alertas" });
    }
}
