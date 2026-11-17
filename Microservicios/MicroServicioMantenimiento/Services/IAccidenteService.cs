using MicroServicioMantenimiento.Entities;

namespace MicroServicioMantenimiento.Services;

public interface IAccidenteService
{
    Task<IEnumerable<Accidente>> GetAllAsync();
    Task<Accidente?> GetByIdAsync(int id);
    Task<int> CreateAsync(Accidente item);
    Task<bool> UpdateAsync(Accidente item);
    Task<bool> DeleteAsync(int id);
}
