CREATE PROCEDURE [dbo].[sp_DataQuality] (@Fecha DATETIME,				-- fecha de corte	
										 @strUser VARCHAR(100)) AS		-- gstrUsuario EN LA APP

BEGIN

	SET DATEFORMAT ymd
	DECLARE @FechaPlus DATETIME, @entero INT, @cadena VARCHAR(500), @Fecha31 DATETIME, @anoCierre INT
	
	SELECT @Fecha = CAST(STR(Year(@Fecha), 4, 0) + '-' + LTRIM(STR(Month(@Fecha), 2, 0)) + '-' + LTRIM(STR(Day(@Fecha),2,0)) AS DATETIME)
	SELECT @FechaPlus = DATEADD(Day, 1, @Fecha)
	-- para errores y mensajes
	SELECT @entero AS Errorn, @cadena AS Mensaje INTO #dsMensajes WHERE 0 = 9
	
	--Validacion fecha de corte, preservar 2 años de informacion 
	IF YEAR(GETDATE()) - YEAR(@Fecha) < 2
	BEGIN	
		INSERT INTO #dsMensajes VALUES (1, 'La fecha de corte debe ser menor o igual a 2 años con respecto a la fecha actual')
		SELECT * FROM #dsMensajes
		RETURN 		
	END

	DECLARE @intCompanyID INT, @DocumentIDCancel INT, @TransactionIDNIIF INT, @datCierre DATETIME, @datCierrePos DATETIME, 
		@branches INT, @Conse INT, @NITemp VARCHAR(100)
	
	-- se obtiene compañia contable, documento de cancelacion y comprobante NIIF
	SELECT @intCompanyID = TravelAgencyBranches.CompanyID, @DocumentIDCancel = Companies.DocumentIDCancel,
		@TransactionIDNIIF = Companies.TransactionIDNIIF, @branches = TravelAgencyBranches.Id,
		@NITemp = Companies.NIT
	FROM TravelAgencyBranches INNER JOIN Companies ON TravelAgencyBranches.CompanyID = Companies.ID
	WHERE TravelAgencyBranches.IsPrincipal = 1 

	-- Validacion cierre contable y comp de cancelacion	
	IF MONTH(@Fecha) < 12
		SET @anoCierre = YEAR(@Fecha) - 1
	ELSE
		SET @anoCierre = YEAR(@Fecha) - 1
		
	SET @Fecha31 = CAST(STR(@anoCierre, 4, 0) + '-12-31' AS DATETIME)
	
	SET @entero = 0
	SELECT @entero = COUNT(*) FROM CountableMovement WHERE DocumentID = @DocumentIDCancel AND 
		YEAR([Date]) = YEAR(@Fecha31) AND MONTH([Date]) = MONTH(@Fecha31) AND DAY([Date]) = DAY(@Fecha31)

	IF @entero = 0
	BEGIN	
		INSERT INTO #dsMensajes VALUES (2, 
			'No ha realizado el Comprobante de Cancelación a la fecha ' + CONVERT(CHAR(10), @Fecha31, 103) +', por favor genérelo y  haga las validaciones correspondientes')
		SELECT * FROM #dsMensajes
		RETURN 		
	END

	IF @Fecha31 > (SELECT CAST(STR([Year], 4, 0) + '-' + LTRIM(STR([Month], 2, 0)) + '-' + LTRIM(STR([Day],2,0)) AS DATETIME) 
		FROM DatesOfClosing WHERE CompanyID = @intCompanyID)  
	BEGIN	
		INSERT INTO #dsMensajes VALUES (3, 
			'No ha realizado el cierre contable a la fecha ' + CONVERT(CHAR(10), @Fecha31, 103) +', por favor genérelo y  haga las validaciones correspondientes')
		SELECT * FROM #dsMensajes
		RETURN 		
	END
	
	--IF @Fecha > (SELECT ClosingDate FROM DocumentsClosingDate WHERE AccountingDocumentId = 1 AND TravelAgencyBranchId = @branches)  
	--BEGIN	
	--	INSERT INTO #dsMensajes VALUES (4, 
	--		'No ha realizado el corte de ventas a la fecha ' + CONVERT(CHAR(10), @Fecha, 103) +', por favor genérelo y  haga las validaciones correspondientes')
	--	SELECT * FROM #dsMensajes
	--	RETURN 		
	--END
	
	--IF @Fecha > (SELECT MAX(ClosingDate) FROM TreasuryDocumentsClosingDate WHERE TravelAgencyBranchId = @branches)  
	--BEGIN	
	--	INSERT INTO #dsMensajes VALUES (5, 
	--		'No ha realizado el cierre de tesorería a la fecha ' + CONVERT(CHAR(10), @Fecha, 103) +', por favor genérelo y  haga las validaciones correspondientes')
	--	SELECT * FROM #dsMensajes
	--	RETURN 		
	--END
	
	-- Facturas en cartera con saldo cero para borrar
	SELECT Balance.InvoiceId
	INTO #temp_car
	FROM Balance INNER JOIN Movement ON Balance.InvoiceId =	Movement.InvoiceId 
	WHERE Balance.InvoiceDate < @FechaPlus AND Movement.DateMovement < @FechaPlus 
	GROUP BY Balance.InvoiceId
	HAVING SUM(ISNULL(Movement.Value, 0) * CASE WHEN Movement.Operator = '+' THEN 1 ELSE -1 END) = 0
	
	-- Para no borrar documentos que afectan facturas con saldo paso 1
	SELECT Balance.InvoiceId
	INTO #temp_carOtro
	FROM Balance INNER JOIN Movement ON Balance.InvoiceId =	Movement.InvoiceId 
	WHERE Balance.InvoiceDate < @FechaPlus AND Movement.DateMovement < @FechaPlus 
	GROUP BY Balance.InvoiceId
	HAVING SUM(ISNULL(Movement.Value, 0) * CASE WHEN Movement.Operator = '+' THEN 1 ELSE -1 END) > 0
	
	-- Para no borrar documentos que afectan facturas con saldo paso 2
	SELECT DISTINCT Movement.AccountingDocumentId, Movement.DocumentId
	INTO #temp_carOtro1
	FROM #temp_carOtro INNER JOIN Movement ON #temp_carOtro.InvoiceId =	Movement.InvoiceId
	WHERE Movement.AccountingDocumentId <> 1 AND Movement.AccountingDocumentId <> 6
	
	-- Depositos con saldo cero para borrar
	SELECT ThirdPartyDeposits.Id
	INTO #temp_dep
	FROM ThirdPartyDeposits INNER JOIN ThirdPartyDepositsMovement ON ThirdPartyDeposits.Id = ThirdPartyDepositsMovement.ThirdPartyDepositID 
	WHERE ThirdPartyDeposits.Date < @FechaPlus AND ThirdPartyDepositsMovement.Date < @FechaPlus 
	GROUP BY ThirdPartyDeposits.Id
	HAVING SUM(ThirdPartyDepositsMovement.Value * CASE WHEN ThirdPartyDepositsMovement.Sign = '+' THEN 1 ELSE -1 END) = 0
	
	-- Depositos con saldo validar no borrar por documentos generados: DocumentTypeID = 4 RC, 3 NC, 5 Egreso 
	SELECT ThirdPartyDeposits.Id, ThirdPartyDeposits.ThirdPartyID, ThirdPartyDeposits.DocumentTypeID, ThirdPartyDeposits.TravelAgencyBranchID, 
		ThirdPartyDeposits.DocumentNumber, ThirdPartyDeposits.Date
	INTO #temp_depOtro
	FROM ThirdPartyDeposits INNER JOIN ThirdPartyDepositsMovement ON ThirdPartyDeposits.Id = ThirdPartyDepositsMovement.ThirdPartyDepositID
	WHERE ThirdPartyDeposits.Date < @FechaPlus AND ThirdPartyDepositsMovement.Date < @FechaPlus 
	GROUP BY ThirdPartyDeposits.Id, ThirdPartyDeposits.ThirdPartyID, ThirdPartyDeposits.DocumentTypeID, ThirdPartyDeposits.TravelAgencyBranchID, 
		ThirdPartyDeposits.DocumentNumber, ThirdPartyDeposits.Date
	HAVING SUM(ThirdPartyDepositsMovement.Value * CASE WHEN ThirdPartyDepositsMovement.Sign = '+' THEN 1 ELSE -1 END) > 0


	-- Notas generadoras de depositos con saldo
	SELECT DebitCreditNote.Id
	INTO #temp_NotaNo
	FROM DebitCreditNote INNER JOIN Customer ON Customer.Id = DebitCreditNote.CustomerId
	INNER JOIN #temp_depOtro ON Customer.ThirdPartyId = #temp_depOtro.ThirdPartyID AND DebitCreditNote.AccDocumentID = #temp_depOtro.DocumentTypeID AND
		DebitCreditNote.TravelAgyBranchId = #temp_depOtro.TravelAgencyBranchID AND DebitCreditNote.NoteNumber = #temp_depOtro.DocumentNumber AND
		DebitCreditNote.NoteDate = #temp_depOtro.Date

	-- Notas para borrar
	SELECT DebitCreditNote.Id
	INTO #temp_Nota
	FROM DebitCreditNote LEFT JOIN #temp_NotaNo ON DebitCreditNote.Id = #temp_NotaNo.ID
	LEFT JOIN #temp_carOtro1 ON #temp_carOtro1.AccountingDocumentId = DebitCreditNote.AccDocumentID AND
	   #temp_carOtro1.DocumentId = DebitCreditNote.Id
	WHERE DebitCreditNote.NoteDate < @FechaPlus AND #temp_NotaNo.ID IS NULL AND #temp_carOtro1.AccountingDocumentId IS NULL
	

	-- Documentos de tesoreria generadoras de depositos con saldo
	SELECT TreasuryDocuments.Id
	INTO #temp_ReciboNo
	FROM TreasuryDocuments INNER JOIN #temp_depOtro ON TreasuryDocuments.ThirdPartyId = #temp_depOtro.ThirdPartyID AND 
		TreasuryDocuments.AccountingDocumentID = #temp_depOtro.DocumentTypeID AND
		TreasuryDocuments.AgencyBranchID = #temp_depOtro.TravelAgencyBranchID AND TreasuryDocuments.DocumentNumber = #temp_depOtro.DocumentNumber AND
		TreasuryDocuments.IssueDate = #temp_depOtro.Date

	-- Documentos tesoreria para borrar
	SELECT TreasuryDocuments.Id
	INTO #temp_Recibo
	FROM TreasuryDocuments LEFT JOIN #temp_ReciboNo ON TreasuryDocuments.Id = #temp_ReciboNo.ID
	LEFT JOIN #temp_carOtro1 ON #temp_carOtro1.AccountingDocumentId = TreasuryDocuments.AccountingDocumentId AND
	   #temp_carOtro1.DocumentId = TreasuryDocuments.Id
	WHERE TreasuryDocuments.IssueDate < @FechaPlus AND #temp_ReciboNo.ID IS NULL AND #temp_carOtro1.AccountingDocumentId IS NULL
	

