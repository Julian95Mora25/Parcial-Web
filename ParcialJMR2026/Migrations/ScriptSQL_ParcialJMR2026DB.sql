-- ============================================================
--  Script SQL equivalente a la migración InitialCreate
--  Base de datos: ParcialJMR2026DB  |  SQL Server
-- ============================================================

-- Crear la base de datos (ejecutar solo si no existe)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'ParcialJMR2026DB')
BEGIN
    CREATE DATABASE ParcialJMR2026DB;
END
GO

USE ParcialJMR2026DB;
GO

-- ── Tabla Preguntas ──────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Preguntas' AND xtype='U')
BEGIN
    CREATE TABLE Preguntas (
        Id        INT           IDENTITY(1,1) PRIMARY KEY,
        Enunciado NVARCHAR(500) NOT NULL,
        Categoria NVARCHAR(100) NOT NULL,
        Estado    NVARCHAR(50)  NOT NULL DEFAULT 'Sin Resolver'
    );
END
GO

-- ── Tabla Respuestas ─────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Respuestas' AND xtype='U')
BEGIN
    CREATE TABLE Respuestas (
        Id            INT            IDENTITY(1,1) PRIMARY KEY,
        Contenido     NVARCHAR(2000) NOT NULL,
        PreguntaId    INT            NOT NULL,
        FechaCreacion DATETIME2      NOT NULL DEFAULT GETDATE(),

        CONSTRAINT FK_Respuestas_Preguntas_PreguntaId
            FOREIGN KEY (PreguntaId)
            REFERENCES Preguntas(Id)
            ON DELETE CASCADE
    );

    CREATE INDEX IX_Respuestas_PreguntaId ON Respuestas(PreguntaId);
END
GO

-- ============================================================
--  Queries de verificación
-- ============================================================
SELECT * FROM Preguntas;
SELECT * FROM Respuestas;
