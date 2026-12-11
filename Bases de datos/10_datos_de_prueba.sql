-- ============================================================================
-- Datos de prueba para todo el sistema (todas las bases de datos).
--
-- Requisitos: haber ejecutado 01 a 09 (bases, tablas, roles, tipos de vehículo,
--             Seed_AdminInicial.sql y 09_permisos.sql).
-- Ejecutar todo el archivo en UNA sola sesión (usa variables @...).
-- Se puede volver a ejecutar: al inicio borra lo que insertó una corrida anterior.
--
-- Todo lo de prueba se reconoce así:
--   Usuarios      correo terminado en @prueba.local   (contraseña: Prueba123*)
--   Vehículos     placa que empieza con PRB-
--   Conductores   cédulas 20000001 a 20000005
--   Mantenimiento descripción que empieza con [PRUEBA], talleres terminados en (prueba)
-- Las fechas son relativas a hoy, así que los semáforos (vencido / por vencer /
-- vigente) siempre quedan como se describen.
-- ============================================================================

SET @safe_anterior = @@SQL_SAFE_UPDATES;
SET SQL_SAFE_UPDATES = 0;

-- ============================================================================
-- 0. LIMPIEZA de una corrida anterior (solo toca datos de prueba)
-- ============================================================================
SET @ids_vehiculos = (SELECT GROUP_CONCAT(id) FROM expediente_vehiculos.vehiculos_Vehiculo WHERE placa LIKE 'PRB-%');

DELETE FROM expediente_alerta_vencimientos.Alerta
 WHERE vehiculo_id IN (SELECT id FROM expediente_vehiculos.vehiculos_Vehiculo WHERE placa LIKE 'PRB-%');
DELETE FROM expediente_alerta_vencimientos.Vencimiento
 WHERE vehiculo_id IN (SELECT id FROM expediente_vehiculos.vehiculos_Vehiculo WHERE placa LIKE 'PRB-%');
DELETE FROM expediente_bitacoras.bitacora
 WHERE vehiculo IN (SELECT id FROM expediente_vehiculos.vehiculos_Vehiculo WHERE placa LIKE 'PRB-%');
DELETE FROM expediente_mantenimiento.Mantenimiento WHERE descripcion LIKE '[PRUEBA]%';
DELETE FROM expediente_mantenimiento.Taller WHERE nombre LIKE '%(prueba)';
DELETE FROM expediente_mantenimiento.PlanMantenimiento WHERE descripcion LIKE '[PRUEBA]%';
DELETE FROM expediente_vehiculos.vehiculos_Vehiculo WHERE placa LIKE 'PRB-%';
DELETE FROM expediente_conductores.licencia WHERE cedula BETWEEN 20000001 AND 20000099;
DELETE FROM expediente_conductores.conductor WHERE cedula BETWEEN 20000001 AND 20000099;
DELETE FROM expediente_permisos.permisos_UsuarioPantalla
 WHERE usuario_id IN (SELECT id FROM expediente_usuarios.usuarios_Usuario WHERE correo LIKE '%@prueba.local');
DELETE FROM expediente_auth.auth_sesion
 WHERE usuario_id IN (SELECT id FROM expediente_usuarios.usuarios_Usuario WHERE correo LIKE '%@prueba.local');
DELETE FROM expediente_usuarios.usuarios_Usuario WHERE correo LIKE '%@prueba.local';

-- ============================================================================
-- 1. USUARIOS  (expediente_usuarios)  -- contraseña de todos: Prueba123*
-- ============================================================================
USE expediente_usuarios;

INSERT INTO usuarios_Usuario (rol_id, nombre, correo, password_hash, activo)
SELECT r.id, u.nombre, u.correo, '$2b$11$gr8sP.x59cpAgwT7zDb7cer3owpLstfoR15KDIYzAk8TX6NzfrqK2', u.activo
FROM (
    SELECT 'Administrador'        AS rol, 'Administrador Secundario'  AS nombre, 'admin2.prueba@prueba.local'      AS correo, 1 AS activo UNION ALL
    SELECT 'CoordinadorOperativo',        'Coordinadora Prueba',                 'coord.prueba@prueba.local',               1 UNION ALL
    SELECT 'Funcionario',                 'Funcionario Prueba',                  'func.prueba@prueba.local',                1 UNION ALL
    SELECT 'Consulta',                    'Consulta Prueba',                     'consulta.prueba@prueba.local',            1 UNION ALL
    SELECT 'Funcionario',                 'Funcionario Inactivo',                'inactivo.prueba@prueba.local',            0 UNION ALL
    SELECT 'Funcionario',                 'Funcionario Ampliado',                'func.ampliado@prueba.local',              1 UNION ALL
    SELECT 'Consulta',                    'Consulta Limitada',                   'consulta.limitada@prueba.local',          1
) u
JOIN usuarios_Rol r ON r.nombre = u.rol;

