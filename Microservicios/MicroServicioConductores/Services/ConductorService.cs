using MicroServicioConductores.Entities;
using MicroServicioConductores.Repository;

namespace MicroServicioConductores.Services;

public class ConductorService : IConductorService
{
    private readonly ConductorRepository _repository;

    public ConductorService(ConductorRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Conductor>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Conductor?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<bool> CreateAsync(Conductor item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(Conductor item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
