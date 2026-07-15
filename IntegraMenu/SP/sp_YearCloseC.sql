CREATE PROCEDURE [dbo].[sp_YearCloseC]  (@intCompanyID int,
								 @datCierre datetime,
								 @datFecha datetime,
								 @intComprobante int,
								 @intDocumento int,
								 @strDocumento varchar(50)
								 ) AS

BEGIN

SET DATEFORMAT ymd

SELECT @datCierre = CAST(STR(YEAR(@datCierre), 4, 0) + '-' + LTRIM(STR(MONTH(@datCierre), 2, 0)) + '-' + 
	LTRIM(STR(DAY(@datCierre),2,0)) AS DATETIME)

DECLARE @RealdatFinalDate datetime
DECLARE @TransactionNIIF INT
SELECT @RealdatFinalDate =  @datCierre
SELECT @datCierre = DATEADD(DAY, 1, @datCierre)								 

-- obtenemos las oficinas de una compañia
SELECT ID, name 
INTO #temp_Branch
FROM TravelAgencyBranches 
WHERE CompanyID = @intCompanyID								 

SELECT @TransactionNIIF = Companies.TransactionIDNIIF 
FROM Companies WHERE Id = @intCompanyID


-- buscamos el ultimo cierre anterior a lA fecha de cierre anual
DECLARE @LastCloseDate datetime

SELECT @LastCloseDate = MAX(DatesOfAccountantsReport.Date) 
FROM DatesOfAccountantsReport INNER JOIN #temp_Branch ON DatesOfAccountantsReport.AgencyBranchID = #temp_Branch.ID
WHERE DatesOfAccountantsReport.Date < @datCierre

CREATE TABLE #temp_period (AgencyBranchID INT, AccountID INT, ThirdPartyID INT,
	AccountClass CHAR(1), AccountGroup CHAR(1), AccountGreater CHAR(2), 
	SubAccount CHAR(2), AuxiliarAccount CHAR(44), InitialBalance DECIMAL(18, 2),
	oficina VARCHAR(50), CenterCostID INT)

DECLARE @intError INT
SET @intError = 0

