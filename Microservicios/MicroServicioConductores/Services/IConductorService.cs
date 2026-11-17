using MicroServicioConductores.Entities;

namespace MicroServicioConductores.Services;

public interface IConductorService
{
    Task<IEnumerable<Conductor>> GetAllAsync();
    Task<Conductor?> GetByIdAsync(int id);
    Task<bool> CreateAsync(Conductor item);
    Task<bool> UpdateAsync(Conductor item);
    Task<bool> DeleteAsync(int id);
}
