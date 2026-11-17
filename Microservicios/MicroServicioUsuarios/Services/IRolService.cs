using MicroServicioUsuarios.Entities;

namespace MicroServicioUsuarios.Services;

public interface IRolService
{
    Task<IEnumerable<Rol>> GetAllAsync();
    Task<Rol?> GetByIdAsync(int id);
    Task<int> CreateAsync(Rol item);
    Task<bool> UpdateAsync(Rol item);
    Task<bool> DeleteAsync(int id);
}
