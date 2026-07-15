IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[IniProduccion]') AND type in (N'U'))

	CREATE TABLE [dbo].[IniProduccion](
		[CierreDataQ] [datetime]
	)