IF @LastCloseDate IS NOT NULL	--   hay cierre anterior 
BEGIN
	--  compara el cierre de DatesOfAccountantsReport con el de DatesOfAccountantsCostCenter	
	SELECT DatesOfAccountantsReport.Id, DatesOfAccountantsCostCenter.CostCentersID,
		CASE WHEN DatesOfAccountantsReport.Initial = 1 AND 
			Accounts.CountableNature = 'C' THEN
			DatesOfAccountantsReport.InitialBalance *-1
		ELSE DatesOfAccountantsReport.InitialBalance END +	
			DatesOfAccountantsReport.Debits - DatesOfAccountantsReport.Credits 
		AS InitialBalance,

		CASE WHEN DatesOfAccountantsReport.Initial = 1 AND 
			Accounts.CountableNature = 'C' THEN
			DatesOfAccountantsCostCenter.InitialBalance *-1
		ELSE DatesOfAccountantsCostCenter.InitialBalance END +	
			DatesOfAccountantsCostCenter.Debits - DatesOfAccountantsCostCenter.Credits 
		AS InitialBalanceCC,
		#temp_Branch.name AS oficina, 
		DatesOfAccountantsReport.AccountID,
		DatesOfAccountantsReport.AgencyBranchID, DatesOfAccountantsReport.ThirdPartyID 
		
	INTO #temp_m
	FROM DatesOfAccountantsReport INNER JOIN DatesOfAccountantsCostCenter ON
		DatesOfAccountantsCostCenter.DatesOfAccountantsID = 
		DatesOfAccountantsReport.Id
	INNER JOIN #temp_Branch ON
		DatesOfAccountantsReport.AgencyBranchID = #temp_Branch.ID
	INNER JOIN Accounts ON
		DatesOfAccountantsReport.AccountID = Accounts.ID
	WHERE DatesOfAccountantsReport.Date = @LastCloseDate AND
		Accounts.AccountClass BETWEEN '4' AND '7' 	
		
	SELECT @intError = ISNULL(Id, 0)	
	FROM #temp_m	
	GROUP BY Id, InitialBalance
	HAVING InitialBalance - SUM(InitialBalanceCC) <> 0
	
	-- mandamos error
	IF @intError <> 0
	  Begin
		--Modificacion Omar Rojas
		--Se Incluye el Script para cuadrar los Centros de Costo
		--Se creara un Centro de Costo por cada año a Cerrar y se denominara
		--9999xxxx donde xxxx es el año al cual se le desea realizar el cierre
		--Se excluye el RaiseError
		SET DATEFORMAT ymd
		DECLARE @fechacierre DATETIME
		declare @LastCloseDateCierre DATETIME
		declare @cencosto INT
		declare @CompanyID INT
		declare @error INT

		SET @fechacierre = @datCierre	--  COLOCAR FECHA DEL COMPROBANTE DE CANCELACION QUE SE 
										--  DESEA REALIZAR (YYYY-MM-DD)
		Declare @anocierre nvarchar(10)
		set @anocierre='7777' + STR(YEAR(@datCierre), 4, 0)

		Declare @NombreCierre nvarchar(100)
		set @NombreCierre='Centro Costo Cierre Año ' + STR(YEAR(@datCierre), 4, 0)

		Declare @IdCCCierre int

		declare @TravelAgencyID int
		Select @TravelAgencyID= TravelAgencyID from CostCenters



		INSERT INTO [Backoffice].[dbo].[CostCenters]
           ([TravelAgencyID]
           ,[Code]
           ,[Name])
		VALUES
           (@TravelAgencyID,@anocierre,@NombreCierre)
	
		set @IdCCCierre=scope_identity()

		SET @cencosto = @IdCCCierre		--  CENTRO DE COSTO SOBRE EL QUE SE VAN A AJUSTAR
									--  LAS DIFERENCIAS, SE OBTIENE:
									--  SELECT * FROM CostCenters 			
									--  Y ESCOGER ALGUN CAMPO CostCenters.Id
		declare @CompanyCierre int
		select @CompanyCierre =  id  from Companies

		SET @CompanyID = @CompanyCierre	--  COMPAÑIA CONTABLE QUE SE VA A CERRAR, SE OBTIENE:
									--  SELECT * FROM Companies
										--  Y ESCOGER ALGUN CAMPO Companies.Id
		SET @error = 0
		SELECT * FROM CostCenters WHERE Id = @cencosto
		IF @@ROWCOUNT = 0
			SET @error = @error + 1
		
		SELECT * FROM Companies WHERE Id = @CompanyID
		
		IF @@ROWCOUNT = 0
			SET @error = @error + 1
		
		SELECT ID INTO #temp_BranchCierre FROM TravelAgencyBranches WHERE CompanyID = @CompanyID
		
		SELECT @LastCloseDateCierre = MAX(DatesOfAccountantsReport.Date)
		FROM DatesOfAccountantsReport 
		INNER JOIN #temp_BranchCierre ON DatesOfAccountantsReport.AgencyBranchID = #temp_BranchCierre.Id
		WHERE DatesOfAccountantsReport.Date < @fechacierre

		IF @LastCloseDateCierre IS NOT NULL AND @error = 0	--   hay cierre anterior
			BEGIN
				-- diferencias
				SELECT DatesOfAccountantsReport.Id, --DatesOfAccountantsCostCenter.CostCentersID,
				DatesOfAccountantsReport.InitialBalance - SUM(DatesOfAccountantsCostCenter.InitialBalance) AS	InitialBalance,
				DatesOfAccountantsReport.Debits - SUM(DatesOfAccountantsCostCenter.Debits) AS Debits,
				DatesOfAccountantsReport.Credits -SUM(DatesOfAccountantsCostCenter.Credits) AS Credits
				INTO #temp_mCierre
				FROM DatesOfAccountantsReport 
				INNER JOIN DatesOfAccountantsCostCenter ON DatesOfAccountantsCostCenter.DatesOfAccountantsID = DatesOfAccountantsReport.Id
				INNER JOIN #temp_BranchCierre ON DatesOfAccountantsReport.AgencyBranchID = #temp_BranchCierre.ID
				INNER JOIN Accounts ON DatesOfAccountantsReport.AccountID = Accounts.ID
				WHERE DatesOfAccountantsReport.Date = @LastCloseDateCierre
				GROUP BY DatesOfAccountantsReport.Id, DatesOfAccountantsReport.InitialBalance,
				DatesOfAccountantsReport.Debits, DatesOfAccountantsReport.Credits
				HAVING (DatesOfAccountantsReport.InitialBalance + DatesOfAccountantsReport.Debits -
				DatesOfAccountantsReport.Credits) <> (SUM(DatesOfAccountantsCostCenter.InitialBalance) +
				SUM(DatesOfAccountantsCostCenter.Debits) - SUM(DatesOfAccountantsCostCenter.Credits))
			
				-- ajustes donde hay @cencosto
				UPDATE DatesOfAccountantsCostCenter 
				SET InitialBalance = DatesOfAccountantsCostCenter.InitialBalance + #temp_mCierre.InitialBalance,
				Debits = DatesOfAccountantsCostCenter.Debits + #temp_mCierre.Debits,
				Credits = DatesOfAccountantsCostCenter.Credits + #temp_mCierre.Credits
				FROM DatesOfAccountantsCostCenter 
				INNER JOIN #temp_mCierre ON DatesOfAccountantsCostCenter.DatesOfAccountantsID = #temp_mCierre.Id
				WHERE DatesOfAccountantsCostCenter.CostCentersID = @cencosto

				DELETE #temp_mCierre
				FROM DatesOfAccountantsCostCenter 
				INNER JOIN #temp_mCierre ON DatesOfAccountantsCostCenter.DatesOfAccountantsID = #temp_mCierre.Id
				WHERE DatesOfAccountantsCostCenter.CostCentersID = @cencosto

				INSERT DatesOfAccountantsCostCenter (DatesOfAccountantsID, CostCentersID,
				InitialBalance,	Debits, Credits)
				SELECT Id, @cencosto, InitialBalance, Debits, Credits
				FROM #temp_mCierre 
				DROP TABLE #temp_mCierre
			END
		DROP TABLE #temp_BranchCierre
	  END
	
	--RAISERROR ('Existe descuadre en saldos de centros de costo', 16, 1)	
	--Fin Modificacion Omar Rojas
	
	delete from #temp_m
	

	INSERT INTO #temp_m
	SELECT DatesOfAccountantsReport.Id, DatesOfAccountantsCostCenter.CostCentersID,
		CASE WHEN DatesOfAccountantsReport.Initial = 1 AND 
			Accounts.CountableNature = 'C' THEN
			DatesOfAccountantsReport.InitialBalance *-1
		ELSE DatesOfAccountantsReport.InitialBalance END +	
			DatesOfAccountantsReport.Debits - DatesOfAccountantsReport.Credits 
		AS InitialBalance,
		CASE WHEN DatesOfAccountantsReport.Initial = 1 AND 
			Accounts.CountableNature = 'C' THEN
			DatesOfAccountantsCostCenter.InitialBalance *-1
		ELSE DatesOfAccountantsCostCenter.InitialBalance END +	
			DatesOfAccountantsCostCenter.Debits - DatesOfAccountantsCostCenter.Credits 
		AS InitialBalanceCC,
		#temp_Branch.name AS oficina, 
		DatesOfAccountantsReport.AccountID,
		DatesOfAccountantsReport.AgencyBranchID, DatesOfAccountantsReport.ThirdPartyID 
	FROM DatesOfAccountantsReport INNER JOIN DatesOfAccountantsCostCenter ON
		DatesOfAccountantsCostCenter.DatesOfAccountantsID = 
		DatesOfAccountantsReport.Id
	INNER JOIN #temp_Branch ON
		DatesOfAccountantsReport.AgencyBranchID = #temp_Branch.ID
	INNER JOIN Accounts ON
		DatesOfAccountantsReport.AccountID = Accounts.ID
	WHERE DatesOfAccountantsReport.Date = @LastCloseDate AND
		Accounts.AccountClass BETWEEN '4' AND '7' 	


	-- sin CC
	INSERT #temp_period
	SELECT AgencyBranchID, AccountID, ThirdPartyID,
		Accounts.AccountClass, Accounts.AccountGroup,
		Accounts.AccountGreater, Accounts.SubAccount,
		Accounts.AuxiliarAccount, 
		ROUND(SUM(			
			CASE WHEN DatesOfAccountantsReport.Initial = 1 AND 
				Accounts.CountableNature = 'C' THEN
				DatesOfAccountantsReport.InitialBalance *-1
			ELSE DatesOfAccountantsReport.InitialBalance END	
			+ DatesOfAccountantsReport.Debits - DatesOfAccountantsReport.Credits), 2) 
		AS InitialBalance,
		#temp_Branch.name as oficina, 0
	FROM DatesOfAccountantsReport INNER JOIN #temp_Branch ON
		DatesOfAccountantsReport.AgencyBranchID = #temp_Branch.ID
	INNER JOIN Accounts ON
		DatesOfAccountantsReport.AccountID = Accounts.ID
	LEFT JOIN DatesOfAccountantsCostCenter ON
		DatesOfAccountantsCostCenter.DatesOfAccountantsID = 
		DatesOfAccountantsReport.Id
	WHERE DatesOfAccountantsReport.Date = @LastCloseDate AND
		Accounts.AccountClass BETWEEN '4' AND '7' AND
		DatesOfAccountantsCostCenter.DatesOfAccountantsID IS NULL
	GROUP BY AgencyBranchID, AccountID, ThirdPartyID,
		Accounts.AccountClass, Accounts.AccountGroup,
		Accounts.AccountGreater, Accounts.SubAccount,
		Accounts.AuxiliarAccount, #temp_Branch.name 	

	-- con CC
	INSERT #temp_period
	SELECT #temp_m.AgencyBranchID, #temp_m.AccountID, #temp_m.ThirdPartyID,
		Accounts.AccountClass, Accounts.AccountGroup,
		Accounts.AccountGreater, Accounts.SubAccount,
		Accounts.AuxiliarAccount, 
		ROUND(SUM(#temp_m.InitialBalanceCC), 2),
		#temp_m.oficina, #temp_m.CostCentersID 
	FROM #temp_m INNER JOIN Accounts ON
		#temp_m.AccountID = Accounts.ID
	GROUP BY #temp_m.AgencyBranchID, #temp_m.AccountID, #temp_m.ThirdPartyID,
		Accounts.AccountClass, Accounts.AccountGroup, Accounts.AccountGreater,
		Accounts.SubAccount, Accounts.AuxiliarAccount, #temp_m.oficina,
		#temp_m.CostCentersID	

	set @intError=0

	END		
ELSE
SET @LastCloseDate = CAST('2000-1-1' AS DATETIME)

IF @intError = 0
BEGIN
			
			-- no dejo entrar los documentos de la fecha del ultimo cierre (por la hora)
	SELECT @LastCloseDate = DATEADD(DAY, 1, @LastCloseDate)

	SELECT @LastCloseDate = CAST(STR(YEAR(@LastCloseDate), 4, 0) + '-' + LTRIM(STR(MONTH(@LastCloseDate), 2, 0)) + '-' + 
		LTRIM(STR(DAY(@LastCloseDate),2,0)) AS DATETIME)
			
	SELECT CountableMovement.AgencyBranchID, CountableMovement.AccountID, Accounts.AccountClass, Accounts.AccountGroup,
		Accounts.AccountGreater, Accounts.SubAccount, Accounts.AuxiliarAccount, CountableMovement.ThirdPartyID, 
		ROUND(SUM(CASE CountableMovement.MovementType WHEN 'D' THEN Value ELSE Value*-1 END), 2) AS Value, 
		SUM(CountableMovement.Base) AS base,
		TravelAgencyBranches.name as oficina, CountableMovement.CenterCostID, 0 AS NIIF
	INTO #temp_mov
	FROM CountableMovement INNER JOIN Accounts ON CountableMovement.AccountID = Accounts.ID
	INNER JOIN TravelAgencyBranches ON CountableMovement.AgencyBranchID = TravelAgencyBranches.ID	
	WHERE CountableMovement.Date >= @LastCloseDate AND CountableMovement.date < @datCierre AND
		Accounts.AccountClass BETWEEN '4' AND '7' AND CountableMovement.CompanyID = @intCompanyID AND
		CountableMovement.TransactionID <> @TransactionNIIF
	GROUP BY CountableMovement.AgencyBranchID, CountableMovement.AccountID, Accounts.AccountClass, Accounts.AccountGroup,
		Accounts.AccountGreater, Accounts.SubAccount, Accounts.AuxiliarAccount, CountableMovement.ThirdPartyID, TravelAgencyBranches.name,
		CountableMovement.CenterCostID

	INSERT #temp_mov
	SELECT CountableMovement.AgencyBranchID, CountableMovement.AccountID, Accounts.AccountClass, Accounts.AccountGroup,
		Accounts.AccountGreater, Accounts.SubAccount, Accounts.AuxiliarAccount, CountableMovement.ThirdPartyID, 
		ROUND(SUM(CASE CountableMovement.MovementType WHEN 'D' THEN Value ELSE Value*-1 END), 2) AS Value, 
		SUM(CountableMovement.Base) AS base,
		TravelAgencyBranches.name as oficina, CountableMovement.CenterCostID, 1 AS NIIF
	FROM CountableMovement INNER JOIN Accounts ON CountableMovement.AccountID = Accounts.ID
	INNER JOIN TravelAgencyBranches ON CountableMovement.AgencyBranchID = TravelAgencyBranches.ID	
	WHERE CountableMovement.Date >= @LastCloseDate AND CountableMovement.date < @datCierre AND
		Accounts.AccountClass BETWEEN '4' AND '7' AND CountableMovement.CompanyID = @intCompanyID AND
		CountableMovement.TransactionID = @TransactionNIIF
	GROUP BY CountableMovement.AgencyBranchID, CountableMovement.AccountID, Accounts.AccountClass, Accounts.AccountGroup,
		Accounts.AccountGreater, Accounts.SubAccount, Accounts.AuxiliarAccount, CountableMovement.ThirdPartyID, TravelAgencyBranches.name,
		CountableMovement.CenterCostID

----------------------------	
	
	SELECT @intCompanyID AS CompanyID, 
		ISNULL(#temp_mov.AgencyBranchID, #temp_period.AgencyBranchID) AS AgencyBranchID,
		@intDocumento AS DocumentID, @strDocumento AS DocumentNumber,
		@datFecha AS Date, MONTH(@datFecha) AS Month, YEAR(@datFecha) AS Year, 
		ISNULL(#temp_mov.AccountID, #temp_period.AccountID) AS AccountID,
		ISNULL(#temp_mov.AccountClass, #temp_period.AccountClass) AS AccountClass,
		ISNULL(#temp_mov.AccountGroup, #temp_period.AccountGroup) AS AccountGroup,
		ISNULL(#temp_mov.AccountGreater,  #temp_period.AccountGreater) AS AccountGreater,
		ISNULL(#temp_mov.SubAccount, #temp_period.SubAccount) AS SubAccount,
		ISNULL(#temp_mov.AuxiliarAccount, #temp_period.AuxiliarAccount) AS AuxiliarAccount,
		ISNULL(#temp_mov.ThirdPartyID, #temp_period.ThirdPartyID) AS ThirdPartyID,
		ISNULL(#temp_mov.CenterCostID, #temp_period.CenterCostID) AS CenterCostID,
		CASE WHEN (
			CASE WHEN #temp_mov.NIIF = 0 THEN ISNULL(#temp_period.InitialBalance, 0) ELSE 0 END + 
			ISNULL(#temp_mov.Value, 0))*-1 > 0 THEN 'D' ELSE 'C' END AS MovementType,	
		ABS(CASE WHEN #temp_mov.NIIF = 0 THEN ISNULL(#temp_period.InitialBalance, 0) ELSE 0 END + 
			ISNULL(#temp_mov.Value, 0)) Value,
		0 AS Base,	
		'Asiento de Cancelación Oficina ' + 
		isnull(#temp_mov.oficina, #temp_period.oficina) AS Detail, 
		0 AS Closed, CASE WHEN #temp_mov.NIIF = 0 THEN @intComprobante ELSE @TransactionNIIF END AS TransactionID,
		#temp_mov.NIIF
	INTO #temp_fin
	FROM #temp_mov FULL JOIN #temp_period ON
		#temp_mov.AgencyBranchID = #temp_period.AgencyBranchID AND
		#temp_mov.AccountID = #temp_period.AccountID AND 
		#temp_mov.ThirdPartyID = #temp_period.ThirdPartyID AND
		#temp_mov.CenterCostID = #temp_period.CenterCostID
	
	DECLARE @tdebito DECIMAL(18,2)
	DECLARE @tcredito DECIMAL(18,2)
	DECLARE @tvalor DECIMAL(18,2)
	DECLARE @tipMov CHAR(1)
	DECLARE @tAccountID INT
	DECLARE @AccountClass CHAR(1)
	DECLARE @AccountGroup CHAR(1)
	DECLARE @AccountGreater CHAR(2)
	DECLARE @SubAccount CHAR(2)
	DECLARE @AuxiliarAccount CHAR(44)


	SELECT @tdebito = SUM(CASE WHEN MovementType = 'D' THEN Value ELSE 0 END),
		@tcredito = SUM(CASE WHEN MovementType = 'C' THEN Value ELSE 0 END)
	FROM #temp_fin WHERE NIIF = 0

	IF @tdebito > @tcredito     
		BEGIN
			SET @tvalor = @tdebito - @tcredito 
			SET @tipMov = 'C'
			SELECT @tAccountID = AccountUtilityID, @AccountClass = AccountClass, 
				@AccountGroup = AccountGroup, @AccountGreater = AccountGreater, 
				@SubAccount = SubAccount, @AuxiliarAccount = AuxiliarAccount
			FROM LostAndUtilityAccounts INNER JOIN Accounts ON
				LostAndUtilityAccounts.AccountUtilityID = Accounts.ID
		END
	ELSE
		BEGIN
			SET @tvalor = @tcredito	- @tdebito
			SET @tipMov = 'D'
			SELECT @tAccountID = AccountLostID, @AccountClass = AccountClass, 
				@AccountGroup = AccountGroup, @AccountGreater = AccountGreater, 
				@SubAccount = SubAccount, @AuxiliarAccount = AuxiliarAccount 
			FROM LostAndUtilityAccounts INNER JOIN Accounts ON
				LostAndUtilityAccounts.AccountLostID = Accounts.ID
		END	


-------------------niif----------------------------------------------	
---------------------CREA 39360501 NIIF------------
DECLARE @tAccountID1 INT
DECLARE @tgrup INT
DECLARE @tagy INT
DECLARE @tgrre INT
DECLARE @tsub INT
DECLARE @TERCEROAGEN INT
DECLARE @LLEVA BIT
DECLARE @LLEVA1 BIT
SET @tAccountID1 = 0
SET @tgrup = 0
SET @tgrre = 0
SET @tsub = 0

SELECT @TERCEROAGEN = ThirdParties.Id 
FROM ThirdParties INNER JOIN Companies ON ThirdParties.DocumentNumber = Companies.NIT

SELECT @tagy = AgencyID
FROM TravelAgencyBranches WHERE IsPrincipal = 1

SELECT @tAccountID1 = Accounts.Id
FROM Accounts WHERE AccountClass = '3' AND AccountGroup = '9' AND AccountGreater = '36' AND
	SubAccount = '05' AND AuxiliarAccount = '01'

IF @tAccountID1 = 0
BEGIN

	SELECT @tgrup = Accounts.Id
	FROM Accounts WHERE AccountClass = '3' AND AccountGroup = '9' AND AccountGreater = ''
	
	IF @tgrup = 0
	INSERT INTO Accounts (TravelAgencyID, AccountClass, AccountGroup, AccountGreater,
	SubAccount, AuxiliarAccount, Name, Affectable, ThirdParty, CostCenter, CountableNature,
	InflationAdjustment, AdjustmentDebitCountableCount, AdjustmentCreditCountableCount,
	AccountCharacteristicID, AlternatingCodeID, SubAccountGroupsNameId, AccountGroupsNameID,
	Inactive) VALUES (@tagy, '3', '9', '', '', '', 'NIIF', 0, 0, 0, 'C', 0, 0, 0, 0, 0, 0, 0, 0)

	SELECT @tgrre = Accounts.Id
	FROM Accounts WHERE AccountClass = '3' AND AccountGroup = '9' AND AccountGreater = '36' AND 
		SubAccount = ''
	
	IF @tgrre = 0
	INSERT INTO Accounts (TravelAgencyID, AccountClass, AccountGroup, AccountGreater,
	SubAccount, AuxiliarAccount, Name, Affectable, ThirdParty, CostCenter, CountableNature,
	InflationAdjustment, AdjustmentDebitCountableCount, AdjustmentCreditCountableCount,
	AccountCharacteristicID, AlternatingCodeID, SubAccountGroupsNameId, AccountGroupsNameID,
	Inactive) VALUES (@tagy, '3', '9', '36', '', '', 'NIIF', 0, 0, 0, 'C', 0, 0, 0, 0, 0, 0, 0, 0)


	SELECT @tsub = Accounts.Id
	FROM Accounts WHERE AccountClass = '3' AND AccountGroup = '9' AND AccountGreater = '36' AND 
		SubAccount = '05' AND AuxiliarAccount = ''
	
	IF @tsub = 0
	INSERT INTO Accounts (TravelAgencyID, AccountClass, AccountGroup, AccountGreater,
	SubAccount, AuxiliarAccount, Name, Affectable, ThirdParty, CostCenter, CountableNature,
	InflationAdjustment, AdjustmentDebitCountableCount, AdjustmentCreditCountableCount,
	AccountCharacteristicID, AlternatingCodeID, SubAccountGroupsNameId, AccountGroupsNameID,
	Inactive) VALUES (@tagy, '3', '9', '36', '05', '', 'NIIF', 0, 0, 0, 'C', 0, 0, 0, 0, 0, 0, 0, 0)

	INSERT INTO Accounts (TravelAgencyID, AccountClass, AccountGroup, AccountGreater,
	SubAccount, AuxiliarAccount, Name, Affectable, ThirdParty, CostCenter, CountableNature,
	InflationAdjustment, AdjustmentDebitCountableCount, AdjustmentCreditCountableCount,
	AccountCharacteristicID, AlternatingCodeID, SubAccountGroupsNameId, AccountGroupsNameID,
	Inactive) VALUES (@tagy, '3', '9', '36', '05', '01', 'NIIF', 0, 1, 0, 'C', 0, 0, 0, 0, 0, 0, 0, 0)

	SET @tAccountID1 = SCOPE_IDENTITY()
	
-- aqui obtener el id generado

END

-----------------------------------
	DECLARE @tdebito1 DECIMAL(18,2)
	DECLARE @tcredito1 DECIMAL(18,2)
	DECLARE @tvalor1 DECIMAL(18,2)
	DECLARE @tipMov1 CHAR(1)
		
	SET @tvalor1 = 0

	SELECT @tdebito1 = SUM(CASE WHEN MovementType = 'D' THEN Value ELSE 0 END),
		@tcredito1 = SUM(CASE WHEN MovementType = 'C' THEN Value ELSE 0 END)
	FROM #temp_fin WHERE NIIF = 1

	IF @tdebito1 > @tcredito1     
		BEGIN
			SET @tvalor1 = @tdebito1 - @tcredito1 
			SET @tipMov1 = 'C'
		END
	ELSE
		BEGIN
			SET @tvalor1 = @tcredito1 - @tdebito1
			SET @tipMov1 = 'D'
		END	

			
-----------------------------------------------------------------
		
		
	INSERT CountableMovement (CompanyID, AgencyBranchID, 
		DocumentID, DocumentNumber, Date, Month, Year, 
		AccountID, AccountClass, AccountGroup,
		AccountGreater, SubAccount, AuxiliarAccount,
		ThirdPartyID, CenterCostID, MovementType,
		Value, Base, Detail, Closed, TransactionID)
	SELECT CompanyID, AgencyBranchID, 
		DocumentID, DocumentNumber, Date, Month, Year, 
		AccountID, AccountClass, AccountGroup,
		AccountGreater, SubAccount, AuxiliarAccount,
		ThirdPartyID, CenterCostID, MovementType,
		Value, Base, Detail, Closed, TransactionID
	FROM #temp_fin
	
	
	SELECT @LLEVA1 = CASE WHEN ThirdParty = 1 THEN 1 ELSE 0 END
	FROM Accounts WHERE Id = @tAccountID
	
	SELECT @LLEVA = CASE WHEN ThirdParty = 1 THEN 1 ELSE 0 END
	FROM Accounts WHERE Id = @tAccountID1
	
	
	INSERT CountableMovement (CompanyID, AgencyBranchID, 
		DocumentID, DocumentNumber, Date, Month, Year, 
		AccountID, AccountClass, AccountGroup,
		AccountGreater, SubAccount, AuxiliarAccount,
		ThirdPartyID, CenterCostID, MovementType,
		Value, Base, Detail, Closed, TransactionID)	
	SELECT TOP 1 CompanyID, AgencyBranchID, DocumentID, DocumentNumber, Date, Month, Year, 
		@tAccountID, @AccountClass, @AccountGroup, @AccountGreater, @SubAccount, 
		@AuxiliarAccount, 
		CASE WHEN @LLEVA1 = 1 THEN @TERCEROAGEN ELSE 0 END,
		0, @tipMov, @tvalor, 0, 
		'Asiento de Cancelación Contrapartida ' +
		CASE WHEN @tipMov = 'C' THEN 'Utilidad' ELSE 'Perdida' END, 0, TransactionID 
	FROM #temp_fin
	
-----
	IF @tvalor1 <> 0
	INSERT CountableMovement (CompanyID, AgencyBranchID, 
		DocumentID, DocumentNumber, Date, Month, Year, 
		AccountID, AccountClass, AccountGroup,
		AccountGreater, SubAccount, AuxiliarAccount,
		ThirdPartyID, CenterCostID, MovementType,
		Value, Base, Detail, Closed, TransactionID)	
	SELECT TOP 1 CompanyID, AgencyBranchID, DocumentID, DocumentNumber, Date, Month, Year, 
		@tAccountID1, '3', '9', '36', '05', '01', 
		CASE WHEN @LLEVA = 1 THEN @TERCEROAGEN ELSE 0 END,
		0, @tipMov1, @tvalor1, 0, 
		'Asiento de Cancelación Contrapartida NIIF' +
		CASE WHEN @tipMov1 = 'C' THEN 'Utilidad' ELSE 'Perdida' END, 0, @TransactionNIIF 
	FROM #temp_fin
--
	DROP TABLE #temp_fin
	DROP TABLE #temp_mov

END

	
DROP TABLE #temp_Branch		
DROP TABLE #temp_period
	

END
