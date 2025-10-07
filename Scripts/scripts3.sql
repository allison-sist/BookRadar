USE [BookRadarDB];
GO

-- 1️⃣ Stored Procedure: inserta solo si no existe uno similar en los últimos 60 segundos
IF OBJECT_ID('dbo.sp_InsertarBusquedaIfNotRecent','P') IS NULL
EXEC('
CREATE PROCEDURE dbo.sp_InsertarBusquedaIfNotRecent
    @Autor NVARCHAR(200),
    @Titulo NVARCHAR(500),
    @Anio INT = NULL,
    @Editorial NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.HistorialBusquedas
        WHERE Autor = @Autor
          AND Titulo = @Titulo
          AND FechaConsulta > DATEADD(SECOND, -60, SYSUTCDATETIME())
    )
    BEGIN
        INSERT INTO dbo.HistorialBusquedas (Autor, Titulo, AnioPublicacion, Editorial, FechaConsulta)
        VALUES (@Autor, @Titulo, @Anio, @Editorial, SYSUTCDATETIME());
    END
END
');
GO
