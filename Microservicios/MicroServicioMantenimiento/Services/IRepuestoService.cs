using MicroServicioMantenimiento.Entities;

namespace MicroServicioMantenimiento.Services;

public interface IRepuestoService
{
    Task<IEnumerable<Repuesto>> GetAllAsync();
    Task<Repuesto?> GetByIdAsync(int id);
    Task<int> CreateAsync(Repuesto item);
    Task<bool> UpdateAsync(Repuesto item);
    Task<bool> DeleteAsync(int id);
}
