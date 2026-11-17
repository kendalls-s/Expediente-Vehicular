using Dapper;
using MicroServicioAuth.Entities;

namespace MicroServicioAuth.Repository;

public class SesionRepository
{
    private readonly DbConnectionFactory _db;

    public SesionRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Sesion>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<Sesion>("SELECT id AS Id, usuario_id AS UsuarioId, token_hash AS TokenHash, fecha_expiracion AS FechaExpiracion, estado AS Estado, fecha_creacion AS FechaCreacion FROM auth_sesion");
    }

    public async Task<Sesion?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Sesion>("SELECT id AS Id, usuario_id AS UsuarioId, token_hash AS TokenHash, fecha_expiracion AS FechaExpiracion, estado AS Estado, fecha_creacion AS FechaCreacion FROM auth_sesion WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(Sesion item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO auth_sesion (usuario_id, token_hash, fecha_expiracion, estado, fecha_creacion) 
                    VALUES (@UsuarioId, @TokenHash, @FechaExpiracion, @Estado, @FechaCreacion);
                    SELECT LAST_INSERT_ID();";
        return await db.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(Sesion item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE auth_sesion 
                    SET usuario_id = @UsuarioId,
                        token_hash = @TokenHash,
                        fecha_expiracion = @FechaExpiracion,
                        estado = @Estado 
                    WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM auth_sesion WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }

    public async Task<Sesion?> GetByTokenHashAsync(string tokenHash)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Sesion>("SELECT id AS Id, usuario_id AS UsuarioId, token_hash AS TokenHash, fecha_expiracion AS FechaExpiracion, estado AS Estado, fecha_creacion AS FechaCreacion FROM auth_sesion WHERE token_hash = @TokenHash", new { TokenHash = tokenHash });
    }
}
