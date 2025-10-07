USE [BookRadarDB];
GO

-- 1️⃣ Crear tabla si no existe
IF OBJECT_ID('dbo.HistorialBusquedas','U') IS NULL
BEGIN
    CREATE TABLE dbo.HistorialBusquedas(
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        Autor           NVARCHAR(200) NOT NULL,
        Titulo          NVARCHAR(500) NOT NULL,
        AnioPublicacion INT NULL,
        Editorial       NVARCHAR(200) NULL,
        FechaConsulta   DATETIME2(7) NOT NULL DEFAULT SYSUTCDATETIME()
    );
END
GO

-- 2️⃣ Índice para búsquedas por Autor/Título/Fecha
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_HistorialBusquedas_Autor_Titulo_Fecha'
      AND object_id = OBJECT_ID('dbo.HistorialBusquedas')
)
BEGIN
    CREATE INDEX IX_HistorialBusquedas_Autor_Titulo_Fecha
        ON dbo.HistorialBusquedas(Autor, Titulo, FechaConsulta DESC);
END
GO

-- 3️⃣ Índice único para evitar duplicados de (Autor, Título)
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_HistorialBusquedas_Autor_Titulo'
      AND object_id = OBJECT_ID('dbo.HistorialBusquedas')
)
BEGIN
    CREATE UNIQUE INDEX IX_HistorialBusquedas_Autor_Titulo
        ON dbo.HistorialBusquedas (Autor, Titulo);
END
GO
