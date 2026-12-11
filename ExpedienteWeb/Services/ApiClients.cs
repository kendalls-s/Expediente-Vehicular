using System.Net;
using System.Net.Http.Json;
using ExpedienteWeb.Models;

namespace ExpedienteWeb.Services;

public class AuthApiClient
{
    private readonly HttpClient _http;
    public AuthApiClient(HttpClient http) => _http = http;

    public async Task<LoginResponse?> LoginAsync(string correo, string password, CancellationToken ct = default)
    {
        HttpResponseMessage r;
        try
        {
            r = await _http.PostAsJsonAsync("api/auth/login", new LoginRequest { Correo = correo, Password = password }, ApiJson.Options, ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new ServicioNoDisponibleException("Autenticación", ex);
        }

        using (r)
        {
            if (r.StatusCode == HttpStatusCode.Unauthorized) return null;
            if (r.StatusCode == HttpStatusCode.ServiceUnavailable) throw new ServicioNoDisponibleException("Usuarios");
            if (!r.IsSuccessStatusCode) throw new ApiException(r.StatusCode, await r.Content.ReadAsStringAsync(ct));
            return await r.Content.ReadFromJsonAsync<LoginResponse>(ApiJson.Options, ct);
        }
    }

    public async Task<UsuarioInfo?> ValidarAsync(CancellationToken ct = default)
    {
        using var r = await ApiHttp.EnviarAsync(_http, () => _http.GetAsync("api/auth/validar", ct));
        return await r.Content.ReadFromJsonAsync<UsuarioInfo>(ApiJson.Options, ct);
    }
}

public class UsuariosApiClient
{
    public RecursoApi<Usuario> Usuarios { get; }
    public RecursoApi<Rol> Roles { get; }
    private readonly HttpClient _http;

    public UsuariosApiClient(HttpClient http)
    {
        _http = http;
        Usuarios = new RecursoApi<Usuario>(http, "api/usuarios");
        Roles = new RecursoApi<Rol>(http, "api/roles");
    }

    public async Task<List<Rol>> ListarRolesConTokenAsync(string token, CancellationToken ct = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, "api/roles");
        req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        using var r = await ApiHttp.EnviarAsync(_http, () => _http.SendAsync(req, ct));
        return await r.Content.ReadFromJsonAsync<List<Rol>>(ApiJson.Options, ct) ?? new();
    }
}

public class VehiculosApiClient
{
    public RecursoApi<Vehiculo> Vehiculos { get; }
    public RecursoApi<TipoVehiculo> Tipos { get; }

    public VehiculosApiClient(HttpClient http)
    {
        Vehiculos = new RecursoApi<Vehiculo>(http, "api/vehiculos");
        Tipos = new RecursoApi<TipoVehiculo>(http, "api/tipos-vehiculo");
    }
}

public class ConductoresApiClient
{
    public RecursoApi<Conductor> Conductores { get; }
    public RecursoApi<Licencia> Licencias { get; }

    public ConductoresApiClient(HttpClient http)
    {
        Conductores = new RecursoApi<Conductor>(http, "api/conductores");
        Licencias = new RecursoApi<Licencia>(http, "api/licencias");
    }
}

public class BitacorasApiClient
{
    public RecursoApi<Bitacora> Bitacoras { get; }
    public BitacorasApiClient(HttpClient http) => Bitacoras = new RecursoApi<Bitacora>(http, "api/bitacoras");
}

public class MantenimientoApiClient
{
    public RecursoApi<Mantenimiento> Mantenimientos { get; }
    public RecursoApi<Repuesto> Repuestos { get; }
    public RecursoApi<Accidente> Accidentes { get; }
    public RecursoApi<Taller> Talleres { get; }
    public RecursoApi<PlanMantenimiento> Planes { get; }

    public MantenimientoApiClient(HttpClient http)
    {
        Mantenimientos = new RecursoApi<Mantenimiento>(http, "api/mantenimientos");
        Repuestos = new RecursoApi<Repuesto>(http, "api/repuestos");
        Accidentes = new RecursoApi<Accidente>(http, "api/accidentes");
        Talleres = new RecursoApi<Taller>(http, "api/talleres");
        Planes = new RecursoApi<PlanMantenimiento>(http, "api/planes");
    }
}

public class VencimientosApiClient
{
    public RecursoApi<Vencimiento> Vencimientos { get; }
    public RecursoApi<TipoVencimiento> Tipos { get; }
    public RecursoApi<Alerta> Alertas { get; }

    public VencimientosApiClient(HttpClient http)
    {
        Vencimientos = new RecursoApi<Vencimiento>(http, "api/vencimientos");
        Tipos = new RecursoApi<TipoVencimiento>(http, "api/tipos-vencimiento");
        Alertas = new RecursoApi<Alerta>(http, "api/alertas");
    }
}

public class PermisosApiClient
{
    private readonly HttpClient _http;
    public PermisosApiClient(HttpClient http) => _http = http;

    public async Task<List<string>> ObtenerAsync(int usuarioId, CancellationToken ct = default)
    {
        using var r = await ApiHttp.EnviarAsync(_http, () => _http.GetAsync($"api/permisos/{usuarioId}", ct));
        return await r.Content.ReadFromJsonAsync<List<string>>(ApiJson.Options, ct) ?? new();
    }

    public async Task<List<string>> ObtenerConTokenAsync(int usuarioId, string token, CancellationToken ct = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, $"api/permisos/{usuarioId}");
        req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        using var r = await ApiHttp.EnviarAsync(_http, () => _http.SendAsync(req, ct));
        return await r.Content.ReadFromJsonAsync<List<string>>(ApiJson.Options, ct) ?? new();
    }

    public async Task GuardarAsync(int usuarioId, IEnumerable<string> pantallas, CancellationToken ct = default)
    {
        using var r = await ApiHttp.EnviarAsync(_http, () => _http.PutAsJsonAsync($"api/permisos/{usuarioId}", pantallas, ApiJson.Options, ct));
    }
}