------------------------  OJO  AQUI
--  SAldos iniciales para todas las cuentas
--  SAldos iniciales para todas las cuentas
SELECT TreasuryAccounts.TreasuryAccountsID, TreasuryAccounts.BankID, TreasuryAccounts.Number, TreasuryAccounts.BankAccountTypeId,
TreasuryAccounts.CoinIATACode,
CASE WHEN TreasuryAccounts.BankAccountTypeId < 3 THEN TreasuryAccounts.InitialAmount ELSE 0 END +
SUM(ISNULL(TreasuryAccountMovements.Amount, 0) * CASE WHEN TreasuryAccountMovements.Sign = '+' THEN 1 ELSE -1 END) AS Saldo
INTO #temp_SaldoTesoreria1
FROM TreasuryAccounts INNER JOIN TreasuryAccountMovements ON TreasuryAccounts.BankID = TreasuryAccountMovements.BankID AND
TreasuryAccounts.Number = TreasuryAccountMovements.AccountNumber
WHERE TreasuryAccountMovements.Date < @FechaPlus 
GROUP BY TreasuryAccounts.TreasuryAccountsID, TreasuryAccounts.BankID, TreasuryAccounts.Number, 
TreasuryAccounts.BankAccountTypeId, TreasuryAccounts.InitialAmount, TreasuryAccounts.CoinIATACode



