DECLARE @trans INT
SELECT @trans = Id FROM AccountingDocuments WHERE Id = 207

IF @trans IS NULL
BEGIN

	INSERT INTO AccountingDocuments (ID, Name) VALUES (207, 'Cierre DataQuality')
	INSERT INTO Transactions (TravelAgencyID, Name, Code) VALUES ((SELECT MIN(Id) FROM TravelAgencies), 'Cierre DataQuality', 'CIE')
	SET @trans = SCOPE_IDENTITY()

	INSERT AccountingDocumentNumber (TravelAgencyBranchID, AccountingDocumentID, DocumentNumber, Prefix, [Manual])
	SELECT TravelAgencyBranches.Id, 207, 0, '', 0
	FROM TravelAgencyBranches

	INSERT [AccountingDocument-Transaction] (AccountingDocumentID, TravelAgencyBranchId, TransactionId)
	SELECT 207, TravelAgencyBranches.Id, @trans
	FROM TravelAgencyBranches

	INSERT INTO Aud_TransactionType (TransTypeCode, [Description], ImageIndex) VALUES (250, 'Limpieza Base de Datos', 2)

END
