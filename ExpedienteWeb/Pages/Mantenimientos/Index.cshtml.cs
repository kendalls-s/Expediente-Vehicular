using ExpedienteWeb.Models;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpedienteWeb.Pages.Mantenimientos;

public class IndexModel : BasePageModel
{
    private readonly MantenimientoApiClient _man;
    private readonly VehiculosApiClient _veh;
    public IndexModel(MantenimientoApiClient man, VehiculosApiClient veh) { _man = man; _veh = veh; }

    [BindProperty(SupportsGet = true)] public string? Estado { get; set; }
    [BindProperty(SupportsGet = true)] public int? VehiculoId { get; set; }
    [BindProperty(SupportsGet = true)] public int Pagina { get; set; } = 1;

    public Paginado<Mantenimiento> Lista { get; private set; } = new(Array.Empty<Mantenimiento>(), 1);
    public Dictionary<int, Vehiculo> Vehiculos { get; private set; } = new();
    public SelectList VehiculosLista { get; private set; } = new(Array.Empty<Vehiculo>());
    public SelectList EstadosLista => new(Catalogos.EstadosOrden.Select(e => new { Valor = e, Texto = Formato.Estado(e) }), "Valor", "Texto", Estado);
    public int PendientesAutorizar { get; private set; }

    public async Task OnGetAsync()
    {
        var tM = _man.Mantenimientos.ListarAsync();
        var tV = _veh.Vehiculos.ListarAsync();
        await Task.WhenAll(tM, tV);
        Vehiculos = tV.Result.ToDictionary(v => v.Id);
        VehiculosLista = new SelectList(tV.Result.OrderBy(v => v.Placa), "Id", "Placa", VehiculoId);
        PendientesAutorizar = tM.Result.Count(m => m.EstadoOrden == Catalogos.OrdenSolicitada);

        var q = tM.Result.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(Estado)) q = q.Where(m => m.EstadoOrden == Estado);
        if (VehiculoId.HasValue) q = q.Where(m => m.VehiculoId == VehiculoId);
        Lista = new Paginado<Mantenimiento>(q.OrderByDescending(m => m.Fecha).ThenByDescending(m => m.Id), Pagina);
    }
}
