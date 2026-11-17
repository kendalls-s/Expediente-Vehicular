using Dapper;
using MicroServicioVencimientos.Entities;

namespace MicroServicioVencimientos.Repository;

public class TipoVencimientoRepository
{
    private readonly DbConnectionFactory _db;

    public TipoVencimientoRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<TipoVencimiento>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<TipoVencimiento>("SELECT id AS Id, nombre AS Nombre FROM TipoVencimiento");
    }

    public async Task<TipoVencimiento?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<TipoVencimiento>("SELECT id AS Id, nombre AS Nombre FROM TipoVencimiento WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(TipoVencimiento item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO TipoVencimiento (nombre) 
                    VALUES (@Nombre);
                    SELECT LAST_INSERT_ID();";
        return await db.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(TipoVencimiento item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE TipoVencimiento 
                    SET nombre = @Nombre 
                    WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM TipoVencimiento WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
