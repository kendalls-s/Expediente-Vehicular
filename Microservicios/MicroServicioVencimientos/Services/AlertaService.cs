using MicroServicioVencimientos.Entities;
using MicroServicioVencimientos.Repository;

namespace MicroServicioVencimientos.Services;

public class AlertaService : IAlertaService
{
    private readonly AlertaRepository _repository;

    public AlertaService(AlertaRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Alerta>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Alerta?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> CreateAsync(Alerta item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(Alerta item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
