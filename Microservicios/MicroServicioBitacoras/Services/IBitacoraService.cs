using MicroServicioBitacoras.Entities;

namespace MicroServicioBitacoras.Services;

public interface IBitacoraService
{
    Task<IEnumerable<Bitacora>> GetAllAsync();
    Task<Bitacora?> GetByIdAsync(int id);
    Task<int> CreateAsync(Bitacora item);
    Task<bool> UpdateAsync(Bitacora item);
    Task<bool> DeleteAsync(int id);
}
