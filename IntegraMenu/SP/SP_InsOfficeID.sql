-- =============================================
-- Author:		Maria Camila Arciniegas
-- Create date: 20/04/2016
-- Description:	Creacion de Firmas Online
-- =============================================
CREATE PROCEDURE  [dbo].[SP_InsOfficeID]
								@OfficeID VARCHAR(10)
	
AS
BEGIN
	SET NOCOUNT ON;
  
	IF NOT EXISTS (SELECT OfficeID TAXID FROM OfficeIDOnline WHERE OfficeID = @OfficeID ) 
	BEGIN	
		INSERT INTO [dbo].OfficeIDOnline
           (OfficeID)
		VALUES
           (@OfficeID)

	END
END
