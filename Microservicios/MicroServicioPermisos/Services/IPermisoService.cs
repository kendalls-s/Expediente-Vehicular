namespace MicroServicioPermisos.Services;

public interface IPermisoService
{
    Task<IEnumerable<string>> GetByUsuarioAsync(int usuarioId);
    Task<bool> ReplaceAsync(int usuarioId, IEnumerable<string>? pantallas);
}
