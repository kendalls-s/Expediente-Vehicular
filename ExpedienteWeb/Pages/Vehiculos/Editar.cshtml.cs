using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpedienteWeb.Pages.Vehiculos;

[Authorize(Policy = Policies.Gestion)]
public class EditarModel : BasePageModel
{
    private readonly VehiculosApiClient _api;
    private readonly ConductoresApiClient _con;
    private readonly ArchivoService _archivos;
    public EditarModel(VehiculosApiClient api, ConductoresApiClient con, ArchivoService archivos) { _api = api; _con = con; _archivos = archivos; }

    [BindProperty(SupportsGet = true)] public int? Id { get; set; }
    [BindProperty] public Vehiculo Item { get; set; } = new();
    [BindProperty] public IFormFile? Foto { get; set; }
    public SelectList Tipos { get; private set; } = new(Array.Empty<TipoVehiculo>());
    public SelectList Conductores { get; private set; } = new(Array.Empty<Conductor>());

    private async Task CargarListasAsync()
    {
        var t = _api.Tipos.ListarAsync();
        var c = _con.Conductores.ListarAsync();
        await Task.WhenAll(t, c);
        Tipos = new SelectList(t.Result, "Id", "Nombre", Item.TipoVehiculoId);
        Conductores = new SelectList(c.Result.Select(x => new { x.Cedula, Texto = $"{x.Nombre} ({x.Cedula})" }), "Cedula", "Texto", Item.ConductorId);
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (Id is not null)
        {
            var v = await _api.Vehiculos.ObtenerAsync(Id.Value);
            if (v is null) return NotFound();
            Item = v;
        }
        await CargarListasAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Clear();
        Item.Placa = Validacion.Limpiar(Item.Placa, 10).ToUpperInvariant();
        Item.Marca = Validacion.Limpiar(Item.Marca, 50);
        Item.Modelo = Validacion.Limpiar(Item.Modelo, 50);
        Item.CarpetaOnedrive = Validacion.Limpiar(Item.CarpetaOnedrive, 300);
        if (Item.CarpetaOnedrive.Length == 0) Item.CarpetaOnedrive = null;
        var tiposValidos = await _api.Tipos.ListarAsync();
        var conductoresValidos = await _con.Conductores.ListarAsync();

        var todos = await _api.Vehiculos.ListarAsync();
        Vehiculo? original = Id is null ? null : todos.FirstOrDefault(v => v.Id == Id);
        if (Id is not null && original is null) return NotFound();

        if (!System.Text.RegularExpressions.Regex.IsMatch(Item.Placa, "^[A-Z0-9-]{1,10}$")) ModelState.AddModelError("", "La placa solo puede tener letras, números y guion.");
        else if (todos.Any(v => v.Id != Id && v.Placa.Equals(Item.Placa, StringComparison.OrdinalIgnoreCase)))
            ModelState.AddModelError("", $"Ya existe un vehículo con la placa {Item.Placa}.");
        if (!tiposValidos.Any(t => t.Id == Item.TipoVehiculoId)) ModelState.AddModelError("", "Seleccione el tipo de vehículo.");
        if (Item.ConductorId is int ced && !conductoresValidos.Any(c => c.Cedula == ced)) ModelState.AddModelError("", "El conductor seleccionado no existe.");
        if (Item.CarpetaOnedrive is not null && !Validacion.EsUrlWeb(Item.CarpetaOnedrive)) ModelState.AddModelError("", "El enlace de OneDrive debe empezar con http:// o https://.");
        if (Item.Marca.Length == 0 || Item.Modelo.Length == 0) ModelState.AddModelError("", "La marca y el modelo son obligatorios.");
        if (Item.Anio < 1950 || Item.Anio > DateTime.Today.Year + 1) ModelState.AddModelError("", "El año del vehículo no es válido.");
        if (Item.CantidadRuedas is <= 0 or > 50) ModelState.AddModelError("", "La cantidad de ruedas no es válida.");
        if (Item.CapacidadCargaKg is < 0 or > 1_000_000) ModelState.AddModelError("", "La capacidad de carga no es válida.");
        if (!Validacion.EnRango(Item.LecturaActual, 0, 100_000_000)) ModelState.AddModelError("", "La lectura no es válida.");
        if (original is not null && Item.LecturaActual < original.LecturaActual)
            ModelState.AddModelError("", $"La lectura actual nunca puede disminuir (actual: {Formato.Numero(original.LecturaActual)}).");

        try { Item.FotoUrl = await _archivos.GuardarAsync(Foto, "vehiculos") ?? original?.FotoUrl; }
        catch (ArchivoInvalidoException ex) { ModelState.AddModelError("", ex.Message); }

        if (!ModelState.IsValid) { await CargarListasAsync(); return Page(); }

        if (original is null)
        {
            Item.EstadoVehiculo = Catalogos.EstadoVehiculoActivo;
            var creado = await _api.Vehiculos.CrearAsync(Item);
            if (creado.Id > 0)
            {
                creado.CodigoQr = $"/Vehiculos/Ficha/{creado.Id}";
                await _api.Vehiculos.ActualizarAsync(creado.Id, creado);
            }
            Exito($"Vehículo {Item.Placa} creado.");
            return RedirectToPage("Ficha", new { id = creado.Id });
        }

        Item.Id = original.Id;
        // El estado solo se cambia desde la ficha, con confirmación.
        Item.EstadoVehiculo = original.EstadoVehiculo;
        Item.CodigoQr = original.CodigoQr;
        await _api.Vehiculos.ActualizarAsync(original.Id, Item);
        Exito("Cambios guardados.");
        return RedirectToPage("Ficha", new { id = original.Id });
    }
}
