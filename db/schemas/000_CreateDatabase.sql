/* 000_CreateDatabase.sql
   Creates the HistoryTimeline database and its three schemas.
   Safe to re-run. */

USE master;
GO

IF DB_ID(N'HistoryTimeline') IS NULL
BEGIN
    CREATE DATABASE HistoryTimeline;
END
GO

-- Simple recovery: no log backups needed on a dev box
ALTER DATABASE HistoryTimeline SET RECOVERY SIMPLE;
GO

USE HistoryTimeline;
GO

-- core = clean data the API reads
IF SCHEMA_ID(N'core') IS NULL EXEC (N'CREATE SCHEMA core AUTHORIZATION dbo;');
-- stg  = raw rows landed by PowerShell
IF SCHEMA_ID(N'stg')  IS NULL EXEC (N'CREATE SCHEMA stg AUTHORIZATION dbo;');
-- etl  = merge/parse procedures and load-run logging
IF SCHEMA_ID(N'etl')  IS NULL EXEC (N'CREATE SCHEMA etl AUTHORIZATION dbo;');
GO

-- Verify
SELECT DB_NAME()          AS DatabaseName,
       name               AS SchemaName
FROM   sys.schemas
WHERE  name IN (N'core', N'stg', N'etl')
ORDER  BY name;