--- saldos por formas de pago para las cajas
SELECT TreasuryAccountMovements.BankID, TreasuryAccountMovements.AccountNumber, TreasuryAccountMovements.TreasuryDocumentID, 
	TreasuryAccountMovements.Sign, SUM(TreasuryAccountMovements.Amount) AS totalmov
INTO #temp_doc
FROM TreasuryAccountMovements INNER JOIN TreasuryAccounts ON TreasuryAccounts.BankID = TreasuryAccountMovements.BankID AND
TreasuryAccounts.Number = TreasuryAccountMovements.AccountNumber
WHERE TreasuryAccountMovements.Date < @FechaPlus AND TreasuryAccounts.BankAccountTypeId > 2
GROUP BY TreasuryAccountMovements.BankID, TreasuryAccountMovements.AccountNumber, TreasuryAccountMovements.TreasuryDocumentID, 
	TreasuryAccountMovements.Sign

SELECT #temp_doc.BankID, #temp_doc.AccountNumber, #temp_doc.TreasuryDocumentID, #temp_doc.Sign, 
TreasuryPaymentsDetail.PaymentMethodID, SUM(TreasuryPaymentsDetail.Amount) AS Amount
INTO #temp_doc1
FROM #temp_doc LEFT JOIN TreasuryPaymentsDetail ON #temp_doc.TreasuryDocumentID = TreasuryPaymentsDetail.TreasuryDocumentID
GROUP BY #temp_doc.BankID, #temp_doc.AccountNumber, #temp_doc.TreasuryDocumentID, #temp_doc.Sign, TreasuryPaymentsDetail.PaymentMethodID

