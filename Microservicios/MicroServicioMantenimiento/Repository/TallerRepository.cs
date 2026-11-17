using Dapper;
using MicroServicioMantenimiento.Entities;

namespace MicroServicioMantenimiento.Repository;

public class TallerRepository
{
    private readonly DbConnectionFactory _db;

    public TallerRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Taller>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<Taller>("SELECT id AS Id, nombre AS Nombre, telefono AS Telefono FROM Taller");
    }

    public async Task<Taller?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Taller>("SELECT id AS Id, nombre AS Nombre, telefono AS Telefono FROM Taller WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(Taller item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO Taller (nombre, telefono) 
                    VALUES (@Nombre, @Telefono);
                    SELECT LAST_INSERT_ID();";
        return await db.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(Taller item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE Taller 
                    SET nombre = @Nombre,
                        telefono = @Telefono 
                    WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM Taller WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
