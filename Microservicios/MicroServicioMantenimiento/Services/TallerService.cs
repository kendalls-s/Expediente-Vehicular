using MicroServicioMantenimiento.Entities;
using MicroServicioMantenimiento.Repository;

namespace MicroServicioMantenimiento.Services;

public class TallerService : ITallerService
{
    private readonly TallerRepository _repository;

    public TallerService(TallerRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Taller>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Taller?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> CreateAsync(Taller item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(Taller item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
