USE [Backoffice]
GO

/****** Object:  StoredProcedure [dbo].[sp_ReadPasajerosAdicionales]    Script Date: 13/01/2016 02:56:14 p.m. ******/
DROP PROCEDURE [dbo].[sp_ReadPasajerosAdicionales]
GO

/****** Object:  StoredProcedure [dbo].[sp_ReadPasajerosAdicionales]    Script Date: 13/01/2016 02:56:14 p.m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[sp_ReadPasajerosAdicionales]
	-- Add the parameters for the stored procedure here
	@FileDetailsId int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT [PasajerosAdicionales].[ID]
      ,[FileDelatisID]
      ,[NombreApellido]
      ,[NoDocumento]
      ,[TipoDocumento]
	  ,[FileDelatisID] AS Element
	  ,IdentificationDocuments.Name AS TipoDocValue
	FROM [dbo].[PasajerosAdicionales]
	LEFT JOIN IdentificationDocuments ON IdentificationDocuments.ID = [PasajerosAdicionales].TipoDocumento
	WHERE [FileDelatisID]= @FileDetailsId
END

GO


