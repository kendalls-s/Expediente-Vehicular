using Dapper;
using MicroServicioVencimientos.Entities;

namespace MicroServicioVencimientos.Repository;

public class AlertaRepository
{
    private readonly DbConnectionFactory _db;

    public AlertaRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Alerta>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<Alerta>("SELECT id AS Id, usuario_id AS UsuarioId, vehiculo_id AS VehiculoId, vencimiento_id AS VencimientoId, tipo AS Tipo, mensaje AS Mensaje, fecha_generada AS FechaGenerada, leida AS Leida FROM Alerta");
    }

    public async Task<Alerta?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Alerta>("SELECT id AS Id, usuario_id AS UsuarioId, vehiculo_id AS VehiculoId, vencimiento_id AS VencimientoId, tipo AS Tipo, mensaje AS Mensaje, fecha_generada AS FechaGenerada, leida AS Leida FROM Alerta WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(Alerta item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO Alerta (usuario_id, vehiculo_id, vencimiento_id, tipo, mensaje, fecha_generada, leida) 
                    VALUES (@UsuarioId, @VehiculoId, @VencimientoId, @Tipo, @Mensaje, @FechaGenerada, @Leida);
                    SELECT LAST_INSERT_ID();";
        return await db.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(Alerta item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE Alerta 
                    SET usuario_id = @UsuarioId,
                        vehiculo_id = @VehiculoId,
                        vencimiento_id = @VencimientoId,
                        tipo = @Tipo,
                        mensaje = @Mensaje,
                        leida = @Leida 
                    WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM Alerta WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
