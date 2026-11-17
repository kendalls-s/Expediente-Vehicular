USE expediente_vehiculos;

-- 1. Tabla vehiculos_TipoVehiculo
CREATE TABLE IF NOT EXISTS vehiculos_TipoVehiculo (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(40) NOT NULL UNIQUE,
    unidad_medida VARCHAR(10) NOT NULL,
    CONSTRAINT CK_TipoVehiculo_unidad CHECK (unidad_medida IN ('km', 'horas'))
);

-- 2. Tabla vehiculos_Vehiculo
CREATE TABLE IF NOT EXISTS vehiculos_Vehiculo (
    id INT AUTO_INCREMENT PRIMARY KEY,
    tipo_vehiculo_id INT NOT NULL,
    conductor_id INT NULL,
    estado_vehiculo VARCHAR(40) NOT NULL DEFAULT 'Activo',
    placa VARCHAR(10) NOT NULL UNIQUE,
    marca VARCHAR(40) NOT NULL,
    modelo VARCHAR(40) NOT NULL,
    anio INT NOT NULL,
    cantidad_ruedas INT NOT NULL,
    capacidad_carga_kg DECIMAL(10,1) NULL,
    lectura_actual DECIMAL(12,1) NOT NULL DEFAULT 0,
    foto_url VARCHAR(300) NULL,
    codigo_qr VARCHAR(300) NULL,
    carpeta_onedrive VARCHAR(300) NULL,
    CONSTRAINT CK_Vehiculo_estado CHECK (estado_vehiculo IN ('Activo', 'EnTaller', 'FueraDeServicio', 'DadoDeBaja')),
    CONSTRAINT CK_Vehiculo_ruedas CHECK (cantidad_ruedas >= 0),
    CONSTRAINT CK_Vehiculo_lectura CHECK (lectura_actual >= 0),
    CONSTRAINT FK_Vehiculo_TipoVehiculo FOREIGN KEY (tipo_vehiculo_id) REFERENCES vehiculos_TipoVehiculo(id)
);

-- 3. Inserción de Tipos de Vehículo por defecto
INSERT INTO vehiculos_TipoVehiculo (nombre, unidad_medida)
SELECT v.nombre, v.unidad_medida
FROM (
    SELECT 'Automóvil' AS nombre, 'km' AS unidad_medida UNION ALL
    SELECT 'Pickup', 'km' UNION ALL
    SELECT 'Camión', 'km' UNION ALL
    SELECT 'Moto', 'km' UNION ALL
    SELECT 'Maquinaria amarilla', 'horas'
) AS v
WHERE NOT EXISTS (
    SELECT 1 FROM vehiculos_TipoVehiculo t WHERE t.nombre = v.nombre
);