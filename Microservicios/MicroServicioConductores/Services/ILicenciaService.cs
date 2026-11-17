using MicroServicioConductores.Entities;

namespace MicroServicioConductores.Services;

public interface ILicenciaService
{
    Task<IEnumerable<Licencia>> GetAllAsync();
    Task<Licencia?> GetByIdAsync(string id);
    Task<bool> CreateAsync(Licencia item);
    Task<bool> UpdateAsync(Licencia item);
    Task<bool> DeleteAsync(string id);
}
