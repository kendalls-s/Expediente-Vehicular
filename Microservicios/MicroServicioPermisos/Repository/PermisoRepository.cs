using Dapper;

namespace MicroServicioPermisos.Repository;

public class PermisoRepository
{
    private readonly DbConnectionFactory _db;

    public PermisoRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<string>> GetByUsuarioAsync(int usuarioId)
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<string>(
            "SELECT pantalla FROM permisos_UsuarioPantalla WHERE usuario_id = @UsuarioId ORDER BY pantalla",
            new { UsuarioId = usuarioId });
    }

    public async Task ReplaceAsync(int usuarioId, IReadOnlyCollection<string> pantallas)
    {
        using var db = _db.CreateConnection();
        db.Open();
        using var tx = db.BeginTransaction();

        await db.ExecuteAsync("DELETE FROM permisos_UsuarioPantalla WHERE usuario_id = @UsuarioId",
            new { UsuarioId = usuarioId }, tx);

        foreach (var pantalla in pantallas)
        {
            await db.ExecuteAsync(
                "INSERT INTO permisos_UsuarioPantalla (usuario_id, pantalla) VALUES (@UsuarioId, @Pantalla)",
                new { UsuarioId = usuarioId, Pantalla = pantalla }, tx);
        }

        tx.Commit();
    }
}
