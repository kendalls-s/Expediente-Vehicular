using Dapper;
using MicroServicioUsuarios.Entities;

namespace MicroServicioUsuarios.Repository;

public class RolRepository
{
    private readonly DbConnectionFactory _db;

    public RolRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Rol>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<Rol>("SELECT id AS Id, nombre AS Nombre FROM usuarios_Rol");
    }

    public async Task<Rol?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Rol>("SELECT id AS Id, nombre AS Nombre FROM usuarios_Rol WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(Rol item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO usuarios_Rol (nombre) 
                    VALUES (@Nombre);
                    SELECT LAST_INSERT_ID();";
        return await db.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(Rol item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE usuarios_Rol 
                    SET nombre = @Nombre 
                    WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM usuarios_Rol WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
