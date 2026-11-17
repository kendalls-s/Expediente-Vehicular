using MicroServicioVencimientos.Entities;

namespace MicroServicioVencimientos.Services;

public interface IAlertaService
{
    Task<IEnumerable<Alerta>> GetAllAsync();
    Task<Alerta?> GetByIdAsync(int id);
    Task<int> CreateAsync(Alerta item);
    Task<bool> UpdateAsync(Alerta item);
    Task<bool> DeleteAsync(int id);
}
