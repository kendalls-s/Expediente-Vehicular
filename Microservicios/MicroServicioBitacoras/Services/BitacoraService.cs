using MicroServicioBitacoras.Entities;
using MicroServicioBitacoras.Repository;

namespace MicroServicioBitacoras.Services;

public class BitacoraService : IBitacoraService
{
    private readonly BitacoraRepository _repository;

    public BitacoraService(BitacoraRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Bitacora>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Bitacora?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> CreateAsync(Bitacora item) => _repository.CreateAsync(item);

    public Task<bool> UpdateAsync(Bitacora item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);
}