SELECT BankID, AccountNumber, PaymentMethodID, SUM(Amount * CASE WHEN Sign = '+' THEN 1 ELSE -1 END) AS totalmov
INTO #temp_doc2
FROM #temp_doc1
GROUP BY BankID, AccountNumber, PaymentMethodID

--	SELECT TreasuryAccounts.TreasuryAccountsID, TreasuryAccounts.BankID, TreasuryAccounts.Number, 
--	SUM(ISNULL(TreasuryAccountMovements.Amount, 0) * CASE WHEN TreasuryAccountMovements.Sign = '+' THEN 1 ELSE -1 END) AS Saldo,
--	SUM(CASE TreasuryPaymentsDetail.PaymentMethodID WHEN 3 THEN ISNULL(TreasuryPaymentsDetail.Amount, 0)
--	* CASE WHEN TreasuryAccountMovements.Sign = '+' THEN 1 ELSE -1 END ELSE 0 END) AS cheque,
--	SUM(CASE TreasuryPaymentsDetail.PaymentMethodID WHEN 2 THEN ISNULL(TreasuryPaymentsDetail.Amount, 0)
--	* CASE WHEN TreasuryAccountMovements.Sign = '+' THEN 1 ELSE -1 END ELSE 0 END) AS contado,
--    SUM(CASE TreasuryPaymentsDetail.PaymentMethodID WHEN 1 THEN ISNULL(TreasuryPaymentsDetail.Amount, 0)
--	* CASE WHEN TreasuryAccountMovements.Sign = '+' THEN 1 ELSE -1 END ELSE 0 END) AS tc	
--	INTO #temp_SaldoTesoreria
--	FROM TreasuryAccounts INNER JOIN TreasuryAccountMovements ON TreasuryAccounts.BankID = TreasuryAccountMovements.BankID AND
--		TreasuryAccounts.Number = TreasuryAccountMovements.AccountNumber
--	LEFT JOIN TreasuryPaymentsDetail ON TreasuryPaymentsDetail.TreasuryDocumentID = TreasuryAccountMovements.TreasuryDocumentID
--	WHERE TreasuryAccountMovements.Date < @FechaPlus 
--	GROUP BY TreasuryAccounts.TreasuryAccountsID, TreasuryAccounts.BankID, TreasuryAccounts.Number

