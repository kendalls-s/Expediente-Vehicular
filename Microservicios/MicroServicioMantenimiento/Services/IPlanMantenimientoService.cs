using MicroServicioMantenimiento.Entities;

namespace MicroServicioMantenimiento.Services;

public interface IPlanMantenimientoService
{
    Task<IEnumerable<PlanMantenimiento>> GetAllAsync();
    Task<PlanMantenimiento?> GetByIdAsync(int id);
    Task<int> CreateAsync(PlanMantenimiento item);
    Task<bool> UpdateAsync(PlanMantenimiento item);
    Task<bool> DeleteAsync(int id);
}
