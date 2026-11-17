using MicroServicioVencimientos.Entities;

namespace MicroServicioVencimientos.Services;

public interface ITipoVencimientoService
{
    Task<IEnumerable<TipoVencimiento>> GetAllAsync();
    Task<TipoVencimiento?> GetByIdAsync(int id);
    Task<int> CreateAsync(TipoVencimiento item);
    Task<bool> UpdateAsync(TipoVencimiento item);
    Task<bool> DeleteAsync(int id);
}
