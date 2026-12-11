namespace MicroServicioPermisos.Services;

public interface IAuthClient
{
    Task<bool> ValidarTokenAsync(string token);
}
