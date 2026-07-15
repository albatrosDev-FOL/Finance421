CREATE PROC GeneraFacturaOnline
(
	@MachineName VARCHAR(100),
	@FileId INT,
	@insStock BIT,
	@TipoDoc VARCHAR(15),
	@NumDoc VARCHAR(15),
	@BalanceValue Decimal(18,2),
	@SerieNumber VARCHAR(5) = NULL, --Solo es obligatoria para Insertar stock
	@TicketNumber VARCHAR(15) = NULL,--Solo es obligatoria para Insertar stock
	@UseSupplierId INT = NULL,--Solo es obligatoria para Insertar stock
	@ProductStateId INT = NULL,--Solo es obligatoria para Insertar stock
	@StockTypeId INT = NULL,--Solo es obligatoria para Insertar stock
	@OS VARCHAR(20) = NULL, --Solo es obligatoria para clientes corporativos
	@RESPONSE VARCHAR(1000) OUTPUT
)
AS
BEGIN
	BEGIN TRY
		BEGIN TRAN
		DECLARE @InvoiceNumber VARCHAR(10)
		DECLARE @ThirdPartyID INT = (SELECT ID FROM ThirdParties WHERE DocumentNumber = @NumDoc AND DocumentTypeID = (SELECT ID FROM IdentificationDocuments WHERE Name = @TipoDoc))
		DECLARE @AgentID INT
		DECLARE @SalesmanID INT
		DECLARE @bspSupplierID INT = (SELECT ID FROM Supplier WHERE ThirdPartyID = (SELECT ID FROM ThirdParties WHERE FirstName = 'BSP'))
		DECLARE @ExpirationDate DATE 
		DECLARE @TravelAgenBranchID INT 		 
		DECLARE @SalesTypeId INT 	
		DECLARE @InvoiceID INT
		DECLARE @BalanceID INT
		DECLARE @InvoiceDate DATETIME
		DECLARE @SECONDTAB INT  

		SELECT TOP(1) @TravelAgenBranchID=TravelAgencyBranchId, @SalesTypeId=SalesType  FROM ParametersOnline

		IF (SELECT [Manual] FROM AccountingDocumentNumber WHERE TravelAgencyBranchID = @TravelAgenBranchID AND AccountingDocumentID = 1) = 1 --Manual
		BEGIN
			SET @RESPONSE = 'FM' --Facturacion Manual
			RETURN
		END 
		ELSE
		BEGIN			
			SELECT @SalesmanID = SalesManID, @AgentID = AgentID FROM Customer WHERE ThirdPartyId = @ThirdPartyID
			SET @InvoiceDate = (SELECT GETDATE())
			SET @ExpirationDate= DATEADD(DAY,ISNULL((SELECT CreditDays FROM Customer WHERE ThirdPartyId = @ThirdPartyID),0),GETDATE())

			SELECT	@SECONDTAB = ReftravelAgencyBranchId  
			FROM	RefAccountingDocumentNumber  
			WHERE	travelAgencyBranchId = @TravelAgenBranchID AND AccountingDocumentId=1  	  
	  
			SELECT	@InvoiceNumber=DocumentNumber+1 
			FROM	accountingDocumentNumber with (xlock, rowlock)  
			WHERE	AccountingDocumentID=1 and TravelAgencyBranchId=@SECONDTAB	
			
			IF EXISTS (SELECT InvoiceNumber FROM Invoice WHERE InvoiceNumber = @InvoiceNumber AND TravelAgyBranchID=@SECONDTAB and ThirdPartyTypeId = 1)
			BEGIN
				SET @RESPONSE = 'FNC' --Factura No Creada, debe modificar el consecutivo
				RETURN
			END
			ELSE
			BEGIN
				UPDATE accountingDocumentNumber    
				SET DocumentNumber=@InvoiceNumber  
				WHERE AccountingDocumentID=1 AND TravelAgencyBranchId=@SECONDTAB  				
			END

		
			INSERT INTO [dbo].[Invoice]([InvoiceNumber],[ThirdPartyId],[InvoiceDate],[ExpirationDate],[CoinIATACode],[Observation],[EmpSalesmanId],[EmpAgentId]
						,[TravelAgyBranchId],[DocStateId],[ThirdPartyTypeId],[SalesTypeId],[Summarized],[ServiceOrder])
			VALUES		(@InvoiceNumber,@ThirdPartyID,@InvoiceDate,@ExpirationDate,'COP',NULL,@SalesmanID,@AgentID,@TravelAgenBranchID,1,1,@SalesTypeId,0,@OS)
			SET @InvoiceID = SCOPE_IDENTITY()

			EXEC SP_INS_COUNT_MOV_FROMINVOICE @InvoiceID

			INSERT INTO	InvoiceDetails
			SELECT @InvoiceID,Id,0 
			FROM [dbo].[FileDetails]
			WHERE FileId = @FileId
		
			IF @insStock = 1
			BEGIN
				INSERT INTO [dbo].[Stock]([SupplierId],[SerieNumber],[TicketNumber],[UseSupplierId],[UseDate],[ProductStateId],[StockTypeID],[TravelAgencyID],[AgentID]
							,[AgencyBranchId],[InvoiceNumber],[TicketTypeID],[StockSpecialId],[SubProductID])
				VALUES		(@bspSupplierID,@SerieNumber,@TicketNumber,@UseSupplierId,GETDATE(),@ProductStateId,@StockTypeId,@TravelAgenBranchID,@AgentID,
							 @TravelAgenBranchID,@InvoiceNumber,NULL,-1,NULL)
			END

			SET @BalanceID = (SELECT MAX(Id)+1 FROM Balance)
			INSERT INTO [dbo].[Balance]([Id],[InvoiceId],[ThirdPartyId],[BalanceValue],[CoinIATACode],[InvoiceDate],[ExpirationDate],[InvoiceNumber],[InvoiceValue]
						,[TravelAgyBranchId],[CommissionStateID],[CommssionDate],[ThirdPartyTypeId],[CommissionStateAgentID],[CommissionAgentDate])
			VALUES		(@BalanceID,@InvoiceID,@ThirdPartyID,@BalanceValue,'COP',@InvoiceDate,@ExpirationDate,@InvoiceNumber,@BalanceValue,@TravelAgenBranchID,1,NULL,1,1,NULL)

			INSERT INTO [dbo].[Movement]([InvoiceNumber],[AccountingDocumentId],[Value],[DateMovement],[DocumentNumber],[CoinIATACode],[TravelAgyBranchId],[InvoiceId]
						,[Operator],[Commission],[CommissionDate],[DocumentId])
			VALUES		(@InvoiceNumber,1,@BalanceValue,@InvoiceDate,@InvoiceNumber,'COP',@TravelAgenBranchID,@InvoiceID,'+',0,NULL,@InvoiceID)
						
			
			----------------------------	USECONTROL
			DECLARE @intCodeUser INT, @strMac VARCHAR(100)
	
			SELECT @intCodeUser = CodeUser
			FROM [Autenticacion].[dbo].Aut_User usu WHERE UPPER(usu.Login) = 'ROBOT_USER'
	
			SELECT @strMac = MAC
			FROM UserMAC WHERE UserId = @intCodeUser AND TravelAgyBranchId = @TravelAgenBranchID
	
			INSERT UserMACInvoice VALUES (@InvoiceID, @intCodeUser, ISNULL(@strMac, 'MAC No registrada'))
	
			---------------------------		FIN USECONTROL

			UPDATE [FILE]  
			SET FileStateId=2  
			WHERE  ID=@FileId  

			UPDATE FILEDETAILS  
			SET PRODUCTSTATEID=1  
			WHERE FILEID=@FileId  

			--Update Fadocumenttrace con el; id del documento factura y cambiar el tipo a factura con el dominio de la tabla fadocumenttype
			UPDATE	FADocumentTrace
			SET		DocumentID = @InvoiceID,
					TipoDocumentoID = 3
			WHERE	DocumentID = @FileId

			--Eliminar todos los posibles registros de la tabla File__FAIssueXDocument del fileid ese
			DELETE FROM File__FAIssueXDocument
			WHERE		FileID = @FileId		

			--en la tabla gdsfile update del campo fileid por invoiceid
			UPDATE	GDSFile
			SET		FileID = @InvoiceID
			WHERE	FileID = @FileId


			--agregar consulta en spP para traer facturas
			
			EXECUTE [dbo].[InsertAuditLog] @InvoiceNumber,3,@InvoiceDate,'ROBOT_USER'

			EXECUTE [dbo].[sp_EstacionSave] @InvoiceID,1,@MachineName

			SET @RESPONSE = 'OK'
			
			COMMIT TRAN
		END
	END TRY
	BEGIN CATCH
		ROLLBACK
		SET @RESPONSE = 'ERROR: '+ERROR_MESSAGE()
	END CATCH
END