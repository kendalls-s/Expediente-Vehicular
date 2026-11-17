using System.Net.Http.Headers;

namespace MicroServicioMantenimiento.Services;

public class AuthClient : IAuthClient
{
    private readonly HttpClient _http;
    private readonly IConfiguration _configuration;

    public AuthClient(HttpClient http, IConfiguration configuration)
    {
        _http = http;
        _configuration = configuration;
    }

    // Le pregunta a MicroServicioAuth (GET /api/auth/validar) si el token es válido
    public async Task<bool> ValidarTokenAsync(string token)
    {
        var baseUrl = _configuration["Services:Auth"]
            ?? throw new InvalidOperationException("Services:Auth not found in appsettings.json.");

        using var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl.TrimEnd('/')}/api/auth/validar");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _http.SendAsync(request);
        return response.IsSuccessStatusCode;
    }
}
