using Dapper;
using MicroServicioUsuarios.Entities;

namespace MicroServicioUsuarios.Repository;

public class UsuarioRepository
{
    private readonly DbConnectionFactory _db;

    public UsuarioRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Usuario>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<Usuario>("SELECT id AS Id, rol_id AS RolId, nombre AS Nombre, correo AS Correo, activo AS Activo FROM usuarios_Usuario");
    }

    public async Task<Usuario?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Usuario>("SELECT id AS Id, rol_id AS RolId, nombre AS Nombre, correo AS Correo, activo AS Activo FROM usuarios_Usuario WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(Usuario item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO usuarios_Usuario (rol_id, nombre, correo, password_hash, activo) 
                    VALUES (@RolId, @Nombre, @Correo, @PasswordHash, @Activo);
                    SELECT LAST_INSERT_ID();";
        return await db.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(Usuario item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE usuarios_Usuario 
                    SET rol_id = @RolId,
                        nombre = @Nombre,
                        correo = @Correo,
                        activo = @Activo 
                    WHERE correo = @Correo";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM usuarios_Usuario WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }

    // Solo para verificar credenciales: aquí sí se lee password_hash
    public async Task<Usuario?> GetByCorreoAsync(string correo)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Usuario>("SELECT id AS Id, rol_id AS RolId, nombre AS Nombre, correo AS Correo, password_hash AS PasswordHash, activo AS Activo FROM usuarios_Usuario WHERE correo = @Correo", new { Correo = correo });
    }
}
