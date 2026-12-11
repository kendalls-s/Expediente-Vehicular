CREATE DATABASE IF NOT EXISTS expediente_permisos;
USE expediente_permisos;

-- Pantallas asignadas a cada cuenta.
-- Un usuario sin filas usa los permisos por defecto de su rol; con filas, solo ve las pantallas listadas.
CREATE TABLE IF NOT EXISTS permisos_UsuarioPantalla (
    usuario_id INT NOT NULL,
    pantalla VARCHAR(40) NOT NULL,
    PRIMARY KEY (usuario_id, pantalla)
);
