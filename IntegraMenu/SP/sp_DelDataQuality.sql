CREATE PROCEDURE [dbo].[sp_DelDataQuality]  (@Fecha DATETIME) AS		-- gstrUsuario EN LA APP

BEGIN

	SET DATEFORMAT ymd

	DECLARE @FechaPlus DATETIME
	DECLARE @entero INT
	DECLARE @cadena VARCHAR(500)
	DECLARE @Fecha31 DATETIME
	DECLARE @anoCierre INT  --, @cadFEC VARCHAR(100)
	
	-- para errores y mensajes
	SELECT @entero AS Errorn, @cadena AS Mensaje INTO #dsMensajes WHERE 0 = 9


-----  fecha de corte
	--SELECT @cadFEC = fecc.Svd FROM Autenticacion..Aut_Application fecc WHERE fecc.CodeApp = 9988

	--IF @cadFEC IS NOT NULL
	--	SET @Fecha = CAST(RIGHT(@cadFEC, 4)	+ '-' + SUBSTRING(@cadFEC, 4,2)  + '-' + LEFT(@cadFEC, 2) AS DATETIME)
	--ELSE
	--	BEGIN
	--		INSERT INTO #dsMensajes VALUES (1, 'ERROR, no existe fecha de corte' )
	--		SELECT * FROM #dsMensajes
	--		RETURN
	--	END
------

	SELECT @Fecha = CAST(STR(Year(@Fecha), 4, 0) + '-' + LTRIM(STR(Month(@Fecha), 2, 0)) + '-' + LTRIM(STR(Day(@Fecha),2,0)) AS DATETIME)
	SELECT @FechaPlus = DATEADD(Day, 1, @Fecha)

	SELECT DISTINCT InvoiceId, FileDetailId, @entero AS ReferenceId
	INTO #temp_fdet
	FROM Invoice INNER JOIN InvoiceDetails ON Invoice.Id = InvoiceDetails.InvoiceId
	WHERE InvoiceDate > @FechaPlus 

	INSERT #temp_fdet 
	SELECT DISTINCT 0, FileDetailId, ReferenceId
	FROM Reference INNER JOIN ReferenceDetail ON Reference.Id = ReferenceDetail.ReferenceId
	WHERE ReferenceDate > @FechaPlus 

	SELECT DISTINCT DebitCreditNote.Id, DebitCreditNoteDetail.Id AS DetailId
	INTO #temp_fnot
	FROM DebitCreditNote INNER JOIN DebitCreditNoteDetail ON DebitCreditNote.Id = DebitCreditNoteDetail.DebitCreditNoteID
	WHERE DebitCreditNote.NoteDate > @FechaPlus 


	SELECT TreasuryDocuments.Id
	INTO #temp_Recibo
	FROM TreasuryDocuments WHERE TreasuryDocuments.IssueDate > @FechaPlus

	SELECT DISTINCT FileId
	INTO #tempff
	FROM FileDetails INNER JOIN #temp_fdet ON FileDetails.Id = #temp_fdet.FileDetailId


	IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[IniProduccion]') AND type in (N'U'))
		DELETE FROM IniProduccion


