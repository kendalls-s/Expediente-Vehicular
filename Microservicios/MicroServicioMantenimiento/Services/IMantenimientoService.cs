using MicroServicioMantenimiento.Entities;

namespace MicroServicioMantenimiento.Services;

public interface IMantenimientoService
{
    Task<IEnumerable<Mantenimiento>> GetAllAsync();
    Task<Mantenimiento?> GetByIdAsync(int id);
    Task<int> CreateAsync(Mantenimiento item);
    Task<bool> UpdateAsync(Mantenimiento item);
    Task<bool> DeleteAsync(int id);
}
