using MicroServicioAuth.Entities;
using MicroServicioAuth.Repository;

namespace MicroServicioAuth.Services;

public class SesionService : ISesionService
{
    private readonly SesionRepository _repository;

    public SesionService(SesionRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Sesion>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Sesion?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> CreateAsync(Sesion item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(Sesion item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
