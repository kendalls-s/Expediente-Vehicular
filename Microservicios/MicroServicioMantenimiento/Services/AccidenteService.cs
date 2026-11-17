using MicroServicioMantenimiento.Entities;
using MicroServicioMantenimiento.Repository;

namespace MicroServicioMantenimiento.Services;

public class AccidenteService : IAccidenteService
{
    private readonly AccidenteRepository _repository;

    public AccidenteService(AccidenteRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Accidente>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Accidente?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> CreateAsync(Accidente item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(Accidente item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
