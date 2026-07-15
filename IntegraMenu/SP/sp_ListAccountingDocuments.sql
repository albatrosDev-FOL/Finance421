CREATE PROCEDURE [dbo].[sp_ListAccountingDocuments](@intTransactionID Int,
						       @intTravelAgencyBranchID Int) As
						       
BEGIN
						       
DECLARE @trancierre INT
DECLARE @doccierre INT
DECLARE @tranniif INT
						       
SELECT @doccierre = DocumentIDCancel, @tranniif = TransactionIDNIIF FROM Companies 
--SELECT @trancierre = TransactionId FROM [AccountingDocument-Transaction] WHERE AccountingDocumentID = @doccierre


If @intTransactionID > 0 
 Begin
   SELECT AccountingDocuments.ID, AccountingDocuments.Name, [AccountingDocument-Transaction].TransactionId
   FROM    AccountingDocuments INNER JOIN [AccountingDocument-Transaction] 
   ON AccountingDocuments.ID = [AccountingDocument-Transaction].AccountingDocumentID
   WHERE ([AccountingDocument-Transaction].TravelAgencyBranchId =@intTravelAgencyBranchID) AND 
   ([AccountingDocument-Transaction].TransactionId =@intTransactionID)
   UNION
   SELECT Id, Name, @tranniif FROM AccountingDocuments WHERE Id = @doccierre AND @intTransactionID = @tranniif
 End

Else
  Begin
   SELECT AccountingDocuments.ID, AccountingDocuments.Name, [AccountingDocument-Transaction].TransactionId
   FROM    AccountingDocuments INNER JOIN [AccountingDocument-Transaction] 
   ON AccountingDocuments.ID = [AccountingDocument-Transaction].AccountingDocumentID
   WHERE ([AccountingDocument-Transaction].TravelAgencyBranchId =@intTravelAgencyBranchID)
   UNION
   SELECT Id, Name, @tranniif FROM AccountingDocuments WHERE Id = @doccierre
  End

END


