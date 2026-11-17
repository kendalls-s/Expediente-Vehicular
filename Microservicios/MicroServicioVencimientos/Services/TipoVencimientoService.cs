using MicroServicioVencimientos.Entities;
using MicroServicioVencimientos.Repository;

namespace MicroServicioVencimientos.Services;

public class TipoVencimientoService : ITipoVencimientoService
{
    private readonly TipoVencimientoRepository _repository;

    public TipoVencimientoService(TipoVencimientoRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<TipoVencimiento>> GetAllAsync() => _repository.GetAllAsync();

    public Task<TipoVencimiento?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> CreateAsync(TipoVencimiento item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(TipoVencimiento item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