SET @u_admin  = (SELECT id FROM usuarios_Usuario WHERE correo = 'admin@expediente.local');
SET @u_admin2 = (SELECT id FROM usuarios_Usuario WHERE correo = 'admin2.prueba@prueba.local');
SET @u_coord  = (SELECT id FROM usuarios_Usuario WHERE correo = 'coord.prueba@prueba.local');
SET @u_func   = (SELECT id FROM usuarios_Usuario WHERE correo = 'func.prueba@prueba.local');
SET @u_cons   = (SELECT id FROM usuarios_Usuario WHERE correo = 'consulta.prueba@prueba.local');
SET @u_ampl   = (SELECT id FROM usuarios_Usuario WHERE correo = 'func.ampliado@prueba.local');
SET @u_limit  = (SELECT id FROM usuarios_Usuario WHERE correo = 'consulta.limitada@prueba.local');

-- ============================================================================
-- 2. PERMISOS POR PANTALLA  (expediente_permisos)
--    Sin filas = pantallas de su rol. Con filas = solo esas (el Tablero siempre va).
-- ============================================================================
USE expediente_permisos;

-- Funcionario ampliado: además de lo suyo, ve Vencimientos y Reportes
INSERT INTO permisos_UsuarioPantalla (usuario_id, pantalla) VALUES
(@u_ampl, 'Tablero'), (@u_ampl, 'Vehiculos'), (@u_ampl, 'Bitacoras'),
(@u_ampl, 'Mantenimientos'), (@u_ampl, 'Vencimientos'), (@u_ampl, 'Reportes');

-- Consulta limitada: solo Tablero y Vehículos
INSERT INTO permisos_UsuarioPantalla (usuario_id, pantalla) VALUES
(@u_limit, 'Tablero'), (@u_limit, 'Vehiculos');

-- ============================================================================
-- 3. CONDUCTORES Y LICENCIAS  (expediente_conductores)
-- ============================================================================
USE expediente_conductores;

INSERT INTO conductor (cedula, nombre, telefono) VALUES
(20000001, 'Roberto Quesada Mena',                          '88001111'),      -- caso normal, licencia vigente
(20000002, 'Lucía Fernández Brenes',                        '88002222'),      -- licencia vencida
(20000003, 'Mauricio Zúñiga Picado',                        '88003333'),      -- licencia por vencer + segunda licencia vigente
(20000004, 'Elena Vindas Corrales',                         '88004444'),      -- sin licencia registrada
(20000005, 'José Ñandú Peña Hernández-Villalobos',          '+50688887777');  -- nombre largo con tildes y teléfono de 12 caracteres

INSERT INTO licencia (id, cedula, tipo, Foto_licencia, venciminento) VALUES
('LIC-P-0001', 20000001, 'B1', 'prueba_lic_0001.jpg', DATE_ADD(CURDATE(), INTERVAL 400 DAY)),
('LIC-P-0002', 20000002, 'C2', 'prueba_lic_0002.jpg', DATE_SUB(CURDATE(), INTERVAL 45 DAY)),
('LIC-P-0003', 20000003, 'B3', 'prueba_lic_0003.jpg', DATE_ADD(CURDATE(), INTERVAL 12 DAY)),
('LIC-P-0004', 20000003, 'A1', 'prueba_lic_0004.jpg', DATE_ADD(CURDATE(), INTERVAL 900 DAY)),
('LIC-P-0005', 20000005, 'B2', 'prueba_lic_0005.jpg', DATE_ADD(CURDATE(), INTERVAL 30 DAY));   -- justo en el límite de 30 días

-- ============================================================================
-- 4. VEHÍCULOS  (expediente_vehiculos)
--    Cubre los 4 estados, ambas unidades de medida y campos opcionales vacíos.
-- ============================================================================
USE expediente_vehiculos;

INSERT INTO vehiculos_Vehiculo
    (tipo_vehiculo_id, conductor_id, estado_vehiculo, placa, marca, modelo, anio, cantidad_ruedas,
     capacidad_carga_kg, lectura_actual, foto_url, codigo_qr, carpeta_onedrive)
SELECT t.id, v.conductor, v.estado, v.placa, v.marca, v.modelo, v.anio, v.ruedas, v.capacidad, v.lectura,
       NULL, NULL, v.carpeta
