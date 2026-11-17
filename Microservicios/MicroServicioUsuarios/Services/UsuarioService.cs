using MicroServicioUsuarios.Entities;
using MicroServicioUsuarios.Repository;

namespace MicroServicioUsuarios.Services;

public class UsuarioService : IUsuarioService
{
    private readonly UsuarioRepository _repository;

    public UsuarioService(UsuarioRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Usuario>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Usuario?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public Task<int> CreateAsync(Usuario usuario)
    {
        // La contraseña llega en texto plano en PasswordHash y se guarda cifrada (BCrypt)
        usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(usuario.PasswordHash);
        return _repository.CreateAsync(usuario);
    }

    public Task<bool> UpdateAsync(Usuario item) => _repository.UpdateAsync(item);

    public Task<bool> DeleteAsync(int id) => _repository.DeleteAsync(id);

    // null = correo o contraseña incorrectos, o usuario inactivo (no se indica cuál)
    public async Task<Usuario?> VerificarCredencialesAsync(string correo, string password)
    {
        if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrEmpty(password))
            return null;

        var usuario = await _repository.GetByCorreoAsync(correo);
        if (usuario is null || !usuario.Activo || string.IsNullOrEmpty(usuario.PasswordHash))
            return null;

        try
        {
            if (!BCrypt.Net.BCrypt.Verify(password, usuario.PasswordHash))
                return null;
        }
        catch (Exception)
        {
            // el valor guardado no es un hash BCrypt válido
            return null;
        }

        usuario.PasswordHash = string.Empty;
        return usuario;
    }
}
