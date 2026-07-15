CREATE TABLE [dbo].[Aut_User_Times](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [int] NOT NULL,
	[IsFirstTime] [bit] NOT NULL CONSTRAINT [DF_Aut_User_Times_IsFirstTime]  DEFAULT ((0)),
	[LastChangeDate] [datetime] NULL,
	[LastAccessDate] [datetime] NULL,
	[IsLocked] [bit] NOT NULL CONSTRAINT [DF_Aut_User_Times_IsBlocked]  DEFAULT ((0)),
	[LockDate] [datetime] NULL,
	[PwdOld1] [varchar](384) NULL,
	[PwdOld2] [varchar](384) NULL,
	[PwdOld3] [varchar](384) NULL,
	[Question1] [varchar](384) NULL CONSTRAINT [DF_Aut_User_Times_Question1]  DEFAULT ((0)),
	[Question2] [varchar](384) NULL CONSTRAINT [DF_Aut_User_Times_Question2]  DEFAULT ((0)),
	[Question3] [varchar](384) NULL CONSTRAINT [DF_Aut_User_Times_Question3]  DEFAULT ((0)),
	[Answer1] [varchar](384) NULL,
	[Answer2] [varchar](384) NULL,
	[Answer3] [varchar](384) NULL,
 CONSTRAINT [PK_Aut_User_Times] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]



