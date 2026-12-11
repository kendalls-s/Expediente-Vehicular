using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpedienteWeb.Pages.Bitacoras;

[Authorize(Policy = Policies.Operativo)]
public class NuevaModel : BasePageModel
{
    private readonly BitacorasApiClient _api;
    private readonly VehiculosApiClient _veh;
    private readonly ConductoresApiClient _con;
    private readonly ArchivoService _archivos;
    public NuevaModel(BitacorasApiClient api, VehiculosApiClient veh, ConductoresApiClient con, ArchivoService archivos)
    { _api = api; _veh = veh; _con = con; _archivos = archivos; }

    [BindProperty] public Bitacora Item { get; set; } = new() { Fecha = DateTime.Today };
    [BindProperty] public IFormFile? Foto { get; set; }
    public List<Vehiculo> Vehiculos { get; private set; } = new();
    public Dictionary<int, string> Unidades { get; private set; } = new();
    public SelectList Conductores { get; private set; } = new(Array.Empty<Conductor>());

    private async Task CargarAsync()
    {
        var tV = _veh.Vehiculos.ListarAsync();
        var tT = _veh.Tipos.ListarAsync();
        var tC = _con.Conductores.ListarAsync();
        await Task.WhenAll(tV, tT, tC);
        Vehiculos = tV.Result.Where(v => v.EstadoVehiculo == Catalogos.EstadoVehiculoActivo).OrderBy(v => v.Placa).ToList();
        var tipos = tT.Result.ToDictionary(t => t.Id, t => t.UnidadMedida);
        Unidades = Vehiculos.ToDictionary(v => v.Id, v => tipos.GetValueOrDefault(v.TipoVehiculoId, "km"));
        Conductores = new SelectList(tC.Result.OrderBy(c => c.Nombre).Select(c => new { c.Cedula, Texto = $"{c.Nombre} ({c.Cedula})" }), "Cedula", "Texto", Item.ConductorId);
    }

    public async Task OnGetAsync(int? vehiculoId)
    {
        if (vehiculoId is not null) Item.VehiculoId = vehiculoId.Value;
        await CargarAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Clear();
        var vehiculo = await _veh.Vehiculos.ObtenerAsync(Item.VehiculoId);
        if (vehiculo is null) ModelState.AddModelError("", "Seleccione el vehículo.");
        if (vehiculo is not null && vehiculo.EstadoVehiculo != Catalogos.EstadoVehiculoActivo) ModelState.AddModelError("", "Solo se registran bitácoras de vehículos activos.");
        if (Item.ConductorId <= 0 || await _con.Conductores.ObtenerAsync(Item.ConductorId) is null) ModelState.AddModelError("", "Seleccione el conductor.");
        if (Item.Fecha == default) ModelState.AddModelError("", "La fecha es obligatoria.");
        if (Item.Fecha.Date > DateTime.Today) ModelState.AddModelError("", "La fecha no puede ser futura.");
        Item.Ruta = Validacion.Limpiar(Item.Ruta, 200);
        if (!Validacion.EnRango(Item.LecturaInicial, 0, 100_000_000) || !Validacion.EnRango(Item.LecturaFinal, 0, 100_000_000))
            ModelState.AddModelError("", "Las lecturas no son válidas.");
        if (Item.Ruta.Length == 0) ModelState.AddModelError("", "Indique la ruta o el destino.");
        if (Item.LecturaFinal < Item.LecturaInicial) ModelState.AddModelError("", "La lectura final no puede ser menor que la inicial.");
        if (vehiculo is not null && Item.LecturaInicial < vehiculo.LecturaActual)
            ModelState.AddModelError("", $"La lectura inicial no puede ser menor que la lectura actual del vehículo ({Formato.Numero(vehiculo.LecturaActual)}).");

        try { Item.FotoKilometraje = await _archivos.GuardarAsync(Foto, "bitacoras"); }
        catch (ArchivoInvalidoException ex) { ModelState.AddModelError("", ex.Message); }

        if (!ModelState.IsValid) { await CargarAsync(); return Page(); }

        Item.Id = 0;
        Item.UsuarioId = UsuarioId;
        await _api.Bitacoras.CrearAsync(Item);

        // El servicio de Bitácoras no actualiza el vehículo: lo hace el front (la lectura nunca disminuye).
        if (Item.LecturaFinal > vehiculo!.LecturaActual)
        {
            vehiculo.LecturaActual = Item.LecturaFinal;
            await _veh.Vehiculos.ActualizarAsync(vehiculo.Id, vehiculo);
        }
        Exito("Bitácora registrada y lectura del vehículo actualizada.");
        return RedirectToPage("Index");
    }
}