DECLARE @intError INT
BEGIN TRANSACTION


	DELETE FROM CountableMovement WHERE [Date] > @FechaPlus 
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )


	DELETE DatesOfAccountantsCostCenter
	FROM DatesOfAccountantsCostCenter INNER JOIN DatesOfAccountantsReport ON 
		DatesOfAccountantsCostCenter.DatesOfAccountantsID = DatesOfAccountantsReport.Id
	WHERE DatesOfAccountantsReport.Date > @FechaPlus 
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )


	DELETE DatesOfAccountantsReport
	FROM DatesOfAccountantsReport WHERE DatesOfAccountantsReport.Date > @FechaPlus 
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE FileDetailsRev 
	FROM FileDetailsRev INNER JOIN #temp_fdet ON FileDetailsRev.Id = #temp_fdet.FileDetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
		
	DELETE CheckedTicket 
	FROM CheckedTicket INNER JOIN #temp_fdet ON CheckedTicket.FileDetailId = #temp_fdet.FileDetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE FileTaxes 
	FROM FileTaxes INNER JOIN #temp_fdet ON FileTaxes.FileDetailsId = #temp_fdet.FileDetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE Itinerary 
	FROM Itinerary INNER JOIN #temp_fdet ON Itinerary.FiledetailId = #temp_fdet.FileDetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE PaymentNovelty 
	FROM PaymentNovelty INNER JOIN #temp_fdet ON PaymentNovelty.FileDetailId = #temp_fdet.FileDetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE Payments 
	FROM Payments INNER JOIN #temp_fdet ON Payments.FileDetailId = #temp_fdet.FileDetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
		
	DELETE ThirdPartyPlans 
	FROM ThirdPartyPlans INNER JOIN #temp_fdet ON ThirdPartyPlans.FileDetailId = #temp_fdet.FileDetailId
	
	DELETE Stock 
	FROM Stock INNER JOIN Ticket ON Ticket.SupplierId = Stock.UseSupplierId AND Ticket.SerieNumber = Stock.SerieNumber AND
		 Ticket.TicketNumber = Stock.TicketNumber
	INNER JOIN #temp_fdet ON Ticket.FileDetailId = #temp_fdet.FileDetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE Ticket 
	FROM Ticket INNER JOIN #temp_fdet ON Ticket.FileDetailId = #temp_fdet.FileDetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE SupplierFileTaxes 
	FROM SupplierFileTaxes INNER JOIN #temp_fdet ON SupplierFileTaxes.FileDetailsId = #temp_fdet.FileDetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
		
	DELETE SupplierFileTaxes 
	FROM SupplierFileTaxes INNER JOIN #temp_fdet ON SupplierFileTaxes.InvoiceID = #temp_fdet.InvoiceId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE SupplierInvoiceDetails 
	FROM SupplierInvoiceDetails INNER JOIN #temp_fdet ON SupplierInvoiceDetails.FileDetailsID = #temp_fdet.FileDetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE SupplierInvoiceDetails 
	FROM SupplierInvoiceDetails INNER JOIN #temp_fdet ON SupplierInvoiceDetails.InvoiceID = #temp_fdet.InvoiceId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE ReferenceDetail 
	FROM ReferenceDetail INNER JOIN #temp_fdet ON ReferenceDetail.FileDetailId = #temp_fdet.FileDetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE ReferenceInvoice 
	FROM ReferenceInvoice INNER JOIN #temp_fdet ON ReferenceInvoice.InvoiceID = #temp_fdet.InvoiceId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE ReferenceInvoice 
	FROM ReferenceInvoice INNER JOIN #temp_fdet ON ReferenceInvoice.ReferenceId = #temp_fdet.ReferenceId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE Reference 
	FROM Reference INNER JOIN #temp_fdet ON Reference.ID = #temp_fdet.ReferenceId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE ThirdPartyDepositsMovement
	FROM ThirdPartyDepositsMovement INNER JOIN ThirdPartyDeposits ON ThirdPartyDepositsMovement.ThirdPartyDepositID = ThirdPartyDeposits.Id
	WHERE ThirdPartyDeposits.Date > @FechaPlus 
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE ThirdPartyDepositsMovement
	FROM ThirdPartyDepositsMovement WHERE ThirdPartyDepositsMovement.Date > @FechaPlus 
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE ThirdPartyDeposits
	FROM ThirdPartyDeposits WHERE ThirdPartyDeposits.Date > @FechaPlus 
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE NoteTaxes 
	FROM NoteTaxes INNER JOIN #temp_fnot ON NoteTaxes.DCNoteDetailID = #temp_fnot.DetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE [Note-Invoice] 
	FROM [Note-Invoice] INNER JOIN #temp_fnot ON [Note-Invoice].NoteId = #temp_fnot.Id
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE DebitCreditNoteDetail 
	FROM DebitCreditNoteDetail INNER JOIN #temp_fnot ON DebitCreditNoteDetail.ID = #temp_fnot.DetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE DebitCreditNote
	FROM DebitCreditNote WHERE DebitCreditNote.NoteDate > @FechaPlus
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE TreasuryTRM
	FROM TreasuryTRM INNER JOIN #temp_Recibo ON TreasuryTRM.TreasuryDocumentID = #temp_Recibo.Id
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE TreasuryPaymentsDetail
	FROM TreasuryPaymentsDetail INNER JOIN #temp_Recibo ON TreasuryPaymentsDetail.TreasuryDocumentID = #temp_Recibo.Id
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE TreasuryDocumentsDetail
	FROM TreasuryDocumentsDetail INNER JOIN #temp_Recibo ON TreasuryDocumentsDetail.TreasuryDocumentID = #temp_Recibo.Id
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE FROM TreasuryAccountMovements WHERE [Date] > @FechaPlus 
		
	DELETE TreasuryDocIataCodRelated
	FROM TreasuryDocIataCodRelated INNER JOIN #temp_Recibo ON TreasuryDocIataCodRelated.TreasuryDocumentsId = #temp_Recibo.Id
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE TreasuryDocument_ThirdParty
	FROM TreasuryDocument_ThirdParty INNER JOIN #temp_Recibo ON TreasuryDocument_ThirdParty.TreasuryDocumentId = #temp_Recibo.Id
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
			
	DELETE TreasuryDocuments
	FROM TreasuryDocuments INNER JOIN #temp_Recibo ON TreasuryDocuments.ID = #temp_Recibo.Id
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE RTDetail
	FROM RTDetail INNER JOIN RTProcess ON RTDetail.rtProcessID = RTProcess.Id
	WHERE FinalDate > @FechaPlus
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE FROM RTProcess WHERE FinalDate > @FechaPlus
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE Movement
	FROM Movement INNER JOIN #temp_fdet ON Movement.InvoiceId = #temp_fdet.InvoiceId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE Movement
	FROM Movement WHERE DateMovement > @FechaPlus
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE Balance
	FROM Balance INNER JOIN #temp_fdet ON Balance.InvoiceId = #temp_fdet.InvoiceId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE InvoiceDetails
	FROM InvoiceDetails INNER JOIN #temp_fdet ON InvoiceDetails.InvoiceId = #temp_fdet.InvoiceId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE [Invoice-File]
	FROM [Invoice-File] INNER JOIN #temp_fdet ON [Invoice-File].InvoiceId = #temp_fdet.InvoiceId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )


