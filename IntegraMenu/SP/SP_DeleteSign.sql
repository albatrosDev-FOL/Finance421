-- =============================================
-- Author:		Maria Camila Arciniegas
-- Create date: 20/04/2016
-- Description:	Eliminacion de Firmas Online
-- =============================================
CREATE PROCEDURE  [dbo].[SP_DeleteSign]
								@OfficeID VARCHAR(10),
								@Sign VARCHAR(10)
AS
BEGIN
	SET NOCOUNT ON;
		DELETE  [dbo].[OfficeId-SignOnline]  WHERE   (OfficeID) = @OfficeID AND [Sign] = @Sign
		DELETE [SignOnline] where NOT [Sign] In (Select [Sign] From [OfficeId-SignOnline])		
END