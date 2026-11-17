using Dapper;
using MicroServicioVehiculos.Entities;

namespace MicroServicioVehiculos.Repository;

public class VehiculoRepository
{
    private readonly DbConnectionFactory _db;

    public VehiculoRepository(DbConnectionFactory db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Vehiculo>> GetAllAsync()
    {
        using var db = _db.CreateConnection();
        return await db.QueryAsync<Vehiculo>("SELECT id AS Id, tipo_vehiculo_id AS TipoVehiculoId, conductor_id AS ConductorId, estado_vehiculo AS EstadoVehiculo, placa AS Placa, marca AS Marca, modelo AS Modelo, anio AS Anio, cantidad_ruedas AS CantidadRuedas, capacidad_carga_kg AS CapacidadCargaKg, lectura_actual AS LecturaActual, foto_url AS FotoUrl, codigo_qr AS CodigoQr, carpeta_onedrive AS CarpetaOnedrive FROM vehiculos_Vehiculo");
    }

    public async Task<Vehiculo?> GetByIdAsync(int id)
    {
        using var db = _db.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Vehiculo>("SELECT id AS Id, tipo_vehiculo_id AS TipoVehiculoId, conductor_id AS ConductorId, estado_vehiculo AS EstadoVehiculo, placa AS Placa, marca AS Marca, modelo AS Modelo, anio AS Anio, cantidad_ruedas AS CantidadRuedas, capacidad_carga_kg AS CapacidadCargaKg, lectura_actual AS LecturaActual, foto_url AS FotoUrl, codigo_qr AS CodigoQr, carpeta_onedrive AS CarpetaOnedrive FROM vehiculos_Vehiculo WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(Vehiculo item)
    {
        using var db = _db.CreateConnection();
        var sql = @"INSERT INTO vehiculos_Vehiculo (tipo_vehiculo_id, conductor_id, estado_vehiculo, placa, marca, modelo, anio, cantidad_ruedas, capacidad_carga_kg, lectura_actual, foto_url, codigo_qr, carpeta_onedrive) 
                    VALUES (@TipoVehiculoId, @ConductorId, @EstadoVehiculo, @Placa, @Marca, @Modelo, @Anio, @CantidadRuedas, @CapacidadCargaKg, @LecturaActual, @FotoUrl, @CodigoQr, @CarpetaOnedrive);
                    SELECT LAST_INSERT_ID();";
        return await db.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateAsync(Vehiculo item)
    {
        using var db = _db.CreateConnection();
        var sql = @"UPDATE vehiculos_Vehiculo 
                    SET tipo_vehiculo_id = @TipoVehiculoId,
                        conductor_id = @ConductorId,
                        estado_vehiculo = @EstadoVehiculo,
                        placa = @Placa,
                        marca = @Marca,
                        modelo = @Modelo,
                        anio = @Anio,
                        cantidad_ruedas = @CantidadRuedas,
                        capacidad_carga_kg = @CapacidadCargaKg,
                        lectura_actual = @LecturaActual,
                        foto_url = @FotoUrl,
                        codigo_qr = @CodigoQr,
                        carpeta_onedrive = @CarpetaOnedrive 
                    WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, item);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var db = _db.CreateConnection();
        var sql = "DELETE FROM vehiculos_Vehiculo WHERE id = @Id";
        var rows = await db.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
