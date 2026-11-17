namespace MicroServicioMantenimiento.Services;

public interface IAuthClient
{
    Task<bool> ValidarTokenAsync(string token);
}
