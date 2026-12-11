using ExpedienteWeb.Models;
using Microsoft.Extensions.Caching.Memory;

namespace ExpedienteWeb.Services;

// No hay tarea automática: al abrir el tablero se crea una alerta por vencimiento y por día.
public class AlertasService
{
    public const string CacheNoLeidas = "alertas-no-leidas";
    private readonly VencimientosApiClient _api;
    private readonly IMemoryCache _cache;

    public AlertasService(VencimientosApiClient api, IMemoryCache cache) { _api = api; _cache = cache; }

    public async Task GenerarAsync(int usuarioId, List<Vencimiento> vencimientos, List<TipoVencimiento> tipos,
                                   List<Alerta> existentes, Dictionary<int, Vehiculo> vehiculos)
    {
        var hoy = DateTime.Today;
        var creo = false;
        foreach (var v in vencimientos.Where(v => (v.FechaVencimiento.Date - hoy).Days <= 30))
        {
            if (existentes.Any(a => a.VencimientoId == v.Id && a.FechaGenerada.Date == hoy)) continue;
            var tipo = tipos.FirstOrDefault(t => t.Id == v.TipoVencimientoId)?.Nombre ?? "Vencimiento";
            var placa = vehiculos.GetValueOrDefault(v.VehiculoId)?.Placa ?? $"#{v.VehiculoId}";
            var (_, texto) = Semaforo.De(v.FechaVencimiento);
            var nueva = await _api.Alertas.CrearAsync(new Alerta
            {
                UsuarioId = usuarioId, VehiculoId = v.VehiculoId, VencimientoId = v.Id, Tipo = tipo,
                Mensaje = $"{tipo} del vehículo {placa}: {texto.ToLowerInvariant()} ({Formato.Fecha(v.FechaVencimiento)})",
                FechaGenerada = DateTime.Now, Leida = false
            });
            existentes.Add(nueva);
            creo = true;
        }
        if (creo) _cache.Remove(CacheNoLeidas);
    }

    public async Task<int> NoLeidasAsync() =>
    await _cache.GetOrCreateAsync(CacheNoLeidas, async e =>
    {
        e.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60);
        return (await _api.Alertas.ListarAsync()).Count(a => !a.Leida);
    });
}
