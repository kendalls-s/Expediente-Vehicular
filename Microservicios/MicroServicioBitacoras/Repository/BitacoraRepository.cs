using Dapper;
using MicroServicioBitacoras.Entities;

namespace MicroServicioBitacoras.Repository;

public class BitacoraRepository
{
    private readonly DbConnectionFactory _db;

    public BitacoraRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Bitacora>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<Bitacora>("SELECT id AS Id, vehiculo AS VehiculoId, conductor AS ConductorId, usuario AS UsuarioId, fecha AS Fecha, lectura_inicial AS LecturaInicial, lectura_final AS LecturaFinal, ruta AS Ruta, foto_kilometraje AS FotoKilometraje FROM bitacora");
    }

    public async Task<Bitacora?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Bitacora>("SELECT id AS Id, vehiculo AS VehiculoId, conductor AS ConductorId, usuario AS UsuarioId, fecha AS Fecha, lectura_inicial AS LecturaInicial, lectura_final AS LecturaFinal, ruta AS Ruta, foto_kilometraje AS FotoKilometraje FROM bitacora WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(Bitacora item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO bitacora (vehiculo, conductor, usuario, fecha, lectura_inicial, lectura_final, ruta, foto_kilometraje) 
                    VALUES (@VehiculoId, @ConductorId, @UsuarioId, @Fecha, @LecturaInicial, @LecturaFinal, @Ruta, @FotoKilometraje);
                    SELECT LAST_INSERT_ID();";
        return await db.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(Bitacora item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE bitacora 
                    SET vehiculo = @VehiculoId,
                        conductor = @ConductorId,
                        usuario = @UsuarioId,
                        fecha = @Fecha,
                        lectura_inicial = @LecturaInicial,
                        lectura_final = @LecturaFinal,
                        ruta = @Ruta,
                        foto_kilometraje = @FotoKilometraje 
                    WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM bitacora WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
