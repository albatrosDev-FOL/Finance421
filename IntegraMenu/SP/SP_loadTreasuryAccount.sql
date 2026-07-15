CREATE PROCEDURE [dbo].[SP_loadTreasuryAccount] (@AgencyBranchID INT)    
AS
BEGIN
	
	SET NOCOUNT ON;
		SELECT  TreasuryAccounts.CoinIATACode, 
			 TreasuryAccounts.AccountID,	
			 TreasuryAccounts.BankID, 
			 TreasuryAccounts.Number,
			 TreasuryAccounts.TreasuryAccountsID,
			 TravelAgencyBranches.CompanyID,
			 Concepts.ID
		FROM Concepts, TreasuryAccounts INNER JOIN TravelAgencyBranches ON
			TravelAgencyBranches.Id = TreasuryAccounts.AgencyBranchID
		WHERE TreasuryAccounts.DefaultAccount = 1 AND 
			TreasuryAccounts.BankAccountTypeID = 3 AND 
		TreasuryAccounts.AgencyBranchID = @AgencyBranchID
		AND Concepts.ID = 11 AND Concepts.AccountDocumentID = 4 AND Concepts.[Sign] = '+'
	
END
