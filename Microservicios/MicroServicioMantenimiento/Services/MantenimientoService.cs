using MicroServicioMantenimiento.Entities;
using MicroServicioMantenimiento.Repository;

namespace MicroServicioMantenimiento.Services;

public class MantenimientoService : IMantenimientoService
{
    private readonly MantenimientoRepository _repository;

    public MantenimientoService(MantenimientoRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Mantenimiento>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Mantenimiento?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> CreateAsync(Mantenimiento item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(Mantenimiento item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
