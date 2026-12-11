using ExpedienteWeb.Models;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienteWeb.Pages.Vehiculos;

public class TarjetaModel : BasePageModel
{
    private readonly VehiculosApiClient _veh;
    public TarjetaModel(VehiculosApiClient veh) => _veh = veh;
    public Vehiculo Vehiculo { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var v = await _veh.Vehiculos.ObtenerAsync(id);
        if (v is null) return NotFound();
        Vehiculo = v;
        return Page();
    }
}
