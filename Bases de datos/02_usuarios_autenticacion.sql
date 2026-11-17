USE expediente_usuarios;

-- 1. Tabla usuarios_Rol
CREATE TABLE IF NOT EXISTS usuarios_Rol (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(30) NOT NULL UNIQUE
);

-- 2. Tabla usuarios_Usuario
CREATE TABLE IF NOT EXISTS usuarios_Usuario (
    id INT AUTO_INCREMENT PRIMARY KEY,
    rol_id INT NOT NULL,
    nombre VARCHAR(100) NOT NULL,
    correo VARCHAR(120) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    activo TINYINT(1) NOT NULL DEFAULT 1,
    CONSTRAINT FK_Usuario_Rol FOREIGN KEY (rol_id) REFERENCES usuarios_Rol(id)
);

-- 3. Inserción de Roles por defecto (evitando duplicados con INSERT IGNORE o NOT EXISTS)
INSERT INTO usuarios_Rol (nombre)
SELECT v.nombre
FROM (
    SELECT 'Administrador' AS nombre UNION ALL
    SELECT 'CoordinadorOperativo' UNION ALL
    SELECT 'Funcionario' UNION ALL
    SELECT 'Consulta'
) AS v
WHERE NOT EXISTS (
    SELECT 1 FROM usuarios_Rol r WHERE r.nombre = v.nombre
);