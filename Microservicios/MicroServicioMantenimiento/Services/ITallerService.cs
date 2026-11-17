using MicroServicioMantenimiento.Entities;

namespace MicroServicioMantenimiento.Services;

public interface ITallerService
{
    Task<IEnumerable<Taller>> GetAllAsync();
    Task<Taller?> GetByIdAsync(int id);
    Task<int> CreateAsync(Taller item);
    Task<bool> UpdateAsync(Taller item);
    Task<bool> DeleteAsync(int id);
}
