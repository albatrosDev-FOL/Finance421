CREATE TABLE [dbo].[Exceptions](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Proyect] [varchar](50) NULL,
	[Method] [varchar](50) NULL,
	[Object] [varchar](50) NULL,
	[Message] [varchar](500) NULL,
	[Parameters] [varchar](500) NULL,
	[InnerException] [varchar](5000) NULL,
	[Date] [datetime] NULL CONSTRAINT [DF_Exceptions_Date]  DEFAULT (getdate()),
 CONSTRAINT [PK_Exceptions] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]


