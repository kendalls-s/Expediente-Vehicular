-- Cuenta inicial para poder hacer el primer login
-- (crear usuarios exige token, y el token exige un usuario: este script rompe ese círculo).
-- Correo: admin@expediente.local   Contraseña: Admin123*   -> cámbiela después del primer ingreso.
USE expediente_usuarios;

INSERT INTO usuarios_Rol (nombre)
SELECT 'Administrador' FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM usuarios_Rol WHERE nombre = 'Administrador');

INSERT INTO usuarios_Usuario (rol_id, nombre, correo, password_hash, activo)
SELECT (SELECT id FROM usuarios_Rol WHERE nombre = 'Administrador' LIMIT 1),
       'Administrador', 'admin@expediente.local', '$2b$11$pB49hFLBuIkUnx3WaZfF0eB/9c7jSeJ1f3shVoLBKxBIQDi.WggNm', 1
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM usuarios_Usuario WHERE correo = 'admin@expediente.local');
