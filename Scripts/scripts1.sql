-- 1️⃣ Crear login y usuario base
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'app_user')
BEGIN
    CREATE LOGIN [app_user] WITH PASSWORD = 'TuPasswordFuerte123';
END
GO

-- 2️⃣ Crear base de datos si no existe
IF DB_ID('BookRadarDB') IS NULL
BEGIN
    CREATE DATABASE [BookRadarDB];
END
GO

USE [BookRadarDB];
GO

-- 3️⃣ Crear usuario y asignar rol db_owner
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'app_user')
BEGIN
    CREATE USER [app_user] FOR LOGIN [app_user];
    EXEC sp_addrolemember 'db_owner', 'app_user';
END
GO
