using Dapper;
using MicroServicioMantenimiento.Entities;

namespace MicroServicioMantenimiento.Repository;

public class RepuestoRepository
{
    private readonly DbConnectionFactory _db;

    public RepuestoRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Repuesto>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<Repuesto>("SELECT id AS Id, mantenimiento_id AS MantenimientoId, descripcion AS Descripcion, cantidad AS Cantidad, costo AS Costo FROM Repuesto");
    }

    public async Task<Repuesto?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Repuesto>("SELECT id AS Id, mantenimiento_id AS MantenimientoId, descripcion AS Descripcion, cantidad AS Cantidad, costo AS Costo FROM Repuesto WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(Repuesto item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO Repuesto (mantenimiento_id, descripcion, cantidad, costo) 
                    VALUES (@MantenimientoId, @Descripcion, @Cantidad, @Costo);
                    SELECT LAST_INSERT_ID();";
        return await db.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(Repuesto item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE Repuesto 
                    SET mantenimiento_id = @MantenimientoId,
                        descripcion = @Descripcion,
                        cantidad = @Cantidad,
                        costo = @Costo 
                    WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM Repuesto WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
