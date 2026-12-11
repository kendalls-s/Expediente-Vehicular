using ExpedienteWeb.Models;
using ExpedienteWeb.Security;
using ExpedienteWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExpedienteWeb.Pages.Mantenimientos;

public class DetalleModel : BasePageModel
{
    private readonly MantenimientoApiClient _man;
    private readonly VehiculosApiClient _veh;
    private readonly UsuariosApiClient _usu;
    private readonly ArchivoService _archivos;
    private readonly ILogger<DetalleModel> _log;
    private static readonly string[] QuienCubre = { "INS", "Municipalidad", "Tercero" };

    public DetalleModel(MantenimientoApiClient man, VehiculosApiClient veh, UsuariosApiClient usu, ArchivoService archivos, ILogger<DetalleModel> log)
    { _man = man; _veh = veh; _usu = usu; _archivos = archivos; _log = log; }

    public Mantenimiento Orden { get; private set; } = new();
    public Vehiculo? Vehiculo { get; private set; }
    public string Unidad { get; private set; } = "";
    public List<Repuesto> Repuestos { get; private set; } = new();
    public List<Accidente> Accidentes { get; private set; } = new();
    public List<Taller> Talleres { get; private set; } = new();
    public string? Autorizador { get; private set; }
    public decimal CostoTotal => Orden.Costo + Repuestos.Sum(r => r.Costo);
    public bool PermiteRepuestos => Orden.EstadoOrden is Catalogos.OrdenAutorizada or Catalogos.OrdenEnTaller;

    private async Task<bool> CargarAsync(int id)
    {
        var m = await _man.Mantenimientos.ObtenerAsync(id);
        if (m is null) return false;
        Orden = m;
        var tV = _veh.Vehiculos.ObtenerAsync(m.VehiculoId);
        var tTipos = _veh.Tipos.ListarAsync();
        var tR = _man.Repuestos.ListarAsync();
        var tA = _man.Accidentes.ListarAsync();
        var tT = _man.Talleres.ListarAsync();
        await Task.WhenAll(tV, tTipos, tR, tA, tT);
        Vehiculo = tV.Result;
        Unidad = tTipos.Result.FirstOrDefault(t => t.Id == Vehiculo?.TipoVehiculoId)?.UnidadMedida ?? "";
        Repuestos = tR.Result.Where(r => r.MantenimientoId == id).ToList();
        Accidentes = tA.Result.Where(a => a.MantenimientoId == id).OrderBy(a => a.Fecha).ToList();
        Talleres = tT.Result.OrderBy(t => t.Nombre).ToList();
        if (m.AutorizadoPor is int uid)
            Autorizador = (await _usu.Usuarios.ListarAsync()).FirstOrDefault(u => u.Id == uid)?.Nombre;
        return true;
    }

    public async Task<IActionResult> OnGetAsync(int id) => await CargarAsync(id) ? Page() : NotFound();

    // Aplica una transición válida del flujo; el vehículo puede cambiar de estado con ella.
    private async Task<IActionResult> CambiarAsync(int id, string nuevo, Func<Mantenimiento, string?> aplicar, string? estadoVehiculo = null)
    {
        if (!EsGestion) return Forbid();
        var m = await _man.Mantenimientos.ObtenerAsync(id);
        if (m is null) return NotFound();
        if (!FlujoMantenimiento.Permite(m.EstadoOrden, nuevo)) { Fallo($"La orden está «{Formato.Estado(m.EstadoOrden)}»: no se puede pasar a «{Formato.Estado(nuevo)}»."); return RedirectToPage(new { id }); }

        var error = aplicar(m);
        if (error is not null) { Fallo(error); return RedirectToPage(new { id }); }

        m.EstadoOrden = nuevo;
        await _man.Mantenimientos.ActualizarAsync(id, m);
        if (estadoVehiculo is not null && await _veh.Vehiculos.ObtenerAsync(m.VehiculoId) is { } v && v.EstadoVehiculo != "DadoDeBaja")
        {
            v.EstadoVehiculo = estadoVehiculo;
            await _veh.Vehiculos.ActualizarAsync(v.Id, v);
        }
        _log.LogInformation("Orden {Id} pasó a {Estado} por el usuario {Usuario}", id, nuevo, UsuarioId);
        Exito($"Orden «{Formato.Estado(nuevo)}».");
        return RedirectToPage(new { id });
    }

    public Task<IActionResult> OnPostAutorizarAsync(int id) =>
        CambiarAsync(id, Catalogos.OrdenAutorizada, m => { m.AutorizadoPor = UsuarioId; return null; });

