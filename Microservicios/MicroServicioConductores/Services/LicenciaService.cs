using MicroServicioConductores.Entities;
using MicroServicioConductores.Repository;

namespace MicroServicioConductores.Services;

public class LicenciaService : ILicenciaService
{
    private readonly LicenciaRepository _repository;

    public LicenciaService(LicenciaRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Licencia>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Licencia?> GetByIdAsync(string id) => _repository.GetByIdAsync(id);

    public Task<bool> CreateAsync(Licencia item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(Licencia item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(string id) => _repository.DeleteAsync(id);
}
