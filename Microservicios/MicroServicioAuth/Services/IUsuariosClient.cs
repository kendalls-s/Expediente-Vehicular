using MicroServicioAuth.Entities;

namespace MicroServicioAuth.Services;

public interface IUsuariosClient
{
    Task<UsuarioInfo?> VerificarCredencialesAsync(string correo, string password);
}
