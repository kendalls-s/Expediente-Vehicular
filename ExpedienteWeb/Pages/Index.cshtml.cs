using ExpedienteWeb.Models;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExpedienteWeb.Pages;

public class IndexModel : BasePageModel
{
    private readonly VehiculosApiClient _veh;
    private readonly MantenimientoApiClient _man;
    private readonly VencimientosApiClient _ven;
    private readonly ConductoresApiClient _con;
    private readonly AlertasService _alertas;
    private readonly ILogger<IndexModel> _log;

    public IndexModel(VehiculosApiClient veh, MantenimientoApiClient man, VencimientosApiClient ven,
                      ConductoresApiClient con, AlertasService alertas, ILogger<IndexModel> log)
    { _veh = veh; _man = man; _ven = ven; _con = con; _alertas = alertas; _log = log; }

    public Dictionary<string, int> PorEstado { get; private set; } = new();
    public int TotalVehiculos { get; private set; }
    public int Vencidos { get; private set; }
    public int PorVencer { get; private set; }
    public int LicenciasPorVencer { get; private set; }
    public int PendientesAutorizar { get; private set; }
    public List<(Vencimiento V, string Tipo, string Placa)> Proximos { get; private set; } = new();
    public List<Alerta> AlertasRecientes { get; private set; } = new();
    public string[] MesesEtiquetas { get; private set; } = Array.Empty<string>();
    public decimal[] GastoMensual { get; private set; } = Array.Empty<decimal>();
    public decimal Preventivo { get; private set; }
    public decimal Correctivo { get; private set; }
    public decimal Predictivo { get; private set; }

    public async Task OnGetAsync()
    {
        var tVeh = _veh.Vehiculos.ListarAsync();
        var tMan = _man.Mantenimientos.ListarAsync();
        var tRep = _man.Repuestos.ListarAsync();
        var tVen = _ven.Vencimientos.ListarAsync();
        var tTip = _ven.Tipos.ListarAsync();
        var tAle = _ven.Alertas.ListarAsync();
        await Task.WhenAll(tVeh, tMan, tRep, tVen, tTip, tAle);

        var vehiculos = tVeh.Result;
        var porId = vehiculos.ToDictionary(v => v.Id);
        TotalVehiculos = vehiculos.Count;
        PorEstado = Catalogos.EstadosVehiculo.ToDictionary(e => e, e => vehiculos.Count(v => v.EstadoVehiculo == e));

        var vigentes = tVen.Result.GroupBy(v => (v.VehiculoId, v.TipoVencimientoId))
                                  .Select(g => g.OrderByDescending(v => v.FechaVencimiento).First()).ToList();
        var tipos = tTip.Result.ToDictionary(t => t.Id, t => t.Nombre);
        var hoy = DateTime.Today;
        Vencidos = vigentes.Count(v => v.FechaVencimiento.Date < hoy);
        PorVencer = vigentes.Count(v => v.FechaVencimiento.Date >= hoy && (v.FechaVencimiento.Date - hoy).Days <= 30);
        Proximos = vigentes.Where(v => (v.FechaVencimiento.Date - hoy).Days <= 30).OrderBy(v => v.FechaVencimiento).Take(8)
            .Select(v => (v, tipos.GetValueOrDefault(v.TipoVencimientoId, "—"), porId.GetValueOrDefault(v.VehiculoId)?.Placa ?? "#" + v.VehiculoId)).ToList();

        var reps = tRep.Result.ToLookup(r => r.MantenimientoId);
        var cerradas = tMan.Result.Where(m => m.EstadoOrden == Catalogos.OrdenCerrada).ToList();
        PendientesAutorizar = tMan.Result.Count(m => m.EstadoOrden == Catalogos.OrdenSolicitada);
        Preventivo = cerradas.Where(m => m.Tipo == "Preventivo").Sum(m => Costos.DeMantenimiento(m, reps));
        Correctivo = cerradas.Where(m => m.Tipo == "Correctivo").Sum(m => Costos.DeMantenimiento(m, reps));
        Predictivo = cerradas.Where(m => m.Tipo == "Predictivo").Sum(m => Costos.DeMantenimiento(m, reps));

        var meses = Enumerable.Range(0, 6).Select(i => new DateTime(hoy.Year, hoy.Month, 1).AddMonths(i - 5)).ToList();
        MesesEtiquetas = meses.Select(Formato.Mes).ToArray();
        GastoMensual = meses.Select(m => cerradas.Where(c => c.Fecha.Year == m.Year && c.Fecha.Month == m.Month).Sum(c => Costos.DeMantenimiento(c, reps))).ToArray();

        var alertas = tAle.Result;
        // Las alertas se generan al abrir el tablero. Las licencias son datos personales: solo Administrador y Coordinador.
        if (EsGestion)
        {
            try { await _alertas.GenerarAsync(UsuarioId, vigentes, tTip.Result, alertas, porId); }
            catch (Exception ex) when (ex is ApiException or ServicioNoDisponibleException)
            { _log.LogWarning(ex, "No se pudieron generar las alertas del día."); }

            try { LicenciasPorVencer = (await _con.Licencias.ListarAsync()).Count(l => (l.FechaVencimiento.Date - hoy).Days <= 30); }
            catch (Exception ex) when (ex is ApiException or ServicioNoDisponibleException) { }
        }
        AlertasRecientes = alertas.Where(a => !a.Leida).OrderByDescending(a => a.FechaGenerada).Take(5).ToList();
    }
}
