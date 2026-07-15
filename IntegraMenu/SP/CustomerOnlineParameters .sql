

CREATE TABLE [dbo].[CustomerOnlineParameters](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[EconomicActivitiID] [int] NULL,
	[CustomerTypeId] [int] NULL,
	[HReasonCode] [bit] NULL,
	[HCostCenter] [bit] NULL,
	[HEmployees] [bit] NULL,
	[HOrderonwatch] [bit] NULL,
	[ZoneId] [int] NULL,
	[SalesManID] [int] NULL,
	[AgentID] [int] NULL,
	[CustomerGroupID] [int] NULL,
	[CountryID] [int] NULL,
	[CodeDIAN] [int] NULL,
 CONSTRAINT [PK_CustomerOnlineParameters] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO


