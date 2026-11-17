using MicroServicioUsuarios.Entities;

namespace MicroServicioUsuarios.Services;

public interface IUsuarioService
{
    Task<IEnumerable<Usuario>> GetAllAsync();
    Task<Usuario?> GetByIdAsync(int id);
    Task<int> CreateAsync(Usuario item);
    Task<bool> UpdateAsync(Usuario item);
    Task<bool> DeleteAsync(int id);
    Task<Usuario?> VerificarCredencialesAsync(string correo, string password);
}
