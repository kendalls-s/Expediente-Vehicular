using System.Net;
using System.Net.Http.Json;
using MicroServicioAuth.Entities;

namespace MicroServicioAuth.Services;

public class UsuariosClient : IUsuariosClient
{
    private readonly HttpClient _http;
    private readonly IConfiguration _configuration;

    public UsuariosClient(HttpClient http, IConfiguration configuration)
    {
        _http = http;
        _configuration = configuration;
    }

    // Llama a MicroServicioUsuarios (POST /api/usuarios/verificar), el único endpoint de Usuarios sin token.
    // Devuelve null si el correo o la contraseña no son correctos (o el usuario está inactivo).
    public async Task<UsuarioInfo?> VerificarCredencialesAsync(string correo, string password)
    {
        var baseUrl = _configuration["Services:Usuarios"]
            ?? throw new InvalidOperationException("Services:Usuarios not found in appsettings.json.");

        var response = await _http.PostAsJsonAsync(
            $"{baseUrl.TrimEnd('/')}/api/usuarios/verificar",
            new { Correo = correo, Password = password });

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UsuarioInfo>();
    }
}
