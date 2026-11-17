using MicroServicioMantenimiento.Entities;
using MicroServicioMantenimiento.Repository;

namespace MicroServicioMantenimiento.Services;

public class PlanMantenimientoService : IPlanMantenimientoService
{
    private readonly PlanMantenimientoRepository _repository;

    public PlanMantenimientoService(PlanMantenimientoRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<PlanMantenimiento>> GetAllAsync() => _repository.GetAllAsync();

    public Task<PlanMantenimiento?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> CreateAsync(PlanMantenimiento item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(PlanMantenimiento item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
