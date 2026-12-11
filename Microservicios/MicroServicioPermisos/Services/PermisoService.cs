using MicroServicioPermisos.Repository;

namespace MicroServicioPermisos.Services;

public class PermisoService : IPermisoService
{
    private const int LongitudMaxima = 40;
    private readonly PermisoRepository _repo;

    public PermisoService(PermisoRepository repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<string>> GetByUsuarioAsync(int usuarioId) => _repo.GetByUsuarioAsync(usuarioId);

    // Reemplaza la lista completa. Una lista vacía quita la personalización (el usuario vuelve a los permisos de su rol).
    public async Task<bool> ReplaceAsync(int usuarioId, IEnumerable<string>? pantallas)
    {
        var limpias = (pantallas ?? Enumerable.Empty<string>())
            .Select(p => p?.Trim() ?? string.Empty)
            .Where(p => p.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (limpias.Any(p => p.Length > LongitudMaxima))
            return false;

        await _repo.ReplaceAsync(usuarioId, limpias);
        return true;
    }
}
