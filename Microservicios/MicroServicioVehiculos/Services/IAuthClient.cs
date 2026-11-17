namespace MicroServicioVehiculos.Services;

public interface IAuthClient
{
    Task<bool> ValidarTokenAsync(string token);
}
