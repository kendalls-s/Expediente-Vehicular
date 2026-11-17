CREATE DATABASE IF NOT EXISTS expediente_mantenimiento;
USE expediente_mantenimiento;

-- Taller Tabla
CREATE TABLE IF NOT EXISTS Taller (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    telefono VARCHAR(20) NULL
);

-- PlanMantenimiento Tabla
CREATE TABLE IF NOT EXISTS PlanMantenimiento (
    id INT AUTO_INCREMENT PRIMARY KEY,
    tipo_vehiculo_id INT NOT NULL,
    sistema_id INT NOT NULL,
    descripcion VARCHAR(150) NOT NULL,
    intervalo_km INT NULL,
    intervalo_horas INT NULL,
    intervalo_meses INT NULL
);

-- Mantenimiento Tabla
CREATE TABLE IF NOT EXISTS Mantenimiento (
    id INT AUTO_INCREMENT PRIMARY KEY,
    vehiculo_id INT NOT NULL,
    sistema_id INT NOT NULL,
    taller_id INT NULL,
    estado_orden VARCHAR(20) NOT NULL,
    autorizado_por INT NULL,
    tipo VARCHAR(12) NOT NULL,
    descripcion VARCHAR(300) NOT NULL,
    fecha DATE NOT NULL,
    lectura DECIMAL(12,1) NOT NULL,
    costo DECIMAL(12,2) NOT NULL,
    factura_url VARCHAR(300) NULL,
    resolucion VARCHAR(300) NULL,
    CONSTRAINT FK_Mantenimiento_Taller FOREIGN KEY (taller_id) REFERENCES Taller(id)
);

-- Repuesto Tabla
CREATE TABLE IF NOT EXISTS Repuesto (
    id INT AUTO_INCREMENT PRIMARY KEY,
    mantenimiento_id INT NOT NULL,
    descripcion VARCHAR(150) NOT NULL,
    cantidad INT NOT NULL,
    costo DECIMAL(12,2) NOT NULL,
    CONSTRAINT FK_Repuesto_Mantenimiento FOREIGN KEY (mantenimiento_id) REFERENCES Mantenimiento(id) ON DELETE CASCADE
);

-- Accidente Tabla
CREATE TABLE IF NOT EXISTS Accidente (
    id INT AUTO_INCREMENT PRIMARY KEY,
    mantenimiento_id INT NOT NULL,
    fecha DATE NOT NULL,
    numero_parte_transito VARCHAR(30) NULL,
    numero_caso_ins VARCHAR(30) NULL,
    cubre_dano VARCHAR(100) NULL,
    foto_dano_url VARCHAR(300) NULL,
    CONSTRAINT FK_Accidente_Mantenimiento FOREIGN KEY (mantenimiento_id) REFERENCES Mantenimiento(id) ON DELETE CASCADE
);