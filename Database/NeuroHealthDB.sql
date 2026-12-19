/*
    Script de Base de Datos - NeuroHealth Desktop
    Base de datos: NeuroHealthDB (SQL Server / LocalDB)
    Crea las tablas Pacientes y Observaciones, restricciones clínicas e índices,
    e inserta datos iniciales de prueba.
*/

IF DB_ID('NeuroHealthDB') IS NOT NULL
BEGIN
    ALTER DATABASE NeuroHealthDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE NeuroHealthDB;
END
GO

CREATE DATABASE NeuroHealthDB;
GO

USE NeuroHealthDB;
GO

CREATE TABLE Pacientes
(
    IdPaciente INT IDENTITY(1,1) NOT NULL,
    TipoPaciente NVARCHAR(20) NOT NULL,
    Dni INT NOT NULL,
    NombreApellido NVARCHAR(100) NOT NULL,
    Edad INT NOT NULL,
    Motivo NVARCHAR(50) NOT NULL,
    Pulso INT NOT NULL,
    Temperatura DECIMAL(4,1) NOT NULL,
    Presion NVARCHAR(20) NOT NULL,
    Saturacion INT NOT NULL,
    Dolor INT NOT NULL,
    FechaIngreso DATETIME2 NOT NULL,
    Nivel NVARCHAR(20) NOT NULL,
    RequiereCamilla BIT NULL,
    AdultoResponsable NVARCHAR(100) NULL,

    CONSTRAINT PK_Pacientes PRIMARY KEY (IdPaciente),
    CONSTRAINT UQ_Pacientes_Dni UNIQUE (Dni),

    CONSTRAINT CK_Pacientes_TipoPaciente 
        CHECK (TipoPaciente IN ('Guardia', 'Pediatrico')),

    CONSTRAINT CK_Pacientes_Nivel 
        CHECK (Nivel IN ('SinEvaluar', 'Verde', 'Amarillo', 'Rojo')),

    CONSTRAINT CK_Pacientes_Edad 
        CHECK (Edad >= 0),

    CONSTRAINT CK_Pacientes_Pulso 
        CHECK (Pulso > 0),

    CONSTRAINT CK_Pacientes_Temperatura 
        CHECK (Temperatura >= 30 AND Temperatura <= 45),

    CONSTRAINT CK_Pacientes_Saturacion 
        CHECK (Saturacion >= 0 AND Saturacion <= 100),

    CONSTRAINT CK_Pacientes_Dolor 
        CHECK (Dolor >= 0 AND Dolor <= 10),

    CONSTRAINT CK_Pacientes_DatosPorTipo
        CHECK
        (
            (TipoPaciente = 'Guardia' AND RequiereCamilla IS NOT NULL AND AdultoResponsable IS NULL)
            OR
            (TipoPaciente = 'Pediatrico' AND RequiereCamilla IS NULL AND AdultoResponsable IS NOT NULL)
        )
);
GO

CREATE TABLE Observaciones
(
    IdObservacion INT IDENTITY(1,1) NOT NULL,
    DniPaciente INT NOT NULL,
    Fecha DATETIME2 NOT NULL,
    Texto NVARCHAR(500) NOT NULL,

    CONSTRAINT PK_Observaciones PRIMARY KEY (IdObservacion),

    CONSTRAINT FK_Observaciones_Pacientes 
        FOREIGN KEY (DniPaciente) 
        REFERENCES Pacientes(Dni)
        ON DELETE CASCADE
);
GO

CREATE INDEX IX_Observaciones_DniPaciente
ON Observaciones(DniPaciente);
GO

CREATE INDEX IX_Pacientes_Nivel
ON Pacientes(Nivel);
GO

INSERT INTO Pacientes
(
    TipoPaciente, Dni, NombreApellido, Edad, Motivo,
    Pulso, Temperatura, Presion, Saturacion, Dolor,
    FechaIngreso, Nivel, RequiereCamilla, AdultoResponsable
)
VALUES
(
    'Guardia', 30111222, 'Juan Perez', 45, 'DolorToracico',
    130, 37.8, '130/90', 92, 8,
    SYSDATETIME(), 'SinEvaluar', 1, NULL
),
(
    'Pediatrico', 50111222, 'Lucia Gomez', 8, 'Fiebre',
    115, 39.2, '100/70', 96, 6,
    SYSDATETIME(), 'SinEvaluar', NULL, 'Maria Gomez'
),
(
    'Guardia', 28123456, 'Carlos Martinez', 60, 'ControlGeneral',
    80, 36.7, '120/80', 98, 2,
    SYSDATETIME(), 'SinEvaluar', 0, NULL
);
GO

INSERT INTO Observaciones
(
    DniPaciente, Fecha, Texto
)
VALUES
(
    30111222, SYSDATETIME(), 'Paciente ingresa con dolor torácico y requiere evaluación prioritaria.'
);
GO

SELECT * FROM Pacientes;
SELECT * FROM Observaciones;
GO