FROM (
    SELECT 'Automóvil' AS tipo, 20000001 AS conductor, 'Activo'          AS estado, 'PRB-001' AS placa, 'Toyota'     AS marca, 'Corolla'     AS modelo, 2022 AS anio, 4  AS ruedas, NULL      AS capacidad, 45200.5  AS lectura, 'https://onedrive.live.com/prueba/PRB-001' AS carpeta UNION ALL
    SELECT 'Pickup',              20000002,         'Activo',           'PRB-002',           'Nissan',                'Frontier',                  2019,         4,            1000.0,                98000.0,              'https://onedrive.live.com/prueba/PRB-002' UNION ALL
    SELECT 'Camión',              20000003,         'EnTaller',         'PRB-003',           'Hino',                  '500 Serie FC',              2017,         6,            8000.0,                152340.0,             'https://onedrive.live.com/prueba/PRB-003' UNION ALL
    SELECT 'Moto',                NULL,             'Activo',           'PRB-004',           'Honda',                 'XR 150L',                   2021,         2,            NULL,                  12000.0,              NULL UNION ALL
    SELECT 'Maquinaria amarilla', 20000005,         'Activo',           'PRB-005',           'Caterpillar',           'Retroexcavadora 420F',      2018,         4,            NULL,                  3520.5,               'https://onedrive.live.com/prueba/PRB-005' UNION ALL
    SELECT 'Camión',              NULL,             'FueraDeServicio',  'PRB-006',           'Isuzu',                 'NPR',                       2008,         6,            4500.0,                210000.0,             NULL UNION ALL
    SELECT 'Pickup',              NULL,             'DadoDeBaja',       'PRB-007',           'Mitsubishi',            'L200',                      2005,         4,            900.0,                 305000.0,             NULL UNION ALL
    SELECT 'Automóvil',           NULL,             'Activo',           'PRB-008',           'Suzuki',                'Swift',                     YEAR(CURDATE()), 4,         NULL,                  0.0,                  NULL UNION ALL
    SELECT 'Maquinaria amarilla', NULL,             'EnTaller',         'PRB-009',           'Komatsu',               'Niveladora GD655',          2015,         6,            NULL,                  8110.0,               'https://onedrive.live.com/prueba/PRB-009' UNION ALL
    SELECT 'Pickup',              20000001,         'Activo',           'PRB-010',           'Toyota',                'Hilux',                     2023,         4,            1200.0,                15600.0,              'https://onedrive.live.com/prueba/PRB-010'
) v
JOIN vehiculos_TipoVehiculo t ON t.nombre = v.tipo;

-- El QR de cada ficha es su propia dirección (PRB-008 queda sin QR a propósito)
UPDATE vehiculos_Vehiculo SET codigo_qr = CONCAT('/Vehiculos/Ficha/', id)
 WHERE placa LIKE 'PRB-%' AND placa <> 'PRB-008';

SET @v1  = (SELECT id FROM vehiculos_Vehiculo WHERE placa = 'PRB-001');
SET @v2  = (SELECT id FROM vehiculos_Vehiculo WHERE placa = 'PRB-002');
SET @v3  = (SELECT id FROM vehiculos_Vehiculo WHERE placa = 'PRB-003');
SET @v4  = (SELECT id FROM vehiculos_Vehiculo WHERE placa = 'PRB-004');
SET @v5  = (SELECT id FROM vehiculos_Vehiculo WHERE placa = 'PRB-005');
SET @v6  = (SELECT id FROM vehiculos_Vehiculo WHERE placa = 'PRB-006');
SET @v7  = (SELECT id FROM vehiculos_Vehiculo WHERE placa = 'PRB-007');
SET @v8  = (SELECT id FROM vehiculos_Vehiculo WHERE placa = 'PRB-008');
SET @v9  = (SELECT id FROM vehiculos_Vehiculo WHERE placa = 'PRB-009');
SET @v10 = (SELECT id FROM vehiculos_Vehiculo WHERE placa = 'PRB-010');

-- ============================================================================
-- 5. BITÁCORAS  (expediente_bitacoras)
--    Las lecturas son consecutivas y terminan en la lectura actual de cada vehículo.
--    (vehiculo, conductor = cédula, usuario = id del usuario que la registró)
-- ============================================================================
USE expediente_bitacoras;

