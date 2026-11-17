using Dapper;
using MicroServicioConductores.Entities;

namespace MicroServicioConductores.Repository;

public class LicenciaRepository
{
    private readonly DbConnectionFactory _db;

    public LicenciaRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Licencia>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<Licencia>("SELECT id AS Id, cedula AS Cedula, tipo AS Tipo, Foto_licencia AS FotoLicencia, venciminento AS FechaVencimiento FROM licencia");
    }

    public async Task<Licencia?> GetByIdAsync(string id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Licencia>("SELECT id AS Id, cedula AS Cedula, tipo AS Tipo, Foto_licencia AS FotoLicencia, venciminento AS FechaVencimiento FROM licencia WHERE id = @Id", new { Id = id });
    }

    public async Task<bool> CreateAsync(Licencia item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO licencia (id, cedula, tipo, Foto_licencia, venciminento) 
                    VALUES (@Id, @Cedula, @Tipo, @FotoLicencia, @FechaVencimiento)";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> UpdateAsync(Licencia item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE licencia 
                    SET cedula = @Cedula,
                        tipo = @Tipo,
                        Foto_licencia = @FotoLicencia,
                        venciminento = @FechaVencimiento 
                    WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM licencia WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
