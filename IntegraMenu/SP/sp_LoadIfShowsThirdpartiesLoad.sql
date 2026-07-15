CREATE PROCEDURE sp_LoadIfShowsThirdpartiesLoad
AS
BEGIN
		SET NOCOUNT ON;

SELECT [Description]
  FROM [dbo].[Aut_Application] where CodeApp=9987 and [Name]='2_1'


END
