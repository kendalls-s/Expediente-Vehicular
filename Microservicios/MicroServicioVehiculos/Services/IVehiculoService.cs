using MicroServicioVehiculos.Entities;

namespace MicroServicioVehiculos.Services;

public interface IVehiculoService
{
    Task<IEnumerable<Vehiculo>> GetAllAsync();
    Task<Vehiculo?> GetByIdAsync(int id);
    Task<int> CreateAsync(Vehiculo item);
    Task<bool> UpdateAsync(Vehiculo item);
    Task<bool> DeleteAsync(int id);
}
