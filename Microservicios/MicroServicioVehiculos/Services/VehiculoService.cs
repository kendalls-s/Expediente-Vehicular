using MicroServicioVehiculos.Entities;
using MicroServicioVehiculos.Repository;

namespace MicroServicioVehiculos.Services;

public class VehiculoService : IVehiculoService
{
    private readonly VehiculoRepository _repository;

    public VehiculoService(VehiculoRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Vehiculo>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Vehiculo?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> CreateAsync(Vehiculo item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(Vehiculo item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