----------------FIN OJO

	
	-- Contabilidad
	SELECT ID INTO #temp_Branch FROM TravelAgencyBranches WHERE CompanyID = @intCompanyID	
	
	-- ultimo cierre antes o en la fecha de corte
	SELECT @datCierre = MAX(DatesOfAccountantsReport.Date)
	FROM DatesOfAccountantsReport INNER JOIN #temp_Branch ON DatesOfAccountantsReport.AgencyBranchID = #temp_Branch.ID 
	HAVING MAX(DatesOfAccountantsReport.Date) <= @Fecha
	
	
	CREATE TABLE #temp_contab (AgencyBranchID INT, AccountID INT, ThirdPartyID INT, CenterCostID INT, Value DECIMAL(18, 2), NIIF BIT)
	--AccountClass CHAR(1) COLLATE database_default NULL ,
	
		
	IF YEAR(@Fecha) <= 2013		-- cierres sin NIIF
	BEGIN	
		-- Se crea cierre de periodo tradicional (no hay necesidad de borrar cierres futuros a la fecha de corte)
		IF @datCierre IS NULL OR @datCierre < @Fecha		-- no hay cierre o es menor -> hacer
			EXECUTE sp_PeriodClose @intCompanyID, @Fecha
	END	
	
	IF YEAR(@Fecha) > 2013
	BEGIN
		
		IF @datCierre IS NULL		-- generar doc niif + doc no niif
		BEGIN
			-- sin NIIF
			INSERT #temp_contab
			SELECT AgencyBranchID, AccountID, ThirdPartyID, CenterCostID,  
				SUM(ISNULL(Value, 0) * CASE MovementType WHEN 'D' THEN 1 ELSE -1 END) AS Value, 0
			FROM CountableMovement 
			WHERE CountableMovement.date < @FechaPlus AND CountableMovement.TransactionID <> @TransactionIDNIIF
			GROUP BY AgencyBranchID, AccountID, ThirdPartyID, CenterCostID 
	
			-- solo NIIF
			INSERT #temp_contab
			SELECT AgencyBranchID, AccountID, ThirdPartyID, CenterCostID,  
				SUM(ISNULL(Value, 0) * CASE MovementType WHEN 'D' THEN 1 ELSE -1 END), 1
			FROM CountableMovement 
			WHERE CountableMovement.date < @FechaPlus AND CountableMovement.TransactionID = @TransactionIDNIIF
			GROUP BY AgencyBranchID, AccountID, ThirdPartyID, CenterCostID 
		
		END	-- IF @datCierre IS NULL	
		
		
		IF @datCierre IS NOT NULL		-- tomar ultimo cierre antes 2014 y generar doc niif + doc no niif
		BEGIN

		-- insertar desde el ultimo cierre mas la diferencia, crear documento saldo inicial
			SELECT DatesOfAccountantsReport.ID, DatesOfAccountantsReport.AgencyBranchID, DatesOfAccountantsReport.AccountID, 
				DatesOfAccountantsReport.ThirdPartyID, 0 AS CenterCostID,
				ISNULL(DatesOfAccountantsReport.InitialBalance, 0) * CASE WHEN DatesOfAccountantsReport.Initial = 1 AND 
				Accounts.CountableNature = 'C' THEN -1 ELSE 1 END + ISNULL(DatesOfAccountantsReport.Debits, 0) - 
				ISNULL(DatesOfAccountantsReport.Credits, 0) AS Value,
				DatesOfAccountantsReport.Initial, Accounts.CountableNature
			INTO #docIni
			FROM DatesOfAccountantsReport INNER JOIN Accounts ON DatesOfAccountantsReport.AccountID = Accounts.ID
			WHERE DatesOfAccountantsReport.Date = @datCierre 
			
			SELECT #docIni.Id, DatesOfAccountantsCostCenter.CostCentersID AS CenterCostID,
				ISNULL(DatesOfAccountantsCostCenter.InitialBalance, 0) * CASE WHEN #docIni.Initial = 1 AND #docIni.CountableNature = 'C' THEN -1
				ELSE 1 END + ISNULL(DatesOfAccountantsCostCenter.Debits, 0) - ISNULL(DatesOfAccountantsCostCenter.Credits, 0) AS Value
			INTO #docIni1
			FROM #docIni INNER JOIN DatesOfAccountantsCostCenter ON #docIni.Id = DatesOfAccountantsCostCenter.DatesOfAccountantsID
			
			SELECT #docIni.Id
			INTO #docIniDel
			FROM #docIni INNER JOIN #docIni1 ON #docIni.Id = #docIni1.Id
			GROUP BY #docIni.Id
			HAVING SUM(#docIni1.Value) = MIN(#docIni.Value)
			
			SELECT #docIniDel.ID, #docIni.AgencyBranchID, #docIni.AccountID, #docIni.ThirdPartyID, #docIni1.CenterCostID,
				#docIni1.Value
			INTO #docIniF
			FROM #docIniDel INNER JOIN #docIni ON #docIniDel.Id = #docIni.Id
			INNER JOIN #docIni1 ON #docIni.Id = #docIni1.Id
			
			DELETE #docIni
			FROM #docIni INNER JOIN #docIniDel ON #docIniDel.Id = #docIni.Id
			
			INSERT #docIni (ID, AgencyBranchID, AccountID, ThirdPartyID, CenterCostID, Value)
			SELECT ID, AgencyBranchID, AccountID, ThirdPartyID, CenterCostID, Value
			FROM #docIniF
			---------
					
			-- sin NIIF
			INSERT #docIni (ID, AgencyBranchID, AccountID, ThirdPartyID, CenterCostID, Value)
			SELECT 0, AgencyBranchID, AccountID, ThirdPartyID, CenterCostID,  
				SUM(Value * CASE MovementType WHEN 'D' THEN 1 ELSE -1 END) AS Value
			FROM CountableMovement 
			WHERE CountableMovement.date > @datCierre AND CountableMovement.date < @FechaPlus AND TransactionID <> @TransactionIDNIIF
			GROUP BY AgencyBranchID, AccountID, ThirdPartyID, CenterCostID 
	
			INSERT #temp_contab
			SELECT AgencyBranchID, AccountID, ThirdPartyID, CenterCostID, SUM(Value), 0
			FROM #docIni 
			GROUP BY AgencyBranchID, AccountID, ThirdPartyID, CenterCostID 
		
			-- solo NIIF
			INSERT #temp_contab
			SELECT AgencyBranchID, AccountID, ThirdPartyID, CenterCostID,  
				SUM(Value * CASE MovementType WHEN 'D' THEN 1 ELSE -1 END) AS Value, 1
			FROM CountableMovement 
			WHERE CountableMovement.date > @datCierre AND CountableMovement.date < @FechaPlus AND TransactionID = @TransactionIDNIIF
			GROUP BY AgencyBranchID, AccountID, ThirdPartyID, CenterCostID 
	
		
		END		--IF @datCierre IS NOT NULL
	
		
	END		-- IF YEAR(@Fecha) > 2013
	


-----------------ENCERRAR EN TRANSACCION -----------------------------------
	DECLARE @trans INT, @siInsertaCont INT
	DELETE FROM #temp_contab WHERE Value = 0
	SELECT @siInsertaCont = COUNT(*) FROM #temp_contab


DECLARE @intError INT
BEGIN TRANSACTION


	IF @siInsertaCont > 0
	BEGIN
		-- Insersion contable  --------------COLOCAR TRAN----
		SELECT @Conse = DocumentNumber + 1
		FROM AccountingDocumentNumber WHERE AccountingDocumentID = 207 AND TravelAgencyBranchID = @branches

		UPDATE AccountingDocumentNumber SET DocumentNumber = @Conse
		FROM AccountingDocumentNumber WHERE AccountingDocumentID = 207 AND TravelAgencyBranchID = @branches
		IF @@ERROR > 0
			INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
			
		SELECT @trans = Id FROM Transactions WHERE Name = 'Cierre DataQuality'
		
		DELETE FROM CountableMovement WHERE DocumentID = 207
		IF @@ERROR > 0
			INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
		
		-- si el valor es negativo invertir el MovementType
		INSERT Countablemovement (CompanyID, AgencyBranchID, DocumentID, DocumentNumber, [Date], [Month], [Year], 
			AccountID, AccountClass, AccountGroup, AccountGreater, SubAccount, AuxiliarAccount, ThirdPartyID, CenterCostID, 
			MovementType, Value, Base, Detail, Closed, TransactionID)
		SELECT @intCompanyID, #temp_contab.AgencyBranchID, 207, LTRIM(STR(@Conse)), @Fecha, MONTH(@Fecha), YEAR(@Fecha),  
			#temp_contab.AccountID, Accounts.AccountClass, Accounts.AccountGroup, Accounts.AccountGreater, Accounts.SubAccount, 
			Accounts.AuxiliarAccount, #temp_contab.ThirdPartyID, #temp_contab.CenterCostID, 
			CASE WHEN #temp_contab.Value > 0 THEN 'D' ELSE 'C' END, ABS(#temp_contab.Value), 0, 'Documento Saldos Iniciales DATAQUALITY',
			0, CASE WHEN #temp_contab.NIIF = 0 THEN @trans ELSE @TransactionIDNIIF END 
		FROM #temp_contab INNER JOIN Accounts ON #temp_contab.AccountID = Accounts.Id
		IF @@ERROR > 0
			INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )


	
	END     ---Fin Insersion contable Inicio Borrado-----------------

	DELETE DatesOfAccountantsCostCenter
	FROM DatesOfAccountantsCostCenter INNER JOIN DatesOfAccountantsReport ON 
		DatesOfAccountantsCostCenter.DatesOfAccountantsID = DatesOfAccountantsReport.Id
	WHERE DatesOfAccountantsReport.Date < @Fecha 
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )


	DELETE DatesOfAccountantsReport
	FROM DatesOfAccountantsReport 
	WHERE DatesOfAccountantsReport.Date < @Fecha 
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
			
	DELETE FROM CountableMovement WHERE Date < @FechaPlus AND DocumentID <> 207 --AND DocumentNumber <> LTRIM(STR(@Conse))
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
		
	---Fin borrado contable -----------------
	
	-- inicio borrado de ventas ------------(PENDIENTE IR BORRANDO TEMPORALES)----------------
	
	-- Se limpian las facturas involucradas en transacciones con saldos
	DELETE #temp_car  
	FROM #temp_car INNER JOIN #temp_carOtro1 ON #temp_car.InvoiceId = #temp_carOtro1.DocumentId
	WHERE #temp_carOtro1.AccountingDocumentId = 1 OR #temp_carOtro1.AccountingDocumentId = 6
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	SELECT DISTINCT #temp_car.InvoiceId, InvoiceDetails.FileDetailId
	INTO #temp_fdet
	FROM #temp_car INNER JOIN InvoiceDetails ON #temp_car.InvoiceId = InvoiceDetails.InvoiceId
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
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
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
	
	SELECT ReferenceId
	INTO #tempref
	FROM ReferenceDetail INNER JOIN #temp_fdet ON ReferenceDetail.FileDetailId = #temp_fdet.FileDetailId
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

	DELETE Reference 
	FROM Reference INNER JOIN #tempref ON Reference.ID = #tempref.ReferenceId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DROP TABLE #tempref

	DELETE ReferenceDetail 
	FROM ReferenceDetail INNER JOIN Reference ON ReferenceDetail.ReferenceId = Reference.Id
	WHERE Reference.ReferenceDate < @FechaPlus
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE FROM Reference WHERE ReferenceDate < @FechaPlus
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE ThirdPartyDepositsMovement
	FROM ThirdPartyDepositsMovement INNER JOIN #temp_dep ON ThirdPartyDepositsMovement.ThirdPartyDepositID = #temp_dep.Id
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	DELETE ThirdPartyDeposits
	FROM ThirdPartyDeposits INNER JOIN #temp_dep ON ThirdPartyDeposits.Id = #temp_dep.Id

	DELETE #temp_Nota  
	FROM #temp_Nota INNER JOIN #temp_NotaNo ON #temp_Nota.Id = #temp_NotaNo.Id
	
	SELECT DISTINCT #temp_Nota.Id, DebitCreditNoteDetail.Id AS DetailId
	INTO #temp_fnot
	FROM #temp_Nota INNER JOIN DebitCreditNoteDetail ON #temp_Nota.Id = DebitCreditNoteDetail.DebitCreditNoteID
	
	INSERT #temp_fnot
	SELECT DebitCreditNoteDetail.DebitCreditNoteID, DebitCreditNoteDetail.Id
	FROM DebitCreditNoteDetail INNER JOIN InvoiceDetails ON DebitCreditNoteDetail.InvoiceDetailId = InvoiceDetails.Id
	INNER JOIN #temp_fdet ON InvoiceDetails.FileDetailId = #temp_fdet.FileDetailId
	LEFT JOIN #temp_fnot ON #temp_fnot.DetailId = DebitCreditNoteDetail.Id
	WHERE #temp_fnot.DetailId IS NULL
		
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
		
	--
	DELETE #temp_fnot 
	FROM #temp_fnot INNER JOIN DebitCreditNoteDetail ON #temp_fnot.DetailId = DebitCreditNoteDetail.Id
	--
	
	DELETE DebitCreditNote
	FROM DebitCreditNote LEFT JOIN DebitCreditNoteDetail ON DebitCreditNote.ID = DebitCreditNoteDetail.DebitCreditNoteID
	WHERE DebitCreditNoteDetail.DebitCreditNoteID IS NULL 
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	--DELETE DebitCreditNote
	--FROM DebitCreditNote INNER JOIN #temp_fnot ON DebitCreditNote.ID = #temp_fnot.Id
	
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
			
	DELETE FROM TreasuryAccountMovements WHERE [Date] < @FechaPlus 
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
		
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
	

