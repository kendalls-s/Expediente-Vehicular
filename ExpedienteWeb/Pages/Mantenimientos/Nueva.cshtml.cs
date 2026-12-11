using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpedienteWeb.Pages.Mantenimientos;

[Authorize(Policy = Policies.Operativo)]
public class NuevaModel : BasePageModel
{
    private readonly MantenimientoApiClient _man;
    private readonly VehiculosApiClient _veh;
    public NuevaModel(MantenimientoApiClient man, VehiculosApiClient veh) { _man = man; _veh = veh; }

    [BindProperty] public Mantenimiento Item { get; set; } = new() { Fecha = DateTime.Today };
    public SelectList Vehiculos { get; private set; } = new(Array.Empty<Vehiculo>());
    public SelectList Sistemas => new(Catalogos.Sistemas.Select(s => new { Id = s.Key, Nombre = s.Value }), "Id", "Nombre", Item.SistemaId);

    private async Task CargarAsync()
    {
        var v = (await _veh.Vehiculos.ListarAsync()).Where(x => x.EstadoVehiculo != "DadoDeBaja").OrderBy(x => x.Placa);
        Vehiculos = new SelectList(v.Select(x => new { x.Id, Texto = $"{x.Placa} · {x.Marca} {x.Modelo}" }), "Id", "Texto", Item.VehiculoId);
    }

    public async Task OnGetAsync(int? vehiculoId)
    {
        if (vehiculoId is not null)
        {
            Item.VehiculoId = vehiculoId.Value;
            Item.Lectura = (await _veh.Vehiculos.ObtenerAsync(vehiculoId.Value))?.LecturaActual ?? 0;
        }
        await CargarAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Clear();
        var vehiculo = await _veh.Vehiculos.ObtenerAsync(Item.VehiculoId);
        if (vehiculo is null) ModelState.AddModelError("", "Seleccione el vehículo.");
        if (!Catalogos.Sistemas.ContainsKey(Item.SistemaId)) ModelState.AddModelError("", "Seleccione el sistema del vehículo.");
        if (!Catalogos.TiposMantenimiento.Contains(Item.Tipo)) ModelState.AddModelError("", "Seleccione el tipo de mantenimiento.");
        Item.Descripcion = Validacion.Limpiar(Item.Descripcion, 1000);
        if (Item.Descripcion.Length == 0) ModelState.AddModelError("", "Describa el trabajo solicitado.");
        if (Item.Fecha.Year < 2000 || Item.Fecha.Date > DateTime.Today.AddDays(1)) ModelState.AddModelError("", "La fecha no es válida.");
        if (!Validacion.EnRango(Item.Lectura, 0, 100_000_000)) ModelState.AddModelError("", "La lectura no es válida.");
        if (!ModelState.IsValid) { await CargarAsync(); return Page(); }

        Item.Id = 0;
        Item.EstadoOrden = Catalogos.OrdenSolicitada;
        Item.TallerId = null;
        Item.AutorizadoPor = null;
        Item.Costo = 0;
        Item.FacturaUrl = null;
        Item.Resolucion = null;
        var creado = await _man.Mantenimientos.CrearAsync(Item);
        Exito("Solicitud registrada. Queda pendiente de autorización.");
        return RedirectToPage("Detalle", new { id = creado.Id });
    }
}
