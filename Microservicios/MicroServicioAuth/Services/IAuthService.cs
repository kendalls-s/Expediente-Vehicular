using MicroServicioAuth.Entities;

namespace MicroServicioAuth.Services;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<UsuarioInfo?> ValidarTokenAsync(string token);
}