INSERT INTO bitacora (vehiculo, conductor, usuario, fecha, lectura_inicial, lectura_final, ruta, foto_kilometraje) VALUES
-- PRB-001: tres viajes seguidos
(@v1, 20000001, @u_func,  TIMESTAMP(DATE_SUB(CURDATE(), INTERVAL 12 DAY), '07:30:00'), 44950.0, 45010.5, 'Cartago centro - Oreamuno - Cartago centro', NULL),
(@v1, 20000001, @u_func,  TIMESTAMP(DATE_SUB(CURDATE(), INTERVAL 6 DAY),  '13:10:00'), 45010.5, 45120.0, 'Oreamuno - San José (reunión en el MOPT) y regreso', NULL),
(@v1, 20000001, @u_coord, TIMESTAMP(DATE_SUB(CURDATE(), INTERVAL 1 DAY),  '08:00:00'), 45120.0, 45200.5, 'Inspección de caminos en San Rafael y Cot', NULL),
-- PRB-002: viaje largo y viaje sin recorrido (lectura final = inicial)
(@v2, 20000002, @u_func,  TIMESTAMP(DATE_SUB(CURDATE(), INTERVAL 9 DAY),  '06:00:00'), 97800.0, 97910.3, 'Oreamuno - Limón (entrega de materiales) y regreso', NULL),
(@v2, 20000002, @u_func,  TIMESTAMP(DATE_SUB(CURDATE(), INTERVAL 3 DAY),  '15:45:00'), 97910.3, 98000.0, 'Bodega municipal - Cervantes - bodega municipal', NULL),
-- PRB-003: camión, antes de entrar a taller; conductor con licencia por vencer
(@v3, 20000003, @u_func,  TIMESTAMP(DATE_SUB(CURDATE(), INTERVAL 20 DAY), '05:30:00'), 152000.0, 152340.0, 'Recolección de escombros: Cartago - relleno sanitario', NULL),
-- PRB-004: moto sin conductor asignado, la usa otra persona
(@v4, 20000005, @u_func,  TIMESTAMP(DATE_SUB(CURDATE(), INTERVAL 5 DAY),  '09:20:00'), 11950.0, 12000.0, 'Notificaciones en Cervantes', NULL),
-- PRB-005: maquinaria por horas
(@v5, 20000005, @u_func,  TIMESTAMP(DATE_SUB(CURDATE(), INTERVAL 14 DAY), '07:00:00'), 3500.0, 3508.5, 'Limpieza de alcantarillas, calle Oreamuno', NULL),
(@v5, 20000005, @u_func,  TIMESTAMP(DATE_SUB(CURDATE(), INTERVAL 7 DAY),  '07:00:00'), 3508.5, 3520.5, 'Reparación de talud, Cipreses', NULL),
-- Conductor sin licencia registrada usando el vehículo nuevo (para revisar el caso)
(@v8, 20000004, @u_func,  TIMESTAMP(DATE_SUB(CURDATE(), INTERVAL 2 DAY),  '10:00:00'), 0.0, 0.0, 'Traslado interno, sin recorrido', NULL);

-- ============================================================================
-- 6. MANTENIMIENTO  (expediente_mantenimiento)
--    Sistemas: 1 Motor, 2 Transmisión, 3 Tren motriz, 4 Frenos, 5 Eje y diferencial,
--              6 Sistema eléctrico, 7 Combustible, 8 Llantas y suspensión
-- ============================================================================
USE expediente_mantenimiento;

INSERT INTO Taller (nombre, telefono) VALUES ('Taller El Cartago (prueba)', '25511234');
SET @t1 = LAST_INSERT_ID();
INSERT INTO Taller (nombre, telefono) VALUES ('Frenos y Suspensión Oreamuno (prueba)', NULL);   -- sin teléfono
SET @t2 = LAST_INSERT_ID();
INSERT INTO Taller (nombre, telefono) VALUES ('Electro Diésel Cervantes (prueba)', '25529876');
SET @t3 = LAST_INSERT_ID();

-- Planes de mantenimiento por tipo de vehículo
INSERT INTO PlanMantenimiento (tipo_vehiculo_id, sistema_id, descripcion, intervalo_km, intervalo_horas, intervalo_meses)
SELECT t.id, p.sistema, p.descripcion, p.km, p.horas, p.meses
FROM (
    SELECT 'Automóvil' AS tipo, 1 AS sistema, '[PRUEBA] Cambio de aceite y filtros'   AS descripcion, 5000  AS km, NULL AS horas, 6    AS meses UNION ALL
    SELECT 'Automóvil',         4,           '[PRUEBA] Revisión de frenos',                          20000,        NULL,          NULL      UNION ALL
    SELECT 'Pickup',            1,           '[PRUEBA] Cambio de aceite y filtros',                  5000,         NULL,          6         UNION ALL
    SELECT 'Camión',            4,           '[PRUEBA] Revisión de frenos y balatas',                15000,        NULL,          NULL      UNION ALL
    SELECT 'Moto',              1,           '[PRUEBA] Servicio general (solo por tiempo)',          NULL,         NULL,          6         UNION ALL
    SELECT 'Maquinaria amarilla', 1,         '[PRUEBA] Cambio de aceite hidráulico y motor',         NULL,         250,           NULL
) p
JOIN expediente_vehiculos.vehiculos_TipoVehiculo t ON t.nombre = p.tipo;