----  OJO AQUI
----el update para bancos no lleva formas de pago, solo el initial 
UPDATE TreasuryAccounts SET InitialAmount = #temp_SaldoTesoreria1.Saldo
FROM TreasuryAccounts INNER JOIN #temp_SaldoTesoreria1 ON 
TreasuryAccounts.TreasuryAccountsID = #temp_SaldoTesoreria1.TreasuryAccountsID AND
TreasuryAccounts.BankID = #temp_SaldoTesoreria1.BankID AND
TreasuryAccounts.Number = #temp_SaldoTesoreria1.Number
WHERE TreasuryAccounts.BankAccountTypeId < 3

--creacion documento dummy para el saldo inicial de las cajas

DECLARE @FechaAntes DATETIME, @IdEmpresa INT
SET @FechaAntes = DATEADD(Day, -1, @Fecha)
SELECT @IdEmpresa = Id FROM ThirdParties WHERE DocumentNumber = @NITemp
IF @IdEmpresa IS NULL
	SELECT @IdEmpresa = MIN(ID) FROM ThirdParties


INSERT TreasuryDocuments (AccountingDocumentID, DocumentNumber, AgencyBranchID, IssueDate, Amount, ThirdPartyID,
	StateID, TransactionTypeID, Observation, CoinIATACode)
