using MicroServicioVehiculos.Entities;
using MicroServicioVehiculos.Repository;

namespace MicroServicioVehiculos.Services;

public class TipoVehiculoService : ITipoVehiculoService
{
    private readonly TipoVehiculoRepository _repository;

    public TipoVehiculoService(TipoVehiculoRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<TipoVehiculo>> GetAllAsync() => _repository.GetAllAsync();

    public Task<TipoVehiculo?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> CreateAsync(TipoVehiculo item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(TipoVehiculo item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