-- m1 Cerrada, preventivo, hace 5 meses (con repuestos)
INSERT INTO Mantenimiento (vehiculo_id, sistema_id, taller_id, estado_orden, autorizado_por, tipo, descripcion, fecha, lectura, costo, factura_url, resolucion)
VALUES (@v1, 1, @t1, 'Cerrada', @u_coord, 'Preventivo', '[PRUEBA] Cambio de aceite y filtros', DATE_SUB(CURDATE(), INTERVAL 5 MONTH), 40000.0, 85000.00, 'https://facturas.prueba.local/fe-0001.pdf', 'Trabajo concluido sin novedad');
SET @m1 = LAST_INSERT_ID();
-- m2 Cerrada, correctivo, hace 3 meses
INSERT INTO Mantenimiento (vehiculo_id, sistema_id, taller_id, estado_orden, autorizado_por, tipo, descripcion, fecha, lectura, costo, factura_url, resolucion)
VALUES (@v1, 4, @t2, 'Cerrada', @u_admin, 'Correctivo', '[PRUEBA] Cambio de pastillas y rectificado de discos', DATE_SUB(CURDATE(), INTERVAL 3 MONTH), 43000.0, 150000.00, 'https://facturas.prueba.local/fe-0002.pdf', 'Se reemplazaron pastillas delanteras');
SET @m2 = LAST_INSERT_ID();
-- m3 Cerrada, correctivo, hace 2 meses, costo alto
INSERT INTO Mantenimiento (vehiculo_id, sistema_id, taller_id, estado_orden, autorizado_por, tipo, descripcion, fecha, lectura, costo, factura_url, resolucion)
VALUES (@v2, 2, @t1, 'Cerrada', @u_coord, 'Correctivo', '[PRUEBA] Reparación de caja de cambios', DATE_SUB(CURDATE(), INTERVAL 2 MONTH), 95000.0, 420000.00, 'https://facturas.prueba.local/fe-0003.pdf', 'Se cambió kit de embrague');
SET @m3 = LAST_INSERT_ID();
-- m4 Solicitada (pendiente de autorizar), sin taller ni autorizante
INSERT INTO Mantenimiento (vehiculo_id, sistema_id, taller_id, estado_orden, autorizado_por, tipo, descripcion, fecha, lectura, costo, factura_url, resolucion)
VALUES (@v2, 8, NULL, 'Solicitada', NULL, 'Preventivo', '[PRUEBA] Alineación, balanceo y rotación de llantas', DATE_SUB(CURDATE(), INTERVAL 2 DAY), 98000.0, 0.00, NULL, NULL);
SET @m4 = LAST_INSERT_ID();
-- m5 EnTaller (camión), correctivo por accidente
INSERT INTO Mantenimiento (vehiculo_id, sistema_id, taller_id, estado_orden, autorizado_por, tipo, descripcion, fecha, lectura, costo, factura_url, resolucion)
VALUES (@v3, 5, @t1, 'EnTaller', @u_coord, 'Correctivo', '[PRUEBA] Reparación de eje trasero tras choque', DATE_SUB(CURDATE(), INTERVAL 10 DAY), 152340.0, 0.00, NULL, NULL);
SET @m5 = LAST_INSERT_ID();
-- m6 Rechazada, con motivo
INSERT INTO Mantenimiento (vehiculo_id, sistema_id, taller_id, estado_orden, autorizado_por, tipo, descripcion, fecha, lectura, costo, factura_url, resolucion)
VALUES (@v4, 6, NULL, 'Rechazada', NULL, 'Correctivo', '[PRUEBA] Cambio completo de sistema eléctrico', DATE_SUB(CURDATE(), INTERVAL 15 DAY), 11900.0, 0.00, NULL, 'Rechazada: el costo cotizado supera lo presupuestado; cotizar de nuevo con otro taller.');
SET @m6 = LAST_INSERT_ID();
-- m7 Cerrada, maquinaria (lectura en horas)
INSERT INTO Mantenimiento (vehiculo_id, sistema_id, taller_id, estado_orden, autorizado_por, tipo, descripcion, fecha, lectura, costo, factura_url, resolucion)
VALUES (@v5, 1, @t3, 'Cerrada', @u_coord, 'Preventivo', '[PRUEBA] Servicio de 250 horas', DATE_SUB(CURDATE(), INTERVAL 1 MONTH), 3500.0, 230000.00, 'https://facturas.prueba.local/fe-0007.pdf', 'Servicio completo');
SET @m7 = LAST_INSERT_ID();
-- m8 EnTaller (maquinaria)
INSERT INTO Mantenimiento (vehiculo_id, sistema_id, taller_id, estado_orden, autorizado_por, tipo, descripcion, fecha, lectura, costo, factura_url, resolucion)
VALUES (@v9, 3, @t3, 'EnTaller', @u_admin, 'Correctivo', '[PRUEBA] Reparación de tren motriz', DATE_SUB(CURDATE(), INTERVAL 4 DAY), 8110.0, 0.00, NULL, NULL);
SET @m8 = LAST_INSERT_ID();
-- m9 Cerrada, camión fuera de servicio, costo muy alto y accidente
INSERT INTO Mantenimiento (vehiculo_id, sistema_id, taller_id, estado_orden, autorizado_por, tipo, descripcion, fecha, lectura, costo, factura_url, resolucion)
VALUES (@v6, 5, @t2, 'Cerrada', @u_admin, 'Correctivo', '[PRUEBA] Reparación mayor de eje y suspensión tras volcamiento', DATE_SUB(CURDATE(), INTERVAL 4 MONTH), 209000.0, 1250000.00, 'https://facturas.prueba.local/fe-0009.pdf', 'Se dictaminó no rentable seguir invirtiendo; queda fuera de servicio');
SET @m9 = LAST_INSERT_ID();
-- m10 Autorizada (lista para ingresar a taller), predictivo
INSERT INTO Mantenimiento (vehiculo_id, sistema_id, taller_id, estado_orden, autorizado_por, tipo, descripcion, fecha, lectura, costo, factura_url, resolucion)
VALUES (@v1, 7, NULL, 'Autorizada', @u_coord, 'Predictivo', '[PRUEBA] Análisis de inyectores por consumo elevado', DATE_SUB(CURDATE(), INTERVAL 1 DAY), 45200.5, 0.00, NULL, NULL);
SET @m10 = LAST_INSERT_ID();
-- m11 Solicitada por un funcionario
INSERT INTO Mantenimiento (vehiculo_id, sistema_id, taller_id, estado_orden, autorizado_por, tipo, descripcion, fecha, lectura, costo, factura_url, resolucion)
VALUES (@v10, 8, NULL, 'Solicitada', NULL, 'Preventivo', '[PRUEBA] Cambio de llantas traseras por desgaste', CURDATE(), 15600.0, 0.00, NULL, NULL);
SET @m11 = LAST_INSERT_ID();
-- m12 Cerrada, predictivo, hace 1 mes
INSERT INTO Mantenimiento (vehiculo_id, sistema_id, taller_id, estado_orden, autorizado_por, tipo, descripcion, fecha, lectura, costo, factura_url, resolucion)
VALUES (@v2, 6, @t3, 'Cerrada', @u_coord, 'Predictivo', '[PRUEBA] Diagnóstico de batería y alternador', DATE_SUB(CURDATE(), INTERVAL 1 MONTH), 97000.0, 60000.00, 'https://facturas.prueba.local/fe-0012.pdf', 'Batería en buen estado');
SET @m12 = LAST_INSERT_ID();
-- m13 Cerrada este mes (para que el gráfico mensual tenga barra actual)
INSERT INTO Mantenimiento (vehiculo_id, sistema_id, taller_id, estado_orden, autorizado_por, tipo, descripcion, fecha, lectura, costo, factura_url, resolucion)
VALUES (@v10, 1, @t1, 'Cerrada', @u_coord, 'Preventivo', '[PRUEBA] Primer servicio de 15 000 km', DATE_SUB(CURDATE(), INTERVAL 3 DAY), 15500.0, 45000.00, 'https://facturas.prueba.local/fe-0013.pdf', 'Servicio de garantía');
SET @m13 = LAST_INSERT_ID();

