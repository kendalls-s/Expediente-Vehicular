using Dapper;
using MicroServicioMantenimiento.Entities;

namespace MicroServicioMantenimiento.Repository;

public class PlanMantenimientoRepository
{
    private readonly DbConnectionFactory _db;

    public PlanMantenimientoRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<PlanMantenimiento>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<PlanMantenimiento>("SELECT id AS Id, tipo_vehiculo_id AS TipoVehiculoId, sistema_id AS SistemaId, descripcion AS Descripcion, intervalo_km AS IntervaloKm, intervalo_horas AS IntervaloHoras, intervalo_meses AS IntervaloMeses FROM PlanMantenimiento");
    }

    public async Task<PlanMantenimiento?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<PlanMantenimiento>("SELECT id AS Id, tipo_vehiculo_id AS TipoVehiculoId, sistema_id AS SistemaId, descripcion AS Descripcion, intervalo_km AS IntervaloKm, intervalo_horas AS IntervaloHoras, intervalo_meses AS IntervaloMeses FROM PlanMantenimiento WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(PlanMantenimiento item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO PlanMantenimiento (tipo_vehiculo_id, sistema_id, descripcion, intervalo_km, intervalo_horas, intervalo_meses) 
                    VALUES (@TipoVehiculoId, @SistemaId, @Descripcion, @IntervaloKm, @IntervaloHoras, @IntervaloMeses);
                    SELECT LAST_INSERT_ID();";
        return await db.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(PlanMantenimiento item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE PlanMantenimiento 
                    SET tipo_vehiculo_id = @TipoVehiculoId,
                        sistema_id = @SistemaId,
                        descripcion = @Descripcion,
                        intervalo_km = @IntervaloKm,
                        intervalo_horas = @IntervaloHoras,
                        intervalo_meses = @IntervaloMeses 
                    WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM PlanMantenimiento WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