    public Task<IActionResult> OnPostRechazarAsync(int id, string? motivo) =>
        CambiarAsync(id, Catalogos.OrdenRechazada, m =>
        {
            if (string.IsNullOrWhiteSpace(motivo)) return "Escriba el motivo del rechazo.";
            m.Resolucion = Validacion.Limpiar(motivo, 500);
            m.AutorizadoPor = UsuarioId;
            return null;
        });

    public async Task<IActionResult> OnPostIngresarAsync(int id, int tallerId)
    {
        if (!EsGestion) return Forbid();
        var existe = tallerId > 0 && await _man.Talleres.ObtenerAsync(tallerId) is not null;
        return await CambiarAsync(id, Catalogos.OrdenEnTaller, m =>
        {
            if (!existe) return "Seleccione el taller.";
            m.TallerId = tallerId;
            return null;
        }, estadoVehiculo: "EnTaller");
    }

    public async Task<IActionResult> OnPostCerrarAsync(int id, decimal costo, string? resolucion, IFormFile? factura)
    {
        if (!EsGestion) return Forbid();
        // El permiso se comprueba ANTES de guardar la factura.
        string? url = null;
        try { url = await _archivos.GuardarAsync(factura, "mantenimientos"); }
        catch (ArchivoInvalidoException ex) { Fallo(ex.Message); return RedirectToPage(new { id }); }

        return await CambiarAsync(id, Catalogos.OrdenCerrada, m =>
        {
            if (!Validacion.EnRango(costo, 1, 10_000_000_000)) return "El costo debe ser mayor que cero y razonable para cerrar la orden.";
            var factUrl = url ?? m.FacturaUrl;
            if (string.IsNullOrEmpty(factUrl)) return "Adjunte la factura electrónica para cerrar la orden.";
            m.Costo = costo;
            m.FacturaUrl = factUrl;
            if (!string.IsNullOrWhiteSpace(resolucion)) m.Resolucion = Validacion.Limpiar(resolucion, 500);
            return null;
        }, estadoVehiculo: Catalogos.EstadoVehiculoActivo);
    }

    public async Task<IActionResult> OnPostRepuestoAsync(int id, string? descripcion, int cantidad, decimal costo)
    {
        if (!EsGestion) return Forbid();
        var m = await _man.Mantenimientos.ObtenerAsync(id);
        if (m is null) return NotFound();
        if (m.EstadoOrden is not (Catalogos.OrdenAutorizada or Catalogos.OrdenEnTaller)) { Fallo("Solo se agregan repuestos a órdenes autorizadas o en taller."); return RedirectToPage(new { id }); }
        descripcion = Validacion.Limpiar(descripcion, 200);
        if (descripcion.Length == 0 || cantidad is <= 0 or > 10_000 || !Validacion.EnRango(costo, 0, 10_000_000_000)) { Fallo("Indique la descripción, una cantidad mayor que cero y un costo válido."); return RedirectToPage(new { id }); }

        await _man.Repuestos.CrearAsync(new Repuesto { MantenimientoId = id, Descripcion = descripcion, Cantidad = cantidad, Costo = costo });
        Exito("Repuesto agregado.");
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostAccidenteAsync(int id, DateTime fecha, string? parte, string? caso, string? cubre, IFormFile? foto)
    {
        if (!EsGestion) return Forbid();
        var m = await _man.Mantenimientos.ObtenerAsync(id);
        if (m is null) return NotFound();
        if (m.EstadoOrden == Catalogos.OrdenRechazada) { Fallo("No se registran accidentes en una orden rechazada."); return RedirectToPage(new { id }); }
        if (fecha.Year < 2000 || fecha.Date > DateTime.Today.AddDays(1)) { Fallo("La fecha del accidente no es válida."); return RedirectToPage(new { id }); }
        if (!string.IsNullOrEmpty(cubre) && !QuienCubre.Contains(cubre)) { Fallo("Valor no válido en «Quién cubre el daño»."); return RedirectToPage(new { id }); }

        string? url = null;
        try { url = await _archivos.GuardarAsync(foto, "accidentes"); }
        catch (ArchivoInvalidoException ex) { Fallo(ex.Message); return RedirectToPage(new { id }); }

        await _man.Accidentes.CrearAsync(new Accidente
        {
            MantenimientoId = id, Fecha = fecha, NumeroParteTransito = Validacion.Limpiar(parte, 30), NumeroCasoIns = Validacion.Limpiar(caso, 30),
            CubreDano = string.IsNullOrEmpty(cubre) ? null : cubre, FotoDanoUrl = url
        });
        Exito("Accidente registrado.");
        return RedirectToPage(new { id });
    }
}
