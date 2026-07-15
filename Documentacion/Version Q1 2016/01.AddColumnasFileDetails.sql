USE [Backoffice]
GO 
IF NOT EXISTS(SELECT * FROM sys.columns WHERE [name] = N'NoDocumento' AND [object_id] = OBJECT_ID(N'FileDetails'))
BEGIN
    ALTER TABLE [FileDetails] ADD NoDocumento VARCHAR(20) NULL;
END
IF NOT EXISTS(SELECT * FROM sys.columns WHERE [name] = N'Tipodocumento' AND [object_id] = OBJECT_ID(N'FileDetails'))
BEGIN
    ALTER TABLE [FileDetails] ADD Tipodocumento INT NULL;
END