using System.Security.Cryptography;
using System.Text;
using MicroServicioAuth.Entities;
using MicroServicioAuth.Repository;

namespace MicroServicioAuth.Services;

public class AuthService : IAuthService
{
    private readonly SesionRepository _sesiones;
    private readonly IUsuariosClient _usuarios;
    private readonly ITokenService _tokens;

    public AuthService(SesionRepository sesiones, IUsuariosClient usuarios, ITokenService tokens)
    {
        _sesiones = sesiones;
        _usuarios = usuarios;
        _tokens = tokens;
    }

    // Usuarios verifica las credenciales; Auth emite el token y guarda la sesión
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var usuario = await _usuarios.VerificarCredencialesAsync(request.Correo, request.Password);
        if (usuario is null)
            return null;

        var (token, expira) = _tokens.Generar(usuario);

        await _sesiones.CreateAsync(new Sesion
        {
            UsuarioId = usuario.Id,
            TokenHash = Hash(token),
            FechaExpiracion = expira,
            Estado = "Activa",
            FechaCreacion = DateTime.UtcNow
        });

        return new LoginResponse { Token = token, FechaExpiracion = expira, Usuario = usuario };
    }

    // Token válido = firma/vencimiento correctos + sesión existente, Activa y vigente
    public async Task<UsuarioInfo?> ValidarTokenAsync(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var usuario = _tokens.Validar(token);
        if (usuario is null)
            return null;

        var sesion = await _sesiones.GetByTokenHashAsync(Hash(token));
        if (sesion is null || sesion.Estado != "Activa" || sesion.FechaExpiracion <= DateTime.UtcNow)
            return null;

        return usuario;
    }

    private static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();
}
