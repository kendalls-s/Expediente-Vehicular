using MicroServicioVehiculos.Entities;

namespace MicroServicioVehiculos.Services;

public interface ITipoVehiculoService
{
    Task<IEnumerable<TipoVehiculo>> GetAllAsync();
    Task<TipoVehiculo?> GetByIdAsync(int id);
    Task<int> CreateAsync(TipoVehiculo item);
    Task<bool> UpdateAsync(TipoVehiculo item);
    Task<bool> DeleteAsync(int id);
}
