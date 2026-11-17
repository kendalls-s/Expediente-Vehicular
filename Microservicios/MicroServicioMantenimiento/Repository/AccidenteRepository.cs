using Dapper;
using MicroServicioMantenimiento.Entities;

namespace MicroServicioMantenimiento.Repository;

public class AccidenteRepository
{
    private readonly DbConnectionFactory _db;

    public AccidenteRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Accidente>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<Accidente>("SELECT id AS Id, mantenimiento_id AS MantenimientoId, fecha AS Fecha, numero_parte_transito AS NumeroParteTransito, numero_caso_ins AS NumeroCasoIns, cubre_dano AS CubreDano, foto_dano_url AS FotoDanoUrl FROM Accidente");
    }

    public async Task<Accidente?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Accidente>("SELECT id AS Id, mantenimiento_id AS MantenimientoId, fecha AS Fecha, numero_parte_transito AS NumeroParteTransito, numero_caso_ins AS NumeroCasoIns, cubre_dano AS CubreDano, foto_dano_url AS FotoDanoUrl FROM Accidente WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(Accidente item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO Accidente (mantenimiento_id, fecha, numero_parte_transito, numero_caso_ins, cubre_dano, foto_dano_url) 
                    VALUES (@MantenimientoId, @Fecha, @NumeroParteTransito, @NumeroCasoIns, @CubreDano, @FotoDanoUrl);
                    SELECT LAST_INSERT_ID();";
        return await db.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(Accidente item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE Accidente 
                    SET mantenimiento_id = @MantenimientoId,
                        fecha = @Fecha,
                        numero_parte_transito = @NumeroParteTransito,
                        numero_caso_ins = @NumeroCasoIns,
                        cubre_dano = @CubreDano,
                        foto_dano_url = @FotoDanoUrl 
                    WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM Accidente WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
