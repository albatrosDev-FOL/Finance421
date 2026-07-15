


if  not Exists(select COLUMN_NAME from INFORMATION_SCHEMA.COLUMNS where TABLE_NAME=N'CustomerOnlineParameters' and COLUMN_NAME  in ('HReasonCode','HCostCenter','HEmployees','HOrderonwatch'))
begin

alter TABLE [dbo].[CustomerOnlineParameters]
ADD [HReasonCode] [bit] null,
	[HCostCenter] [bit] null,
	[HEmployees] [bit] null,
	[HOrderonwatch] [bit] null
END


