
-- =============================================
-- Author:		Juan Herrera
-- Create date: 13/01/2017
-- Description:	Lista Sucursales
-- =============================================
CREATE PROCEDURE AD_ListSucursales
	-- Add the parameters for the stored procedure here
	
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT [ID],[Name] from [dbo].[TravelAgencyBranches]
END