----------------
DELETE #temp_fdet
FROM FileDetails INNER JOIN #temp_fdet ON FileDetails.Id = #temp_fdet.FileDetailId
INNER JOIN InvoiceDetails ON InvoiceDetailS.FileDetailId = FileDetails.Id
----------------


	DELETE FileDetails
	FROM FileDetails INNER JOIN #temp_fdet ON FileDetails.Id = #temp_fdet.FileDetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )


-----------------------
	DELETE #tempff 
	FROM #tempff INNER JOIN FileDetails ON #tempff.FileId = FileDetails.FileId

	IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'[dbo].[File__FAIssueXDocument]') AND type in (N'U'))
		DELETE #tempff 
		FROM #tempff INNER JOIN [File__FAIssueXDocument]  ON #tempff.FileId =  [File__FAIssueXDocument].FileID
------------------

	DELETE [File]
	FROM [File] INNER JOIN #tempff ON [File].Id = #tempff.FileId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE Invoice
	FROM Invoice INNER JOIN #temp_fdet ON Invoice.Id = #temp_fdet.InvoiceId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE FROM DailyTRM WHERE TRMDate > @FechaPlus
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE FROM Aud_TransactionLog WHERE TransDate > @FechaPlus
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	
IF (SELECT COUNT(*) FROM #dsMensajes) > 0
	ROLLBACK TRAN
ELSE
BEGIN
	COMMIT TRANSACTION
	INSERT INTO #dsMensajes VALUES (0, 'Proceso finalizado correctamente' )
END				
SELECT * FROM #dsMensajes


END

