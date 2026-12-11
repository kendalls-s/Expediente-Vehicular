using Microsoft.Extensions.Caching.Memory;

namespace ExpedienteWeb.Security;

// Bloquea un correo 15 minutos tras 5 intentos fallidos seguidos.
public class IntentosLogin
{
    private const int MaxFallos = 5;
    private static readonly TimeSpan Bloqueo = TimeSpan.FromMinutes(15);
    private readonly IMemoryCache _cache;

    public IntentosLogin(IMemoryCache cache) => _cache = cache;

    private static string Clave(string correo) => "login-fallos:" + correo.Trim().ToLowerInvariant();

    public bool Bloqueado(string correo) => _cache.TryGetValue<int>(Clave(correo), out var n) && n >= MaxFallos;

    public void RegistrarFallo(string correo)
    {
        _cache.TryGetValue<int>(Clave(correo), out var n);
        _cache.Set(Clave(correo), n + 1, Bloqueo);
    }

    public void Limpiar(string correo) => _cache.Remove(Clave(correo));
}