-- Repuestos (costo unitario). Hay órdenes con varios, con uno y sin ninguno (m4, m6, m10, m11).
INSERT INTO Repuesto (mantenimiento_id, descripcion, cantidad, costo) VALUES
(@m1,  'Filtro de aceite',            1, 7500.00),
(@m1,  'Aceite sintético 5W-30 (litro)', 4, 6500.00),
(@m2,  'Juego de pastillas delanteras', 1, 45000.00),
(@m2,  'Disco de freno',              2, 38000.00),
(@m3,  'Kit de embrague',             1, 250000.00),
(@m5,  'Brazo de suspensión trasero', 2, 95000.00),
(@m7,  'Filtro hidráulico',           2, 28000.00),
(@m9,  'Eje trasero reconstruido',    1, 780000.00),
(@m9,  'Amortiguador',                4, 42000.00),
(@m13, 'Filtro de aceite',            1, 7500.00);

-- Accidentes: uno con todos los datos y otro con datos incompletos
INSERT INTO Accidente (mantenimiento_id, fecha, numero_parte_transito, numero_caso_ins, cubre_dano, foto_dano_url) VALUES
(@m9, DATE_SUB(CURDATE(), INTERVAL 125 DAY), 'PT-2026-0457', 'INS-8841203', 'INS (póliza todo riesgo)', NULL),
(@m5, DATE_SUB(CURDATE(), INTERVAL 11 DAY),  'PT-2026-0512', NULL,          'Municipalidad de Oreamuno', NULL);

