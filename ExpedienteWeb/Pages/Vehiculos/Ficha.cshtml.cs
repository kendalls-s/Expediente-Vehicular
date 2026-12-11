using ExpedienteWeb.Models;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienteWeb.Pages.Vehiculos;

public class FichaModel : BasePageModel
{
    private readonly VehiculosApiClient _veh;
    private readonly ConductoresApiClient _con;
    private readonly MantenimientoApiClient _man;
    private readonly VencimientosApiClient _ven;
    private readonly ILogger<FichaModel> _log;
    public FichaModel(VehiculosApiClient veh, ConductoresApiClient con, MantenimientoApiClient man, VencimientosApiClient ven, ILogger<FichaModel> log)
    { _veh = veh; _con = con; _man = man; _ven = ven; _log = log; }

    public Vehiculo Vehiculo { get; private set; } = new();
    public TipoVehiculo? Tipo { get; private set; }
    public Conductor? Conductor { get; private set; }
    public List<Mantenimiento> Mantenimientos { get; private set; } = new();
    public ILookup<int, Repuesto> Repuestos { get; private set; } = Array.Empty<Repuesto>().ToLookup(r => r.Id);
    public List<Vencimiento> Vencimientos { get; private set; } = new();
    public Dictionary<int, string> TiposVencimiento { get; private set; } = new();
    public List<Sugerencia> Sugerencias { get; private set; } = new();
    public decimal CostoAcumulado { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var v = await _veh.Vehiculos.ObtenerAsync(id);
        if (v is null) return NotFound();
        Vehiculo = v;

        var tTipos = _veh.Tipos.ListarAsync();
        var tMants = _man.Mantenimientos.ListarAsync();
        var tReps = _man.Repuestos.ListarAsync();
        var tPlanes = _man.Planes.ListarAsync();
        var tVenc = _ven.Vencimientos.ListarAsync();
        var tTv = _ven.Tipos.ListarAsync();
        await Task.WhenAll(tTipos, tMants, tReps, tPlanes, tVenc, tTv);

        Tipo = tTipos.Result.FirstOrDefault(t => t.Id == v.TipoVehiculoId);
        var todasMants = tMants.Result;
        Mantenimientos = todasMants.Where(m => m.VehiculoId == id).OrderByDescending(m => m.Fecha).ToList();
        Repuestos = tReps.Result.ToLookup(r => r.MantenimientoId);
        CostoAcumulado = Costos.DeVehiculo(id, todasMants, Repuestos);
        Vencimientos = tVenc.Result.Where(x => x.VehiculoId == id).OrderBy(x => x.FechaVencimiento).ToList();
        TiposVencimiento = tTv.Result.ToDictionary(t => t.Id, t => t.Nombre);
        Sugerencias = PlanesPreventivos.Calcular(v, Tipo, tPlanes.Result, todasMants);

        if (v.ConductorId is int ced)
            Conductor = await _con.Conductores.ObtenerAsync(ced);
        return Page();
    }

    public async Task<IActionResult> OnPostEstadoAsync(int id, string estado)
    {
        if (!EsGestion) return Forbid();
        if (!Catalogos.EstadosVehiculo.Contains(estado)) { Fallo("Estado no válido."); return RedirectToPage(new { id }); }
        var v = await _veh.Vehiculos.ObtenerAsync(id);
        if (v is null) return NotFound();
        v.EstadoVehiculo = estado;
        await _veh.Vehiculos.ActualizarAsync(id, v);
        _log.LogInformation("Estado del vehículo {Id} cambiado a {Estado} por el usuario {Usuario}", id, estado, UsuarioId);
        Exito($"Estado cambiado a «{Formato.Estado(estado)}».");
        return RedirectToPage(new { id });
    }
}
