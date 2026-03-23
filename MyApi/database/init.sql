IF DB_ID(N'PortalExerciseDb') IS NULL
BEGIN
    CREATE DATABASE PortalExerciseDb;
END;
GO

USE PortalExerciseDb;
GO

SELECT name AS TableName
FROM sys.tables
ORDER BY name;