-- ============================================================================
-- 7. VENCIMIENTOS Y ALERTAS  (expediente_alerta_vencimientos)
-- ============================================================================
USE expediente_alerta_vencimientos;

INSERT INTO TipoVencimiento (nombre)
SELECT v.nombre FROM (SELECT 'RTV' AS nombre UNION ALL SELECT 'Marchamo' UNION ALL SELECT 'Póliza') v
WHERE NOT EXISTS (SELECT 1 FROM TipoVencimiento t WHERE t.nombre = v.nombre);

SET @tv_rtv      = (SELECT MIN(id) FROM TipoVencimiento WHERE nombre = 'RTV');
SET @tv_marchamo = (SELECT MIN(id) FROM TipoVencimiento WHERE nombre = 'Marchamo');
SET @tv_poliza   = (SELECT MIN(id) FROM TipoVencimiento WHERE nombre = 'Póliza');

-- Vigentes, por vencer, vencidos y casos límite (los que llevan alerta guardan su id en @vn_...)
INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url)
VALUES (@v1, @tv_rtv, DATE_SUB(CURDATE(), INTERVAL 530 DAY), DATE_SUB(CURDATE(), INTERVAL 165 DAY), 'https://documentos.prueba.local/rtv-001-anterior.pdf');   -- renovación anterior (historial)
INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url)
VALUES (@v1, @tv_rtv, DATE_SUB(CURDATE(), INTERVAL 165 DAY), DATE_ADD(CURDATE(), INTERVAL 200 DAY), 'https://documentos.prueba.local/rtv-001.pdf');            -- vigente
INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url)
VALUES (@v1, @tv_marchamo, DATE_SUB(CURDATE(), INTERVAL 345 DAY), DATE_ADD(CURDATE(), INTERVAL 20 DAY), NULL);                                              -- por vencer, sin documento
SET @vn_001_marchamo = LAST_INSERT_ID();
INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url)
VALUES (@v1, @tv_poliza, DATE_SUB(CURDATE(), INTERVAL 362 DAY), DATE_ADD(CURDATE(), INTERVAL 3 DAY), 'https://documentos.prueba.local/poliza-001.pdf');       -- vence en 3 días
SET @vn_001_poliza = LAST_INSERT_ID();
INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url)
VALUES (@v2, @tv_rtv, DATE_SUB(CURDATE(), INTERVAL 380 DAY), DATE_SUB(CURDATE(), INTERVAL 15 DAY), 'https://documentos.prueba.local/rtv-002.pdf');           -- vencida hace 15 días
SET @vn_002_rtv = LAST_INSERT_ID();
INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url)
VALUES (@v2, @tv_marchamo, DATE_SUB(CURDATE(), INTERVAL 365 DAY), CURDATE(), NULL);                                                                         -- vence hoy
SET @vn_002_marchamo = LAST_INSERT_ID();
INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url)
VALUES (@v3, @tv_rtv, DATE_SUB(CURDATE(), INTERVAL 485 DAY), DATE_SUB(CURDATE(), INTERVAL 120 DAY), NULL);                                                  -- vencida hace 4 meses (camión en taller)
INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url)
VALUES (@v3, @tv_poliza, DATE_SUB(CURDATE(), INTERVAL 100 DAY), DATE_ADD(CURDATE(), INTERVAL 265 DAY), 'https://documentos.prueba.local/poliza-003.pdf');
INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url)
VALUES (@v4, @tv_marchamo, DATE_SUB(CURDATE(), INTERVAL 335 DAY), DATE_ADD(CURDATE(), INTERVAL 30 DAY), NULL);                                              -- exactamente 30 días: aún cuenta como "por vencer"
INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url)
VALUES (@v4, @tv_rtv, DATE_SUB(CURDATE(), INTERVAL 334 DAY), DATE_ADD(CURDATE(), INTERVAL 31 DAY), NULL);                                                   -- 31 días: todavía vigente
INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url)
VALUES (@v4, @tv_poliza, CURDATE(), CURDATE(), NULL);                                                                                                       -- emisión = vencimiento (permitido por el CHECK)
INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url)
VALUES (@v5, @tv_marchamo, DATE_SUB(CURDATE(), INTERVAL 366 DAY), DATE_SUB(CURDATE(), INTERVAL 1 DAY), NULL);                                                -- venció ayer, sin alerta (el tablero la genera)
INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url)
VALUES (@v6, @tv_rtv, DATE_SUB(CURDATE(), INTERVAL 765 DAY), DATE_SUB(CURDATE(), INTERVAL 400 DAY), 'https://documentos.prueba.local/rtv-006.pdf');           -- muy vencida (fuera de servicio)
INSERT INTO Vencimiento (vehiculo_id, tipo_vencimiento_id, fecha_emision, fecha_vencimiento, archivo_url)
VALUES (@v10, @tv_marchamo, DATE_SUB(CURDATE(), INTERVAL 200 DAY), DATE_ADD(CURDATE(), INTERVAL 165 DAY), 'https://documentos.prueba.local/marchamo-010.pdf');
-- PRB-007 (dado de baja) y PRB-008 (nuevo) no tienen vencimientos: sirven para ver pantallas vacías.

