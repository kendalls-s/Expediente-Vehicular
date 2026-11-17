using MicroServicioVencimientos.Entities;
using MicroServicioVencimientos.Repository;

namespace MicroServicioVencimientos.Services;

public class VencimientoService : IVencimientoService
{
    private readonly VencimientoRepository _repository;

    public VencimientoService(VencimientoRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Vencimiento>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Vencimiento?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> CreateAsync(Vencimiento item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(Vencimiento item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
