using Dapper;
using MicroServicioMantenimiento.Entities;

namespace MicroServicioMantenimiento.Repository;

public class MantenimientoRepository
{
    private readonly DbConnectionFactory _db;

    public MantenimientoRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Mantenimiento>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<Mantenimiento>("SELECT id AS Id, vehiculo_id AS VehiculoId, sistema_id AS SistemaId, taller_id AS TallerId, estado_orden AS EstadoOrden, autorizado_por AS AutorizadoPor, tipo AS Tipo, descripcion AS Descripcion, fecha AS Fecha, lectura AS Lectura, costo AS Costo, factura_url AS FacturaUrl, resolucion AS Resolucion FROM Mantenimiento");
    }

    public async Task<Mantenimiento?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Mantenimiento>("SELECT id AS Id, vehiculo_id AS VehiculoId, sistema_id AS SistemaId, taller_id AS TallerId, estado_orden AS EstadoOrden, autorizado_por AS AutorizadoPor, tipo AS Tipo, descripcion AS Descripcion, fecha AS Fecha, lectura AS Lectura, costo AS Costo, factura_url AS FacturaUrl, resolucion AS Resolucion FROM Mantenimiento WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(Mantenimiento item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO Mantenimiento (vehiculo_id, sistema_id, taller_id, estado_orden, autorizado_por, tipo, descripcion, fecha, lectura, costo, factura_url, resolucion) 
                    VALUES (@VehiculoId, @SistemaId, @TallerId, @EstadoOrden, @AutorizadoPor, @Tipo, @Descripcion, @Fecha, @Lectura, @Costo, @FacturaUrl, @Resolucion);
                    SELECT LAST_INSERT_ID();";
        return await db.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(Mantenimiento item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE Mantenimiento 
                    SET vehiculo_id = @VehiculoId,
                        sistema_id = @SistemaId,
                        taller_id = @TallerId,
                        estado_orden = @EstadoOrden,
                        autorizado_por = @AutorizadoPor,
                        tipo = @Tipo,
                        descripcion = @Descripcion,
                        fecha = @Fecha,
                        lectura = @Lectura,
                        costo = @Costo,
                        factura_url = @FacturaUrl,
                        resolucion = @Resolucion 
                    WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM Mantenimiento WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
