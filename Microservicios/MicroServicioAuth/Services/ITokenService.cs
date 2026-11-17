using MicroServicioAuth.Entities;

namespace MicroServicioAuth.Services;

public interface ITokenService
{
    (string Token, DateTime Expira) Generar(UsuarioInfo usuario);
    UsuarioInfo? Validar(string token);
}
