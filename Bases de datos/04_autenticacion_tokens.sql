USE expediente_auth;

CREATE TABLE IF NOT EXISTS auth_sesion (
    id INT AUTO_INCREMENT PRIMARY KEY,
    usuario_id int NOT NULL,
    token_hash NVARCHAR(128) NOT NULL,
    fecha_expiracion datetime NOT NULL,
    estado NVARCHAR(10) NOT NULL,
    fecha_creacion datetime NOT NULL
);