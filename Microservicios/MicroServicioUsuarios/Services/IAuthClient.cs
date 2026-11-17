namespace MicroServicioUsuarios.Services;

public interface IAuthClient
{
    Task<bool> ValidarTokenAsync(string token);
}
