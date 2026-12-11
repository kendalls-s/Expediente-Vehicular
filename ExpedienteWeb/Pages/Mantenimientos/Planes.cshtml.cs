using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpedienteWeb.Pages.Mantenimientos;

[Authorize(Policy = Policies.Admin)]
public class PlanesModel : BasePageModel
{
    private readonly MantenimientoApiClient _man;
    private readonly VehiculosApiClient _veh;
    public PlanesModel(MantenimientoApiClient man, VehiculosApiClient veh) { _man = man; _veh = veh; }

    public List<PlanMantenimiento> Lista { get; private set; } = new();
    public Dictionary<int, TipoVehiculo> Tipos { get; private set; } = new();
    [BindProperty] public PlanMantenimiento Item { get; set; } = new();
    public SelectList TiposLista => new(Tipos.Values, "Id", "Nombre", Item.TipoVehiculoId);
    public SelectList SistemasLista => new(Catalogos.Sistemas.Select(s => new { Id = s.Key, Nombre = s.Value }), "Id", "Nombre", Item.SistemaId);

    private async Task CargarAsync()
    {
        var tP = _man.Planes.ListarAsync();
        var tT = _veh.Tipos.ListarAsync();
        await Task.WhenAll(tP, tT);
        Lista = tP.Result;
        Tipos = tT.Result.ToDictionary(t => t.Id);
    }

    public async Task OnGetAsync(int? id)
    {
        await CargarAsync();
        if (id is not null) Item = Lista.FirstOrDefault(p => p.Id == id) ?? new();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Clear();
        await CargarAsync();
        Item.Descripcion = Validacion.Limpiar(Item.Descripcion, 200);
        if (!Tipos.ContainsKey(Item.TipoVehiculoId)) ModelState.AddModelError("", "Seleccione el tipo de vehículo.");
        if (!Catalogos.Sistemas.ContainsKey(Item.SistemaId)) ModelState.AddModelError("", "Seleccione el sistema.");
        if (Item.Descripcion.Length == 0) ModelState.AddModelError("", "La descripción es obligatoria.");
        if (Item.IntervaloKm is null && Item.IntervaloHoras is null && Item.IntervaloMeses is null)
            ModelState.AddModelError("", "Indique al menos un intervalo (km, horas o meses).");
        if (Item.IntervaloKm is <= 0 or > 1_000_000 || Item.IntervaloHoras is <= 0 or > 1_000_000 || Item.IntervaloMeses is <= 0 or > 600)
            ModelState.AddModelError("", "Los intervalos deben ser mayores que cero y razonables.");
        if (!ModelState.IsValid) return Page();

        if (Item.Id == 0) await _man.Planes.CrearAsync(Item);
        else await _man.Planes.ActualizarAsync(Item.Id, Item);
        Exito("Plan guardado.");
        return RedirectToPage();
    }
}
