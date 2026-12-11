using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienteWeb.Pages.Conductores;

public class FichaModel : BasePageModel
{
    private readonly ConductoresApiClient _con;
    private readonly VehiculosApiClient _veh;
    public FichaModel(ConductoresApiClient con, VehiculosApiClient veh) { _con = con; _veh = veh; }

    public Conductor Conductor { get; private set; } = new();
    public List<Licencia> Licencias { get; private set; } = new();
    public List<Vehiculo> Vehiculos { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(int cedula)
    {
        var c = await _con.Conductores.ObtenerAsync(cedula);
        if (c is null) return NotFound();
        Conductor = c;
        var tL = _con.Licencias.ListarAsync();
        var tV = _veh.Vehiculos.ListarAsync();
        await Task.WhenAll(tL, tV);
        Licencias = tL.Result.Where(l => l.Cedula == cedula).OrderBy(l => l.FechaVencimiento).ToList();
        Vehiculos = tV.Result.Where(v => v.ConductorId == cedula).ToList();
        return Page();
    }
}
