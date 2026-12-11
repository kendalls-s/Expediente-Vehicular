using ExpedienteWeb.Models;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpedienteWeb.Pages.Bitacoras;

public class IndexModel : BasePageModel
{
    private readonly BitacorasApiClient _api;
    private readonly VehiculosApiClient _veh;
    private readonly ConductoresApiClient _con;
    public IndexModel(BitacorasApiClient api, VehiculosApiClient veh, ConductoresApiClient con) { _api = api; _veh = veh; _con = con; }

    [BindProperty(SupportsGet = true)] public int? VehiculoId { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? Desde { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? Hasta { get; set; }
    [BindProperty(SupportsGet = true)] public int Pagina { get; set; } = 1;

    public Paginado<Bitacora> Lista { get; private set; } = new(Array.Empty<Bitacora>(), 1);
    public Dictionary<int, Vehiculo> Vehiculos { get; private set; } = new();
    public Dictionary<int, Conductor> Conductores { get; private set; } = new();
    public SelectList VehiculosLista { get; private set; } = new(Array.Empty<Vehiculo>());

    public async Task OnGetAsync()
    {
        var tB = _api.Bitacoras.ListarAsync();
        var tV = _veh.Vehiculos.ListarAsync();
        var tC = _con.Conductores.ListarAsync();
        await Task.WhenAll(tB, tV, tC);
        Vehiculos = tV.Result.ToDictionary(v => v.Id);
        // Datos personales: los nombres de conductores solo se muestran a Administrador y Coordinador.
        Conductores = EsGestion ? tC.Result.ToDictionary(c => c.Cedula) : new();
        VehiculosLista = new SelectList(tV.Result.OrderBy(v => v.Placa), "Id", "Placa", VehiculoId);

        var q = tB.Result.AsEnumerable();
        if (VehiculoId.HasValue) q = q.Where(b => b.VehiculoId == VehiculoId);
        if (Desde.HasValue) q = q.Where(b => b.Fecha.Date >= Desde.Value.Date);
        if (Hasta.HasValue) q = q.Where(b => b.Fecha.Date <= Hasta.Value.Date);
        Lista = new Paginado<Bitacora>(q.OrderByDescending(b => b.Fecha).ThenByDescending(b => b.Id), Pagina);
    }
}
