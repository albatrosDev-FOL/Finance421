USE [BackOffice]
GO
INSERT [dbo].[OutComeReportTypes] ([ID], [Description]) VALUES (2, N'Egreso')
INSERT [dbo].[OutComeReportTypes] ([ID], [Description]) VALUES (1, N'Cheque')
SET IDENTITY_INSERT [dbo].[PortofolioRankOfAges] ON 

INSERT [dbo].[PortofolioRankOfAges] ([ID], [Name]) VALUES (1, N'0-15')
INSERT [dbo].[PortofolioRankOfAges] ([ID], [Name]) VALUES (2, N'15-30')
INSERT [dbo].[PortofolioRankOfAges] ([ID], [Name]) VALUES (3, N'30-60')
INSERT [dbo].[PortofolioRankOfAges] ([ID], [Name]) VALUES (4, N'60-90')
INSERT [dbo].[PortofolioRankOfAges] ([ID], [Name]) VALUES (5, N'90-120')
INSERT [dbo].[PortofolioRankOfAges] ([ID], [Name]) VALUES (6, N'120-180')
SET IDENTITY_INSERT [dbo].[PortofolioRankOfAges] OFF
SET IDENTITY_INSERT [dbo].[PrintInvoices] ON 

INSERT [dbo].[PrintInvoices] ([id_print], [InvoiceNumber], [NumOfPrints], [InvoiceId], [IdDocument]) VALUES (205, N'1234', 1, 1, N'1')
SET IDENTITY_INSERT [dbo].[PrintInvoices] OFF
INSERT [dbo].[RefAccountingDocumentNumber] ([TravelAgencyBranchId], [RefTravelagencyBranchId], [AccountingDocumentId]) VALUES (1, 1, 1)
INSERT [dbo].[Server] ([ObjectDefinition]) VALUES (N'<SERVER RepositoryVersion="9"></SERVER>')
SET IDENTITY_INSERT [dbo].[StockType] ON 

INSERT [dbo].[StockType] ([Id], [Name]) VALUES (1, N'Tkt Nacionales')
INSERT [dbo].[StockType] ([Id], [Name]) VALUES (2, N'Tkt Internacionales')
INSERT [dbo].[StockType] ([Id], [Name]) VALUES (3, N'Tkt BSP')
INSERT [dbo].[StockType] ([Id], [Name]) VALUES (4, N'Voucher')
SET IDENTITY_INSERT [dbo].[StockType] OFF
SET IDENTITY_INSERT [dbo].[TicketType] ON 

INSERT [dbo].[TicketType] ([ID], [Name]) VALUES (1, N'Nacional')
INSERT [dbo].[TicketType] ([ID], [Name]) VALUES (2, N'Internacional')
INSERT [dbo].[TicketType] ([ID], [Name]) VALUES (3, N'Voucher')
SET IDENTITY_INSERT [dbo].[TicketType] OFF
SET IDENTITY_INSERT [dbo].[Transaction_Log] ON 

INSERT [dbo].[Transaction_Log] ([Transaction_LogID], [Funcionality], [ProcessName], [StoreAssociated], [DateProcess], [TimeStarProcess], [TimeStarStoreAssociated], [TimeEndProcess], [TimeEndStoreAssociated], [UserName], [Error], [DocumentNumber]) VALUES (1, N'1234', N'Guardar', N'CmdBill_Click', N'2015127', N'10:30:10.5542725', N'0', N'10:30:22.1131570', N'0', N'Administrador', N'', N'')
SET IDENTITY_INSERT [dbo].[TreasuryTransactionTypes] ON 

INSERT [dbo].[TreasuryTransactionTypes] ([ID], [Name]) VALUES (1, N'Cheque')
INSERT [dbo].[TreasuryTransactionTypes] ([ID], [Name]) VALUES (2, N'Nota Credito ')
INSERT [dbo].[TreasuryTransactionTypes] ([ID], [Name]) VALUES (3, N'Nota Debito')
INSERT [dbo].[TreasuryTransactionTypes] ([ID], [Name]) VALUES (4, N'Depositos Bancarios')
INSERT [dbo].[TreasuryTransactionTypes] ([ID], [Name]) VALUES (5, N'Depositos de Clientes')
INSERT [dbo].[TreasuryTransactionTypes] ([ID], [Name]) VALUES (6, N'Depositos a Proveedores')
INSERT [dbo].[TreasuryTransactionTypes] ([ID], [Name]) VALUES (7, N'Recibo Caja')
INSERT [dbo].[TreasuryTransactionTypes] ([ID], [Name]) VALUES (8, N'Transferencias Bancarias')
INSERT [dbo].[TreasuryTransactionTypes] ([ID], [Name]) VALUES (9, N'Retiro en Efectivo')
INSERT [dbo].[TreasuryTransactionTypes] ([ID], [Name]) VALUES (10, N'RT')
SET IDENTITY_INSERT [dbo].[TreasuryTransactionTypes] OFF
INSERT [dbo].[UserBD] ([UserBD], [PasswordBD]) VALUES (N'sa', N'Amadeus1')
INSERT [dbo].[UserMACInvoice] ([InvoiceId], [UserId], [MAC]) VALUES (1, 1, N'NO CREADO')
INSERT [dbo].[VisualizationType] ([ID], [DESCRIPTION]) VALUES (1, N'IVA')
INSERT [dbo].[VisualizationType] ([ID], [DESCRIPTION]) VALUES (2, N'TASAS')
INSERT [dbo].[VisualizationType] ([ID], [DESCRIPTION]) VALUES (3, N'OTROS')
SET IDENTITY_INSERT [dbo].[Zones] ON 

INSERT [dbo].[Zones] ([ID], [Name]) VALUES (2, N'Oficina Principal')
SET IDENTITY_INSERT [dbo].[Zones] OFF
