-- =============================================
-- Author:		Maria Camila Arciniegas
-- Create date: 20/04/2016
-- Description:	Creacion de Firmas Online
-- =============================================
CREATE PROCEDURE  [dbo].[SP_LoadOfficeIDSign] @OfficeID VARCHAR(10)
						
AS
BEGIN
	SET NOCOUNT ON;
	SELECT *  FROM [OfficeId-SignOnline]  WHERE OfficeID = @OfficeID
END
