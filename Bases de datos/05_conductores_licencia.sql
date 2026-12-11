use expediente_conductores;

CREATE TABLE IF NOT EXISTS conductor (
    cedula INT PRIMARY KEY,
    nombre nvarchar(100) NOT NULL,
	telefono  NVARCHAR(12) NOT NULL
);

CREATE TABLE IF NOT EXISTS licencia (
    id nvarchar(12) PRIMARY KEY,
    cedula int NOT NULL,
    tipo nvarchar(2) NOT NULL,
	Foto_licencia  NVARCHAR(64) NOT NULL,
    venciminento date not null,
    CONSTRAINT FK_conductor_licencia FOREIGN KEY (cedula) REFERENCES conductor(cedula)
);

USE expediente_conductores;

-- Conductores
INSERT INTO conductor (cedula, nombre, telefono) VALUES
(10123456, 'Juan Carlos Rojas', '88881234'),
(10234567, 'María Fernanda Soto', '88882345'),
(10345678, 'Luis Alberto Mora', '88883456'),
(10456789, 'Ana Gabriela Jiménez', '88884567'),
(10567890, 'Carlos Enrique Vargas', '88885678'),
(10678901, 'Sofía Rodríguez Chaves', '88886789'),
(10789012, 'Diego Hernández León', '88887890'),
(10890123, 'Valeria Castro Ruiz', '88888901'),
(10901234, 'Andrés González Solano', '88889012'),
(11012345, 'Paula Ramírez Araya', '88890123');

-- Licencias
INSERT INTO licencia (id, cedula, tipo, Foto_licencia, venciminento) VALUES
('LIC000001', 10123456, 'A1', 'juan_rojas.jpg', '2028-05-15'),
('LIC000002', 10234567, 'B1', 'maria_soto.jpg', '2027-11-20'),
('LIC000003', 10345678, 'B2', 'luis_mora.jpg', '2029-03-10'),
('LIC000004', 10456789, 'A2', 'ana_jimenez.jpg', '2026-12-01'),
('LIC000005', 10567890, 'B1', 'carlos_vargas.jpg', '2028-08-25'),
('LIC000006', 10678901, 'C1', 'sofia_rodriguez.jpg', '2029-01-18'),
('LIC000007', 10789012, 'B3', 'diego_hernandez.jpg', '2027-07-30'),
('LIC000008', 10890123, 'A1', 'valeria_castro.jpg', '2026-10-05'),
('LIC000009', 10901234, 'B2', 'andres_gonzalez.jpg', '2028-06-12'),
('LIC000010', 11012345, 'C2', 'paula_ramirez.jpg', '2030-02-28');