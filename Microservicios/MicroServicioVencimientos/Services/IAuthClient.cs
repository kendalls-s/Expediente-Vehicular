namespace MicroServicioVencimientos.Services;

public interface IAuthClient
{
    Task<bool> ValidarTokenAsync(string token);
}
