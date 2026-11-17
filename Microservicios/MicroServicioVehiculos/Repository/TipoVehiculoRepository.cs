using Dapper;
using MicroServicioVehiculos.Entities;

namespace MicroServicioVehiculos.Repository;

public class TipoVehiculoRepository
{
    private readonly DbConnectionFactory _db;

    public TipoVehiculoRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<TipoVehiculo>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<TipoVehiculo>("SELECT id AS Id, nombre AS Nombre, unidad_medida AS UnidadMedida FROM vehiculos_TipoVehiculo");
    }

    public async Task<TipoVehiculo?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<TipoVehiculo>("SELECT id AS Id, nombre AS Nombre, unidad_medida AS UnidadMedida FROM vehiculos_TipoVehiculo WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(TipoVehiculo item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO vehiculos_TipoVehiculo (nombre, unidad_medida) 
                    VALUES (@Nombre, @UnidadMedida);
                    SELECT LAST_INSERT_ID();";
        return await db.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(TipoVehiculo item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE vehiculos_TipoVehiculo 
                    SET nombre = @Nombre,
                        unidad_medida = @UnidadMedida 
                    WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM vehiculos_TipoVehiculo WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
