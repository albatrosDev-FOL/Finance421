

CREATE TABLE [dbo].[ExternalBranches](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Code] [varchar](50) NOT NULL,
	[Description] [varchar](100) NULL,
	[TravelAgencyBranchID] [int] NOT NULL,
 CONSTRAINT [PK_ExternalBranches] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]



SET ANSI_PADDING OFF


ALTER TABLE [dbo].[ExternalBranches]  WITH CHECK ADD  CONSTRAINT [FK_ExternalBranches_TravelAgencyBranches] FOREIGN KEY([TravelAgencyBranchID])
REFERENCES [dbo].[TravelAgencyBranches] ([ID])


ALTER TABLE [dbo].[ExternalBranches] CHECK CONSTRAINT [FK_ExternalBranches_TravelAgencyBranches]



