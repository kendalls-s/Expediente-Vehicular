using Dapper;
using MicroServicioVencimientos.Entities;

namespace MicroServicioVencimientos.Repository;

public class VencimientoRepository
{
    private readonly DbConnectionFactory _db;

    public VencimientoRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Vencimiento>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<Vencimiento>("SELECT id AS Id, vehiculo_id AS VehiculoId, tipo_vencimiento_id AS TipoVencimientoId, fecha_emision AS FechaEmision, fecha_vencimiento AS FechaVencimiento, archivo_url AS ArchivoUrl FROM Vencimiento");
    }

    public async Task<Vencimiento?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Vencimiento>("SELECT id AS Id, vehiculo_id AS VehiculoId, tipo_vencimiento_id AS TipoVencimientoId, fecha_emision AS FechaEmision, fecha_vencimiento AS FechaVencimiento, archivo_url AS ArchivoUrl FROM Vencimiento WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(Vencimiento item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url) 
                    VALUES (@VehiculoId, @TipoVencimientoId, @FechaEmision, @FechaVencimiento, @ArchivoUrl);
                    SELECT LAST_INSERT_ID();";
        return await db.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(Vencimiento item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE Vencimiento 
                    SET vehiculo_id = @VehiculoId,
                        tipo_vencimiento_id = @TipoVencimientoId,
                        fecha_emision = @FechaEmision,
                        fecha_vencimiento = @FechaVencimiento,
                        archivo_url = @ArchivoUrl 
                    WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM Vencimiento WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
