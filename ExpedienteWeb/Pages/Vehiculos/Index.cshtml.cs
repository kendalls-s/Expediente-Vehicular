using ExpedienteWeb.Security;
using ExpedienteWeb.Models;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpedienteWeb.Pages.Vehiculos;

public class IndexModel : BasePageModel
{
    private readonly VehiculosApiClient _veh;
    private readonly ConductoresApiClient _con;
    public IndexModel(VehiculosApiClient veh, ConductoresApiClient con) { _veh = veh; _con = con; }

    [BindProperty(SupportsGet = true)] public string? Placa { get; set; }
    [BindProperty(SupportsGet = true)] public int? TipoId { get; set; }
    [BindProperty(SupportsGet = true)] public string? Estado { get; set; }
    [BindProperty(SupportsGet = true)] public int Pagina { get; set; } = 1;

    public Paginado<Vehiculo> Lista { get; private set; } = new(Array.Empty<Vehiculo>(), 1);
    public Dictionary<int, TipoVehiculo> Tipos { get; private set; } = new();
    public Dictionary<int, Conductor> Conductores { get; private set; } = new();
    public SelectList TiposLista { get; private set; } = new(Array.Empty<TipoVehiculo>());
    public SelectList EstadosLista => new(Catalogos.EstadosVehiculo.Select(e => new { Valor = e, Texto = Formato.Estado(e) }), "Valor", "Texto", Estado);

    public async Task OnGetAsync()
    {
        var tVeh = _veh.Vehiculos.ListarAsync();
        var tTipos = _veh.Tipos.ListarAsync();
        var tCon = _con.Conductores.ListarAsync();
        await Task.WhenAll(tVeh, tTipos, tCon);

        Tipos = tTipos.Result.ToDictionary(t => t.Id);
        Conductores = tCon.Result.ToDictionary(c => c.Cedula);
        TiposLista = new SelectList(tTipos.Result, "Id", "Nombre", TipoId);

        var q = tVeh.Result.AsEnumerable();
        Placa = Validacion.Limpiar(Placa, 10);
        if (Placa.Length > 0) q = q.Where(v => v.Placa.Contains(Placa, StringComparison.OrdinalIgnoreCase));
        if (TipoId.HasValue) q = q.Where(v => v.TipoVehiculoId == TipoId);
        if (!string.IsNullOrWhiteSpace(Estado)) q = q.Where(v => v.EstadoVehiculo == Estado);
        Lista = new Paginado<Vehiculo>(q.OrderBy(v => v.Placa), Pagina);
    }
}
