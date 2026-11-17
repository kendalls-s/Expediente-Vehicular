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