SELECT 4, [Number], @branches, @FechaAntes, Saldo, @IdEmpresa, 1, 7, 
	'Saldo Inicial DataQuality', CoinIATACode 
FROM #temp_SaldoTesoreria1
WHERE BankAccountTypeId > 2


INSERT TreasuryDocumentsDetail (DocumentNumber, AccountingDocumentID, AgencyBranchID, ConceptID, ConceptAmount, TreasuryDocumentID)
SELECT DocumentNumber, AccountingDocumentID, @branches, 0, Amount, Id
FROM TreasuryDocuments WHERE Observation = 'Saldo Inicial DataQuality'	
------------------------------------------------------------


INSERT TreasuryPaymentsDetail (DocumentNumber, AccountingDocumentID, AgencyBranchID, Detail, 
	Amount, PaymentMethodID, MovementDate, TreasuryDocumentID)

SELECT DocumentNumber, AccountingDocumentID, @branches, 'Saldo Inicial DataQuality', 
	#temp_doc2.totalmov, #temp_doc2.PaymentMethodID, 
	TreasuryDocuments.IssueDate, TreasuryDocuments.Id
FROM TreasuryDocuments INNER JOIN #temp_doc2 ON TreasuryDocuments.DocumentNumber = #temp_doc2.AccountNumber
WHERE Observation = 'Saldo Inicial DataQuality'


