using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using MicroServicioAuth.Entities;

namespace MicroServicioAuth.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private SymmetricSecurityKey ObtenerClave()
    {
        var clave = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key not found in appsettings.json.");
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave));
    }
    public (string Token, DateTime Expira) Generar(UsuarioInfo usuario)
{
    const int minutos = 15;

    var ahora = DateTime.SpecifyKind(
        DateTime.Now,
        DateTimeKind.Unspecified);

    var expira = ahora.AddMinutes(minutos);

    expira = new DateTime(
        expira.Year,
        expira.Month,
        expira.Day,
        expira.Hour,
        expira.Minute,
        expira.Second);

    var claims = new[]
    {
        new Claim("usuarioId", usuario.Id.ToString()),
        new Claim("rolId", usuario.RolId.ToString()),
        new Claim("nombre", usuario.Nombre),
        new Claim("correo", usuario.Correo)
    };

    var jwt = new JwtSecurityToken(
        issuer: _configuration["Jwt:Issuer"],
        audience: _configuration["Jwt:Audience"],
        claims: claims,
        notBefore: ahora,
        expires: expira,
        signingCredentials: new SigningCredentials(
            ObtenerClave(),
            SecurityAlgorithms.HmacSha256));

    Console.WriteLine($"Ahora : {ahora:yyyy-MM-dd HH:mm:ss}");
    Console.WriteLine($"Expira: {expira:yyyy-MM-dd HH:mm:ss}");

    return (
        new JwtSecurityTokenHandler().WriteToken(jwt),
        expira
    );
}

    // Revisa firma, emisor, audiencia y vencimiento. Devuelve los datos del usuario o null.
    public UsuarioInfo? Validar(string token)
    {
        try
        {
            var parametros = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = ObtenerClave(),
                ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
                ValidateIssuer = true,
                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _configuration["Jwt:Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            var principal = new JwtSecurityTokenHandler().ValidateToken(token, parametros, out _);

            return new UsuarioInfo
            {
                Id = int.Parse(principal.FindFirst("usuarioId")!.Value),
                RolId = int.Parse(principal.FindFirst("rolId")!.Value),
                Nombre = principal.FindFirst("nombre")?.Value ?? string.Empty,
                Correo = principal.FindFirst("correo")?.Value ?? string.Empty,
                Activo = true
            };
        }
        catch (Exception)
        {
            // firma inválida, token vencido, mal formado...
            return null;
        }
    }
}
