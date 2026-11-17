using MicroServicioAuth.Entities;

namespace MicroServicioAuth.Services;

public interface ISesionService
{
    Task<IEnumerable<Sesion>> GetAllAsync();
    Task<Sesion?> GetByIdAsync(int id);
    Task<int> CreateAsync(Sesion item);
    Task<bool> UpdateAsync(Sesion item);
    Task<bool> DeleteAsync(int id);
}