-- Alertas: sin leer, leídas, ya vencidas, de días anteriores y una sin vencimiento asociado
INSERT INTO Alerta (usuario_id, vehiculo_id, vencimiento_id, tipo, mensaje, fecha_generada, leida) VALUES
(@u_coord, @v1, @vn_001_poliza,   'Póliza',   CONCAT('Póliza del vehículo PRB-001: vence en 3 días (',   DATE_FORMAT(DATE_ADD(CURDATE(), INTERVAL 3 DAY),  '%d/%m/%Y'), ')'), NOW(),                           0),
(@u_coord, @v1, @vn_001_marchamo, 'Marchamo', CONCAT('Marchamo del vehículo PRB-001: vence en 20 días (', DATE_FORMAT(DATE_ADD(CURDATE(), INTERVAL 20 DAY), '%d/%m/%Y'), ')'), NOW(),                           0),
(@u_admin, @v2, @vn_002_rtv,      'RTV',      CONCAT('RTV del vehículo PRB-002: vencida (',              DATE_FORMAT(DATE_SUB(CURDATE(), INTERVAL 15 DAY), '%d/%m/%Y'), ')'), NOW(),                           0),
(@u_admin, @v2, @vn_002_marchamo, 'Marchamo', CONCAT('Marchamo del vehículo PRB-002: vence hoy (',       DATE_FORMAT(CURDATE(), '%d/%m/%Y'), ')'),                            DATE_SUB(NOW(), INTERVAL 1 DAY), 1),
(@u_coord, @v2, @vn_002_rtv,      'RTV',      CONCAT('RTV del vehículo PRB-002: vence en 2 días (',      DATE_FORMAT(DATE_SUB(CURDATE(), INTERVAL 15 DAY), '%d/%m/%Y'), ')'), DATE_SUB(NOW(), INTERVAL 17 DAY), 1),
(@u_coord, @v1, NULL,             'Mantenimiento', 'Mantenimiento preventivo sugerido para PRB-001: superó el intervalo de cambio de aceite.', DATE_SUB(NOW(), INTERVAL 2 DAY), 0);
-- PRB-005 Marchamo (vencido) queda sin alerta a propósito: se crea al abrir el tablero.

-- ============================================================================
SET SQL_SAFE_UPDATES = @safe_anterior;

-- Resumen de lo cargado
SELECT 'Usuarios de prueba'  AS tabla, COUNT(*) AS filas FROM expediente_usuarios.usuarios_Usuario WHERE correo LIKE '%@prueba.local'
UNION ALL SELECT 'Pantallas personalizadas', COUNT(*) FROM expediente_permisos.permisos_UsuarioPantalla
UNION ALL SELECT 'Conductores',  COUNT(*) FROM expediente_conductores.conductor WHERE cedula BETWEEN 20000001 AND 20000099
UNION ALL SELECT 'Licencias',    COUNT(*) FROM expediente_conductores.licencia  WHERE cedula BETWEEN 20000001 AND 20000099
UNION ALL SELECT 'Vehículos',    COUNT(*) FROM expediente_vehiculos.vehiculos_Vehiculo WHERE placa LIKE 'PRB-%'
UNION ALL SELECT 'Bitácoras',    COUNT(*) FROM expediente_bitacoras.bitacora WHERE vehiculo IN (SELECT id FROM expediente_vehiculos.vehiculos_Vehiculo WHERE placa LIKE 'PRB-%')
UNION ALL SELECT 'Mantenimientos', COUNT(*) FROM expediente_mantenimiento.Mantenimiento WHERE descripcion LIKE '[PRUEBA]%'
UNION ALL SELECT 'Vencimientos', COUNT(*) FROM expediente_alerta_vencimientos.Vencimiento WHERE vehiculo_id IN (SELECT id FROM expediente_vehiculos.vehiculos_Vehiculo WHERE placa LIKE 'PRB-%')
UNION ALL SELECT 'Alertas',      COUNT(*) FROM expediente_alerta_vencimientos.Alerta WHERE vehiculo_id IN (SELECT id FROM expediente_vehiculos.vehiculos_Vehiculo WHERE placa LIKE 'PRB-%');
