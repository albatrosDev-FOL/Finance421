CREATE PROCEDURE IU_InsertSP(@Nombre varchar(50),@Description varchar(max),@date datetime)
AS
BEGIN
DECLARE @ID int

INSERT INTO [Backoffice].[dbo].[IUSP]
           ([Name]
           ,[Description]
           ,[Date])
     VALUES
           (@Nombre,@Description,@date)


Set @ID=SCOPE_IDENTITY()

Select @ID
END

