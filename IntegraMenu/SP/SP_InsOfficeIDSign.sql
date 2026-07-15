-- =============================================
-- Author:		Maria Camila Arciniegas
-- Create date: 20/04/2016
-- Description:	Creacion de Firmas Online
-- =============================================
CREATE PROCEDURE  [dbo].[SP_InsOfficeIDSign]
								@OfficeID VARCHAR(10),
								@Sign VARCHAR(10)
	
AS
BEGIN
	SET NOCOUNT ON;
  
	IF NOT EXISTS (SELECT *  FROM [OfficeId-SignOnline] WHERE OfficeID = @OfficeID  AND [Sign]=@Sign) 
	BEGIN
		INSERT INTO [dbo].[OfficeId-SignOnline]
           (OfficeID, [Sign])
		VALUES
           (@OfficeID,@Sign)

	END
END