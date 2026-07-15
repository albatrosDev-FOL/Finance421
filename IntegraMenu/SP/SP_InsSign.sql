-- =============================================
-- Author:		Maria Camila Arciniegas
-- Create date: 20/04/2016
-- Description:	Creacion de Firmas Online
-- =============================================
CREATE PROCEDURE  [dbo].[SP_InsSign]
								@Sign VARCHAR(10)
	
AS
BEGIN
	SET NOCOUNT ON;
  
	IF NOT EXISTS (SELECT [Sign] TAXID FROM [SignOnline] WHERE [Sign] = @Sign ) 
	BEGIN	
		INSERT INTO [dbo].[SignOnline]
           ([Sign])
		VALUES
           (@Sign)

	END
END

