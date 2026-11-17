CREATE DATABASE IF NOT EXISTS expediente_alerta_vencimientos;
USE expediente_alerta_vencimientos;

-- Tabla TipoVencimiento
CREATE TABLE IF NOT EXISTS TipoVencimiento (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(30) NOT NULL
);

-- Tabla Vencimiento
CREATE TABLE IF NOT EXISTS Vencimiento (
    id INT AUTO_INCREMENT PRIMARY KEY,
    vehiculo_id INT NOT NULL,
    tipo_vencimiento_id INT NOT NULL,
    fecha_emision DATE NOT NULL,
    fecha_vencimiento DATE NOT NULL,
    archivo_url VARCHAR(300) NULL,
    CONSTRAINT FK_Vencimiento_Tipo FOREIGN KEY (tipo_vencimiento_id) REFERENCES TipoVencimiento(id),
    CONSTRAINT CK_Vencimiento_Fechas CHECK (fecha_vencimiento >= fecha_emision)
);

-- Tabla Alerta
CREATE TABLE IF NOT EXISTS Alerta (
    id INT AUTO_INCREMENT PRIMARY KEY,
    usuario_id INT NOT NULL,
    vehiculo_id INT NOT NULL,
    vencimiento_id INT NULL,
    tipo VARCHAR(30) NOT NULL,
    mensaje VARCHAR(250) NOT NULL,
    fecha_generada DATETIME NOT NULL,
    leida boolean NOT NULL DEFAULT false, 
    CONSTRAINT FK_Alerta_Vencimiento FOREIGN KEY (vencimiento_id) REFERENCES Vencimiento(id) ON DELETE SET NULL
);