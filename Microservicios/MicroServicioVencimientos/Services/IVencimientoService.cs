using MicroServicioVencimientos.Entities;

namespace MicroServicioVencimientos.Services;

public interface IVencimientoService
{
    Task<IEnumerable<Vencimiento>> GetAllAsync();
    Task<Vencimiento?> GetByIdAsync(int id);
    Task<int> CreateAsync(Vencimiento item);
    Task<bool> UpdateAsync(Vencimiento item);
    Task<bool> DeleteAsync(int id);
}
