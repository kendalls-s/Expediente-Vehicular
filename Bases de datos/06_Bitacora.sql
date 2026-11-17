use expediente_bitacoras;

CREATE TABLE IF NOT EXISTS bitacora (
    id INT AUTO_INCREMENT PRIMARY KEY,
    vehiculo INT NOT NULL,
    conductor INT NOT NULL,
    usuario INT NOT NULL,
    fecha DATETIME NOT NULL,
    lectura_inicial DECIMAL(12,1) NOT NULL,
    lectura_final DECIMAL (12,1) NOT NULL,
    ruta NVARCHAR (100) NOT NULL,
    foto_kilometraje nvarchar (300) NULL
);
