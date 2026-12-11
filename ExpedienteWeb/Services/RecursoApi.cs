using System.Net;
using System.Net.Http.Json;

namespace ExpedienteWeb.Services;

// Sin DELETE a propósito: los registros se desactivan o anulan para conservar la trazabilidad.
public class RecursoApi<T> where T : class
{
    private readonly HttpClient _http;
    private readonly string _ruta;

    public RecursoApi(HttpClient http, string ruta)
    {
        _http = http;
        _ruta = ruta.Trim('/');
    }

    private string Ruta(object id) => $"{_ruta}/{Uri.EscapeDataString(id.ToString() ?? string.Empty)}";

    public async Task<List<T>> ListarAsync(CancellationToken ct = default)
    {
        using var r = await ApiHttp.EnviarAsync(_http, () => _http.GetAsync(_ruta, ct));
        return await r.Content.ReadFromJsonAsync<List<T>>(ApiJson.Options, ct) ?? new List<T>();
    }

    public async Task<T?> ObtenerAsync(object id, CancellationToken ct = default)
    {
        using var r = await ApiHttp.EnviarAsync(_http, () => _http.GetAsync(Ruta(id), ct), permitir404: true);
        if (r.StatusCode == HttpStatusCode.NotFound) return null;
        return await r.Content.ReadFromJsonAsync<T>(ApiJson.Options, ct);
    }

    public async Task<T> CrearAsync(T item, CancellationToken ct = default)
    {
        using var r = await ApiHttp.EnviarAsync(_http, () => _http.PostAsJsonAsync(_ruta, item, ApiJson.Options, ct));
        return await r.Content.ReadFromJsonAsync<T>(ApiJson.Options, ct) ?? item;
    }

    public async Task<bool> ActualizarAsync(object id, T item, CancellationToken ct = default)
    {
        using var r = await ApiHttp.EnviarAsync(_http, () => _http.PutAsJsonAsync(Ruta(id), item, ApiJson.Options, ct), permitir404: true);
        return r.StatusCode != HttpStatusCode.NotFound;
    }
}
