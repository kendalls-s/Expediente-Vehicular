using Dapper;
using MicroServicioConductores.Entities;

namespace MicroServicioConductores.Repository;

public class ConductorRepository
{
    private readonly DbConnectionFactory _db;

    public ConductorRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Conductor>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<Conductor>("SELECT cedula AS Cedula, nombre AS Nombre, telefono AS Telefono FROM conductor");
    }

    public async Task<Conductor?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Conductor>("SELECT cedula AS Cedula, nombre AS Nombre, telefono AS Telefono FROM conductor WHERE cedula = @Id", new { Id = id });
    }

    public async Task<bool> CreateAsync(Conductor item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO conductor (cedula, nombre, telefono) 
                    VALUES (@Cedula, @Nombre, @Telefono)";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> UpdateAsync(Conductor item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE conductor 
                    SET nombre = @Nombre,
                        telefono = @Telefono 
                    WHERE cedula = @Cedula";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM conductor WHERE cedula = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
