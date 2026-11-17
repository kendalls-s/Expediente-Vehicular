using MicroServicioUsuarios.Entities;
using MicroServicioUsuarios.Repository;

namespace MicroServicioUsuarios.Services;

public class RolService : IRolService
{
    private readonly RolRepository _repository;

    public RolService(RolRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Rol>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Rol?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> CreateAsync(Rol item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(Rol item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
