using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpedienteWeb.Pages.Vencimientos;

[Authorize(Policy = Policies.Gestion)]
public class EditarModel : BasePageModel
{
    private readonly VencimientosApiClient _api;
    private readonly VehiculosApiClient _veh;
    private readonly ArchivoService _archivos;
    public EditarModel(VencimientosApiClient api, VehiculosApiClient veh, ArchivoService archivos) { _api = api; _veh = veh; _archivos = archivos; }

    [BindProperty(SupportsGet = true)] public int? Id { get; set; }
    [BindProperty] public Vencimiento Item { get; set; } = new() { FechaEmision = DateTime.Today, FechaVencimiento = DateTime.Today.AddYears(1) };
    [BindProperty] public IFormFile? Archivo { get; set; }
    public bool EsRenovacion { get; private set; }
    public SelectList Vehiculos { get; private set; } = new(Array.Empty<Vehiculo>());
    public SelectList Tipos { get; private set; } = new(Array.Empty<TipoVencimiento>());

    private async Task CargarListasAsync()
    {
        var tV = _veh.Vehiculos.ListarAsync();
        var tT = _api.Tipos.ListarAsync();
        await Task.WhenAll(tV, tT);
        Vehiculos = new SelectList(tV.Result.OrderBy(v => v.Placa).Select(v => new { v.Id, Texto = $"{v.Placa} · {v.Marca} {v.Modelo}" }), "Id", "Texto", Item.VehiculoId);
        Tipos = new SelectList(tT.Result, "Id", "Nombre", Item.TipoVencimientoId);
    }

    public async Task<IActionResult> OnGetAsync(int? vehiculoId, int? tipoId)
    {
        if (Id is not null)
        {
            var v = await _api.Vencimientos.ObtenerAsync(Id.Value);
            if (v is null) return NotFound();
            Item = v;
        }
        else
        {
            if (vehiculoId is not null) Item.VehiculoId = vehiculoId.Value;
            if (tipoId is not null) { Item.TipoVencimientoId = tipoId.Value; EsRenovacion = true; }
        }
        await CargarListasAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Clear();
        Vencimiento? original = Id is null ? null : await _api.Vencimientos.ObtenerAsync(Id.Value);
        if (Id is not null && original is null) return NotFound();

        if (await _veh.Vehiculos.ObtenerAsync(Item.VehiculoId) is null) ModelState.AddModelError("", "Seleccione el vehículo.");
        if ((await _api.Tipos.ListarAsync()).All(t => t.Id != Item.TipoVencimientoId)) ModelState.AddModelError("", "Seleccione el tipo de vencimiento.");
        if (Item.FechaEmision.Year < 2000 || Item.FechaVencimiento.Year < 2000 || Item.FechaVencimiento.Year > 2100)
            ModelState.AddModelError("", "Indique fechas de emisión y vencimiento válidas.");
        if (Item.FechaVencimiento < Item.FechaEmision) ModelState.AddModelError("", "La fecha de vencimiento no puede ser anterior a la de emisión.");

        try { Item.ArchivoUrl = await _archivos.GuardarAsync(Archivo, "vencimientos") ?? original?.ArchivoUrl; }
        catch (ArchivoInvalidoException ex) { ModelState.AddModelError("", ex.Message); }
        if (!ModelState.IsValid) { await CargarListasAsync(); return Page(); }

        if (original is null) { Item.Id = 0; await _api.Vencimientos.CrearAsync(Item); }
        else { Item.Id = original.Id; await _api.Vencimientos.ActualizarAsync(original.Id, Item); }
        Exito("Vencimiento guardado.");
        return RedirectToPage("Index");
    }
}