INSERT TreasuryTRM (AgencyBranchID, AccountingDocumentID, DocumentNumber, TRM, DateTRM, TreasuryDocumentID)
SELECT @branches, 4,  DocumentNumber, 1, IssueDate, Id
FROM TreasuryDocuments WHERE Observation = 'Saldo Inicial DataQuality'


INSERT TreasuryAccountMovements (BankID, AccountNumber, TransactionTypeID, Amount, DocumentNumber, ThirdPartyID,
[Date], Clearing, Sign, AccountingDocumentID, AgencyBranchID, DateClearing, Selected, TreasuryDocumentID)
SELECT TreasuryAccounts.BankID, TreasuryAccounts.Number, 7, Amount, DocumentNumber, (SELECT TOP 1 ID FROM ThirdParties),
  IssueDate, 1, '+', 4, @branches, IssueDate, 0, Id
FROM TreasuryDocuments INNER JOIN TreasuryAccounts ON TreasuryDocuments.DocumentNumber = TreasuryAccounts.Number
WHERE Observation = 'Saldo Inicial DataQuality'

----------------------------------------------------------------



	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )


---   FIN OJO

	DELETE RTDetail
	FROM RTDetail INNER JOIN RTProcess ON RTDetail.rtProcessID = RTProcess.Id
	WHERE FinalDate < @FechaPlus
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE FROM RTProcess WHERE FinalDate < @FechaPlus
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE Movement
	FROM Movement INNER JOIN #temp_car ON Movement.InvoiceId = #temp_car.InvoiceId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE Balance
	FROM Balance INNER JOIN #temp_car ON Balance.InvoiceId = #temp_car.InvoiceId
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

	SELECT DISTINCT FileId
	INTO #tempff
	FROM FileDetails INNER JOIN #temp_fdet ON FileDetails.Id = #temp_fdet.FileDetailId

 	DELETE FileDetails
	FROM FileDetails INNER JOIN #temp_fdet ON FileDetails.Id = #temp_fdet.FileDetailId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	--
	DELETE #tempff 
	FROM #tempff INNER JOIN FileDetails ON #tempff.FileId = FileDetails.FileId
	--
	
	DELETE [File]
	FROM [File] INNER JOIN #tempff ON [File].Id = #tempff.FileId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE Invoice
	FROM Invoice INNER JOIN #temp_fdet ON Invoice.Id = #temp_fdet.InvoiceId
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE FROM DailyTRM WHERE TRMDate < @FechaPlus
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )

	DELETE FROM Aud_TransactionLog WHERE TransDate < @FechaPlus
	IF @@ERROR > 0
		INSERT INTO #dsMensajes VALUES (@@ERROR, (SELECT [TEXT] FROM SYS.messages WHERE message_id =@@ERROR AND language_id=3082) )
	
	INSERT INTO Aud_TransactionLog (DocumentValue, TransTypeCode, TransDate, UserName) VALUES ('DATAQUALITY', 250, GETDATE(), @strUser)

IF (SELECT COUNT(*) FROM #dsMensajes) > 0
	ROLLBACK TRAN
ELSE
BEGIN
	COMMIT TRANSACTION
	INSERT INTO #dsMensajes VALUES (0, 'Proceso finalizado correctamente' )
END				
SELECT * FROM #dsMensajes

	-- fin borrado de ventas -------parece mueren en el commit-----------
--DROP TABLE #dsMensajes
--DROP TABLE #temp_car
--DROP TABLE #temp_carOtro
--DROP TABLE #temp_carOtro1
--DROP TABLE #temp_dep
--DROP TABLE #temp_depOtro
--DROP TABLE #temp_NotaNo
--DROP TABLE #temp_Nota
--DROP TABLE #temp_ReciboNo
--DROP TABLE #temp_Recibo
--DROP TABLE #temp_SaldoTesoreria
--DROP TABLE #temp_Branch
--DROP TABLE #temp_contab
--DROP TABLE #docIni
--DROP TABLE #docIni1
--DROP TABLE #docIniDel
--DROP TABLE #docIniF


-----------------FIN DE TRANSACCION POR HACER -----------------------------------
	DBCC SHRINKDATABASE (0, 0, NOTRUNCATE) WITH NO_INFOMSGS
	--GO
	DBCC SHRINKDATABASE (0, 0, TRUNCATEONLY) WITH NO_INFOMSGS
	--GO
	----
	ALTER DATABASE BackOffice SET RECOVERY SIMPLE
	--GO
	DBCC SHRINKFILE (BackOffice_Log, NOTRUNCATE) WITH NO_INFOMSGS
	--GO
	DBCC SHRINKFILE (BackOffice_Log, TRUNCATEONLY) WITH NO_INFOMSGS
	--GO
	ALTER DATABASE BackOffice SET RECOVERY FULL
	--GO


END

