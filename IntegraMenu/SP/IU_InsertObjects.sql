CREATE PROCEDURE IU_InsertObjects(@Nombre varchar(50),@IUObjectstypeID int,@PathFile varchar(100),@IUVersionID int,@IUSPID int,@ObjectBinary as varchar(MAX))
AS
BEGIN
	INSERT INTO [Backoffice].[dbo].[IUObjects]
           ([Name]
           ,[ObjectBinary]
           ,[IUObjectstypeID]
           ,[PathFile]
           ,[IUVersionID]
           ,[IUSPID])
     VALUES
           (@Nombre,@ObjectBinary,@IUObjectstypeID,@PathFile,@IUVersionID,@IUSPID)
END