CREATE PROCEDURE CargaAutomaticaSaldos 
(
	@intSaldoToInsert Int,
	@dateFecha DATETIME, 
	@decValor DECIMAL(18,2),
	-- Contabilidad Params
	@strCuentaContable VARCHAR(10) = NULL,
	@ThirdPartyID Int = NULL,
	@intCostCenterId Int = NULL,
	--Cartera/Depositos
	@Numero VARCHAR(10) = NULL,
	@dateFechaFacturaVencimiento DATETIME = NULL,
	@strCoinIATAcode VARCHAR(3) = NULL,
	@decTMR DECIMAL(18,2) = NULL,
	@CustomerId Int = NULL,
	@Sucursal Int = NULL
)
AS
BEGIN
	DECLARE @AgencyBranchID INT = (SELECT TOP 1(ID) FROM TravelAgencies)
	DECLARE @CustomerFirstName VARCHAR(50) = ''
	DECLARE @CustomerLastName VARCHAR(50)= ''
	DECLARE @intEmpAgentId INT = (SELECT AgentID FROM Customer WHERE ThirdPartyId = @ThirdPartyID)
	DECLARE @intEmpSalesmanId INT = (SELECT SalesManID FROM Customer WHERE ThirdPartyId = @ThirdPartyID)
	DECLARE @ERROR_MESSAGE VARCHAR(MAX)

	IF @ThirdPartyID IS NOT NULL 
	BEGIN
		IF EXISTS (SELECT ID FROM ThirdParties WHERE ID = @ThirdPartyID)
		BEGIN
			SET @CustomerFirstName = (SELECT FirstName FROM ThirdParties WHERE ID = @ThirdPartyID)
			SET @CustomerLastName = (SELECT LastName FROM ThirdParties WHERE ID = @ThirdPartyID)
		END
		ELSE
		BEGIN
			SET @ThirdPartyID = 0
		END
	END

	IF @intSaldoToInsert = 1 --CONTABILIDAD
	BEGIN
		BEGIN TRY
		DECLARE @AccountID INT = 0
		DECLARE @ThirdPartyAccount INT
		DECLARE @CostCenterAccount INT
		SELECT @AccountID = ID, @ThirdPartyAccount = ThirdParty, @CostCenterAccount = CostCenter FROM Accounts Where [AccountClass]+[AccountGroup]+[AccountGreater]+[SubAccount]+[AuxiliarAccount] = @strCuentaContable
		
		IF @AccountID = 0
		BEGIN
			SELECT 'Error: LA CUENTA ''' + @strCuentaContable + ''' NO EXISTE EN LA BASE DE DATOS, POR FAVOR VERIFIQUE LA HOJA ''CONTABILIDAD'' '
			RETURN	
		END

		IF @ThirdPartyID IS NULL AND @ThirdPartyAccount = 1
		BEGIN
			SELECT 'Error: LA CUENTA ' + CAST(@AccountID AS VARCHAR(15)) + ' TIENE ASOCIADO UN TERCERO Y NO HA SIDO RELACIONADO EN EL EXCEL, POR FAVOR CORRIJA EL ARCHIVO E INTENTELO DE NUEVO'
			RETURN		
		END
		IF @intCostCenterId IS NULL AND @CostCenterAccount = 1
		BEGIN
			SELECT 'Error: LA CUENTA ' + CAST(@AccountID AS VARCHAR(15)) + ' TIENE ASOCIADO UN CENTRO DE COSTO Y NO HA SIDO RELACIONADO EN EL EXCEL, POR FAVOR CORRIJA EL ARCHIVO E INTENTELO DE NUEVO'
			RETURN		
		END

		INSERT INTO [dbo].[DatesOfAccountantsReport]
					([AgencyBranchID],[Date],[AccountID],[ThirdPartyID],[InitialBalance],[Debits],[Credits],[Initial])
		VALUES		(@AgencyBranchID,@dateFecha,@AccountID,@ThirdPartyID,@decValor,0,0,1)

		INSERT INTO [dbo].[DatesOfAccountantsCostCenter]([DatesOfAccountantsID],[CostCentersID],[InitialBalance],[Debits],[Credits])
		VALUES		((SELECT IDENT_CURRENT ('DatesOfAccountantsReport')),@intCostCenterId,@decValor,0,0)
		
		SELECT 'OK'

		END TRY
		BEGIN CATCH						
			SET @ERROR_MESSAGE = ERROR_MESSAGE()
			SELECT 'Error: SE PRESENTO UN ERROR EN LA INSERCION DEL REGISTRO DE CONTABILIDAD CON CUENTA NUMERO '+ @strCuentaContable +' POR FAVOR VALIDE LA HOJA ''CONTABILIDAD'' E INTENTELO DE NUEVO - ERROR DESCRIPCION: '+ @ERROR_MESSAGE
			RETURN
		END CATCH
	END

	IF @intSaldoToInsert = 2 --CARTERA
	BEGIN
		BEGIN TRY
		DECLARE @SupplierId Int = (SELECT id FROM supplier WHERE thirdpartyid = (SELECT [ID] FROM [BackOffice].[dbo].[ThirdParties] WHERE DocumentNumber = (SELECT TOP 1 Nit FROM Companies)))
		DECLARE @intEmpAgentIdCustomer INT = (SELECT AgentID FROM Customer WHERE ID = @CustomerId)
		DECLARE @intEmpSalesmanIdCustomer INT = (SELECT SalesManID FROM Customer WHERE ID = @CustomerId)
		SET @ThirdPartyID = (SELECT ThirdPartyId FROM Customer WHERE ID = @CustomerId)
		SET @CustomerFirstName = (SELECT FirstName FROM ThirdParties WHERE ID = @ThirdPartyID)
		SET @CustomerLastName = (SELECT LastName FROM ThirdParties WHERE ID = @ThirdPartyID)

		--IF NO TIENE SUBPRODUCTO 'Saldo Inicial Cartera'
		DECLARE @ProductId Int = NULL
		DECLARE @SubProductId Int = NULL
		DECLARE @ProductTypeId Int = NULL
		DECLARE @SubProductTypeId Int = NULL
		DECLARE @ConceptId Int = NULL
		DECLARE @ConceptTipoDoc Int = NULL
		DECLARE @ConceptAsientos Int = 0

		SELECT @ProductId = ID, @ProductTypeId = ProductTypeId FROM Products WHERE [Description] LIKE 'Saldo%' AND [Description] LIKE '%Inicial%' AND [Description] LIKE '%Cartera'
		SELECT @SubProductId = ID, @SubProductTypeId = SubProductTypeID FROM SubProducts WHERE ProductID = @ProductId
		SELECT @ConceptId=ID,@ConceptTipoDoc=AccountDocumentID FROM Concepts WHERE [Description] LIKE 'Saldo%' AND [Description] LIKE '%Inicial%' AND [Description] LIKE '%Cartera'
		IF @ConceptId IS NOT NULL
		BEGIN
			SET @ConceptAsientos = (SELECT COUNT(ID) FROM Settlements WHERE ConceptID = @ConceptId)
		END

		IF @ProductId IS NULL OR @ProductTypeId <> 5 OR @SubProductId IS NULL OR @SubProductTypeId <> 10 OR NOT EXISTS (SELECT SupplierID FROM SubProductSuppliers WHERE SubProductID=@SubProductId AND SupplierID=@SupplierId) OR @ConceptId IS NULL OR @ConceptTipoDoc <> 1 OR @ConceptAsientos > 0
		BEGIN
			INSERT INTO [dbo].[Products]([Description],[ValidityDate],[ProductTypeId],[SUMADITIONAL],[Inactive])
			VALUES		('Saldo Inicial Cartera',CAST('31/12/2050' AS DATE),5,NULL,0)

			INSERT ProductByTravelAgencyBranch([ProductID],[TravelAgencyBranchID])
			SELECT p.ID,S.ID FROM Products AS P, TravelAgencyBranches AS S
			WHERE P.ID = (SELECT IDENT_CURRENT ('Products'))
			
			INSERT INTO [dbo].[SubProducts]([Description],[SubProductTypeID],[Owner],[ComissionPercentage],[Price],[TypeOfIva],[NetComission],[ProductID])
			VALUES		('Saldo Inicial Cartera',10,0,0,0,3,0,(SELECT IDENT_CURRENT ('Products')))

			INSERT INTO [dbo].[SubProductSuppliers]([SubProductID],[SupplierID])
			VALUES		((SELECT IDENT_CURRENT ('SubProducts')),@SupplierId)
			
			INSERT INTO [dbo].[Concepts]([ID],[AccountDocumentID],[Description],[Sign],[ToEliminate])
			VALUES		((SELECT MAX(Concepts.ID)+1 FROM Concepts),1,'Saldo Inicial Cartera','+',0)

			INSERT INTO [dbo].[ConceptsOfSubProducts]([SubProductID],[ConceptID])
			VALUES		((SELECT IDENT_CURRENT ('SubProducts')),(SELECT MAX(Concepts.ID) FROM Concepts))
		END
		--FIN NO TIENE SUBPRODUCTO 'Saldo Inicial Cartera'
		DECLARE @intDestID int
		SELECT @intDestID=isnull(id,0) from Destinations where [Name]='Nacional'
		DECLARE @intSalesTypeID int
		SELECT @intSalesTypeID = isnull(id,0) from SalesType where [Name]='Corporativo'
		INSERT INTO [dbo].[File]([CreationDate],[PNR],[AgencyBranchId],[UserCode],[CustomerId],[FileStateId],[CoinIATACode],[IATACode],[DestinationID]
								,[EmpAgentId],[EmpSalesmanId],[Observation],[SalesTypeId],[ServiceOrder])
		VALUES ((SELECT GETDATE()),'',@AgencyBranchID,'CargueAuto',@CustomerId,2,@strCoinIATAcode,'',@intDestID,@intEmpAgentIdCustomer,@intEmpSalesmanIdCustomer,'',@intSalesTypeID,'')
				
		INSERT INTO [dbo].[FileDetails]([SubProductId],[FareWithTaxes],[Fare],[AmadeusValidationValue],[FileId],[TMR],[PaxFirstName],[PaxLastName]
					,[PaxType],[CEmyId],[CReasonCodeId],[CCostCenterId],[ProductStateId],[DestinationID],[SupplierId],[ReferenceValue],[ReferenceDate]
					,[PAYMENTMODIFIED],[ForeignFare],[TourCode],[AgyCommission],[AgyCommissionVal],[TktCommission],[TktCommissionVal],[VenCommission]
					,[VenCommissionVal],[AgyPrestacion],[AgyPrestacionVal],[AgyRemuneracion],[AgyRemuneracionVal])
		VALUES		((SELECT ID FROM SubProducts WHERE [Description] LIKE 'Saldo%' AND [Description] LIKE '%Inicial%' AND [Description] LIKE '%Cartera')
					,@decValor,@decValor,1,(SELECT IDENT_CURRENT ('File')),@decTMR,@CustomerFirstName,@CustomerLastName,'',NULL,NULL,NULL,1,@intDestID,@SupplierId,0,
					NULL,0,0,'',0,0,0,0,0,0,0,0,0,0)
					
		INSERT INTO [dbo].[Invoice]([InvoiceNumber],[ThirdPartyId],[InvoiceDate],[ExpirationDate],[CoinIATACode],[Observation],[EmpSalesmanId]
					,[EmpAgentId],[TravelAgyBranchId],[DocStateId],[ThirdPartyTypeId],[SalesTypeId],[Summarized],[ServiceOrder])
		VALUES		(@Numero,@ThirdPartyID,@dateFecha,@dateFechaFacturaVencimiento,@strCoinIATAcode,'',@intEmpSalesmanIdCustomer,@intEmpAgentIdCustomer,
					@Sucursal,1,1,1,0,'')
					
		INSERT INTO [dbo].[Payments]([FileDetailId],[PaymentMethodId],[Value],[PaymentCardId],[VoucherNumber],[Authorization])
		VALUES		((SELECT IDENT_CURRENT ('FileDetails')),4,@decValor,NULL,NULL,NULL)
				
		INSERT INTO [dbo].[Balance]([Id],[InvoiceId],[ThirdPartyId],[BalanceValue],[CoinIATACode],[InvoiceDate],[ExpirationDate],[InvoiceNumber]
					,[InvoiceValue],[TravelAgyBranchId],[CommissionStateID],[CommssionDate],[ThirdPartyTypeId],[CommissionStateAgentID],[CommissionAgentDate])
		VALUES		((SELECT ISNULL(MAX(BALANCE.ID),0)+1 FROM BALANCE),(SELECT IDENT_CURRENT ('Invoice')),@ThirdPartyID,@decValor,@strCoinIATAcode,
					@dateFecha,@dateFechaFacturaVencimiento,@Numero,@decValor,@Sucursal,1,NULL,1,1,NULL)
					
		INSERT INTO [dbo].[Movement]([InvoiceNumber],[AccountingDocumentId],[Value],[DateMovement],[DocumentNumber],[CoinIATACode],[TravelAgyBranchId]
					,[InvoiceId],[Operator],[Commission],[CommissionDate],[DocumentId])
		VALUES		(@Numero,1,@decValor,@dateFecha,@Numero,@strCoinIATAcode,@Sucursal,(SELECT IDENT_CURRENT ('Invoice')),
					'+',0,NULL,(SELECT IDENT_CURRENT ('Invoice')))
					
		SELECT 'OK'	

		END TRY
		BEGIN CATCH						
			SET @ERROR_MESSAGE = ERROR_MESSAGE()
			SELECT 'Error: SE PRESENTO UN ERROR EN LA INSERCION DEL REGISTRO CON NUMERO DE FACTURA '+ @Numero +' POR FAVOR VALIDE LA HOJA ''CARTERA'' E INTENTELO DE NUEVO - ERROR DESCRIPCION: '+ @ERROR_MESSAGE
			RETURN
		END CATCH
	END

	IF @intSaldoToInsert = 3 --DEPOSITOS
	BEGIN
		BEGIN TRY			
			IF NOT EXISTS (SELECT ID FROM Concepts WHERE [Description] LIKE 'Saldo%' AND [Description] LIKE '%Inicial%' AND [Description] LIKE '%Dep%')
			BEGIN
				INSERT INTO [dbo].[Concepts]([ID],[AccountDocumentID],[Description],[Sign],[ToEliminate])
				VALUES		((SELECT MAX(Concepts.ID)+1 FROM Concepts),3,'Saldo Inicial de Depositos','+',0)
			END

			INSERT INTO [dbo].[DebitCreditNote]([AccDocumentID],[Value],[NoteDate],[DocStateId],[NoteNumber],[TravelAgyBranchId],[CustomerId],[Coin],[OBSERVATION],[TRM],[ViewInReport])
			VALUES		(3,@decValor,@dateFecha,1,@Numero,@Sucursal,@CustomerId,@strCoinIATAcode,'',@decTMR,0)

			INSERT INTO [dbo].[DebitCreditNoteDetail]([DebitCreditNoteID],[Value],[NoteCauseID],[InvoiceDetailId],[ConceptId],[SettlementId],[ThirdPartyId],[ValuePenality]
						,[AgyCommission],[AgyCommissionVal],[TktCommission],[TktCommissionVal],[VenCommission],[VenCommissionVal],[ValueDescuentos],[SubproductId]
						,[Base],[AgyPrestacion],[AgyPrestacionVal],[AgyRemuneracion],[AgyRemuneracionVal])
			VALUES		((SELECT IDENT_CURRENT ('DebitCreditNote')),@decValor,4,NULL,
						(SELECT ID FROM Concepts WHERE [Description] LIKE 'Saldo%' AND [Description] LIKE '%Inicial%' AND [Description] LIKE '%Dep%'),
						0,NULL,0,0,0,0,0,0,0,0,NULL,0,0,0,0,0)

			INSERT INTO [dbo].[ThirdPartyDeposits]([Date],[ThirdPartyID],[Amount],[Saldo],[DocumentTypeID],[CoinIATACode],[DocumentNumber],[TravelAgencyBranchID],[DocumentStateID])
			VALUES		(@dateFecha,(SELECT ThirdPartyId FROM Customer WHERE ID=@CustomerId),@decValor,@decValor,3,@strCoinIATAcode,@Numero,@Sucursal,1)

			INSERT INTO [dbo].[ThirdPartyDepositsMovement]([ThirdPartyDepositID],[Value],[AfectedDocumentNumber],[Date],[Sign],[Observation],[stateid])
			VALUES		((SELECT IDENT_CURRENT ('ThirdPartyDeposits')),@decValor,@Numero,@dateFecha,'+','',NULL)	
			
			SELECT 'OK'	
				
		END TRY
		BEGIN CATCH
			SET @ERROR_MESSAGE = ERROR_MESSAGE()
			SELECT 'Error: SE PRESENTO UN ERROR EN LA INSERCION DEL REGISTRO CON NUMERO DE DEPOSITO '+ @Numero +' POR FAVOR VALIDE LA HOJA ''DEPOSITOS'' E INTENTELO DE NUEVO - ERROR DESCRIPCION: '+ @ERROR_MESSAGE
			RETURN
		END CATCH
	END
END