-- =============================================
-- Author:		Maria Camila Arciniegas
-- Description:	Script para la generar Log de excepciones
-- =============================================
CREATE PROCEDURE  [dbo].[sp_SaveException](@Proyect VARCHAR(50),
							@Method VARCHAR(50),
							@Object VARCHAR(50),
							@Message VARCHAR(500),
							@Parameters VARCHAR(500),
							@InnerException VARCHAR(5000)
							) 	
AS
BEGIN

	SET NOCOUNT ON;

			INSERT INTO [dbo].[Exceptions]
					   ([Proyect]
					   ,[Method]
					   ,[Object]
					   ,[Message]
					   ,[Parameters]
					   ,[InnerException])
				 VALUES
					   (@Proyect
					   ,@Method
					   ,@Object
					   ,@Message
					   ,@Parameters
					   ,@InnerException)
END