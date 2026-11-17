using MicroServicioMantenimiento.Entities;
using MicroServicioMantenimiento.Repository;

namespace MicroServicioMantenimiento.Services;

public class RepuestoService : IRepuestoService
{
    private readonly RepuestoRepository _repository;

    public RepuestoService(RepuestoRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Repuesto>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Repuesto?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> CreateAsync(Repuesto item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(Repuesto item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
