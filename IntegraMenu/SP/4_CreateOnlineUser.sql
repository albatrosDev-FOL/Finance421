CREATE PROCEDURE [dbo].[CreateCustomerOnline]
(
	@Nombres VARCHAR(50),
	@Apellidos VARCHAR(50),
	@NumDoc VARCHAR(50),
	@TipoDoc VARCHAR(50),
	@Tel VARCHAR(50),
	@Dir VARCHAR(50),
	@Cel VARCHAR(50) = NULL,
	@Mail VARCHAR(50)
)
AS
BEGIN
	DECLARE @DocTypeID Int = 0
	SELECT @DocTypeID = ID FROM IdentificationDocuments WHERE Name = @TipoDoc
	
	IF @DocTypeID = NULL OR @DocTypeID = ''
	BEGIN
		SELECT 4 --TIPO DE DOCUMENTO NO VALIDO
		RETURN
	END

	IF (SELECT H_Customer FROM ParametersOnline) = 1
	BEGIN 
		DECLARE @CountryID Int
		DECLARE @EconomicActivitiID Int 
		DECLARE @SalesManID Int 
		DECLARE @AgentID Int 
		DECLARE @CustomerTypeID Int 
		DECLARE @ZoneID Int 
		DECLARE @CustGroupID Int 
		DECLARE @intThirdPartyIDInserted Int 

		SELECT TOP(1) @CountryID=CountryID,@EconomicActivitiID=EconomicActivitiID,@SalesManID=SalesManID,@AgentID=AgentID,
						@CustomerTypeID=CustomerTypeId,@ZoneID=ZoneId,@CustGroupID=CustomerGroupID 
		FROM		  CustomerOnlineParameters

		IF NOT EXISTS (SELECT ID FROM ThirdParties WHERE DocumentNumber = @NumDoc AND DocumentTypeID = @DocTypeID)
		BEGIN
			BEGIN TRY
				BEGIN TRAN

				IF NOT EXISTS (SELECT IATACode FROM Cities WHERE Name = 'Ventas Online')
				BEGIN
					INSERT INTO [dbo].[Cities]([IATACode],[Name],[CountryIATACode],[Percentaje],[Base])
					VALUES		('VON','Ventas Online','CO',NULL,NULL)
				END

				INSERT INTO [dbo].[ThirdParties]([FirstName],[LastName],[DocumentTypeID],[DocumentNumber],[CityIataCode],[PhoneNumber],[FaxNumber],[Address],[MobilePhoneNumber]
							,[Email],[POBox],[TaxPayerTypeID],[CodeDANE],[CountryID],[ActividadEconomica],[Naturaleza])
				VALUES		(@Nombres,@Apellidos,@DocTypeID,@NumDoc,'VON',@Tel,NULL,@Dir,@Cel,@Mail,NULL,4,NULL,@CountryID,
							@EconomicActivitiID,'Natural')

				SET @intThirdPartyIDInserted = (SELECT ID FROM ThirdParties WHERE DocumentNumber = @NumDoc AND DocumentTypeID = @DocTypeID)

				INSERT INTO ThirdParty_thirdPartyType ([ThirdpartyId],[ThirdpartyTypeId])
				VALUES		(@intThirdPartyIDInserted,1)

				INSERT INTO [dbo].[Customer]([ThirdPartyId],[HReasonCode],[HCostCenter],[HEmployees],[HOrderonwatch],[SalesManID],[AgentID],[FirstVigency],[SecondVigency]
							,[ThirdVigency],[EconomicActivitiID],[CreditQuota],[ConditionOfSale],[Nit],[CustomerTypeId],[CreditDays],[ZONEID],[Enabled],[TransactionFee]
							,[CustomerGroupID],[AddressOfCostCenter],[ValidateCup],[FechaCreacion],[DocumentToGenerate],[WasOnlineCreated])
				VALUES		(@intThirdPartyIDInserted,0,0,0,0,@SalesManID,@AgentID,0,0,0,@EconomicActivitiID,0,'Contado','0',@CustomerTypeID,0,@ZoneID,1,0,@CustGroupID,0,0,GETDATE(),3,1)
			
				--RELACIONA EL CLIENTE CREADO A TODAS LAS SUCURSALES EXISTENTES
				INSERT TravelAgencyBranch_Customers(TravelAgencyBranchId,CustomerId)
				SELECT TA.ID,C.ID FROM TravelAgencyBranches AS TA,Customer AS C WHERE C.ID = (SELECT ID FROM Customer WHERE ThirdPartyId = @intThirdPartyIDInserted)

				--INSERTA Aud_TransactionLog	
				IF NOT EXISTS (SELECT TransTypeCode FROM Aud_TransactionType WHERE [Description] = 'Creación de Cliente ONLINE')
				BEGIN
					INSERT INTO Aud_TransactionType([TransTypeCode],[Description],[ImageIndex])
					VALUES		(900,'Creación de Cliente ONLINE',3)
				END		

				INSERT INTO Aud_TransactionLog([DocumentValue],[TransTypeCode],[TransDate],[UserName])
				VALUES		('',900,GETDATE(),'Robot_User')

				COMMIT TRAN
				SELECT 1		
			END TRY
			BEGIN CATCH
				ROLLBACK
				SELECT 0
			END CATCH
		END
		ELSE
		BEGIN
			IF NOT EXISTS (SELECT ID FROM Customer WHERE ThirdPartyId = (SELECT ID FROM ThirdParties WHERE DocumentNumber = @NumDoc AND DocumentTypeID = @DocTypeID))
			BEGIN --YA EXISTE EL ThirdParty PUEDE SER UN PROVEEDOR O UN EMPLEADO, ASI QUE SOLO SE CREA A PARTIR DE LA TABLA CUSTOMER
				BEGIN TRY
					BEGIN TRAN
					SET @intThirdPartyIDInserted = (SELECT ID FROM ThirdParties WHERE DocumentNumber = @NumDoc AND DocumentTypeID = @DocTypeID)

					INSERT INTO ThirdParty_thirdPartyType ([ThirdpartyId],[ThirdpartyTypeId])
					VALUES		(@intThirdPartyIDInserted,1)

					INSERT INTO [dbo].[Customer]([ThirdPartyId],[HReasonCode],[HCostCenter],[HEmployees],[HOrderonwatch],[SalesManID],[AgentID],[FirstVigency],[SecondVigency]
								,[ThirdVigency],[EconomicActivitiID],[CreditQuota],[ConditionOfSale],[Nit],[CustomerTypeId],[CreditDays],[ZONEID],[Enabled],[TransactionFee]
								,[CustomerGroupID],[AddressOfCostCenter],[ValidateCup],[FechaCreacion],[DocumentToGenerate],[WasOnlineCreated])
					VALUES		(@intThirdPartyIDInserted,0,0,0,0,@SalesManID,@AgentID,0,0,0,@EconomicActivitiID,0,'Contado','0',@CustomerTypeID,0,@ZoneID,1,0,@CustGroupID,0,0,GETDATE(),3,1)
			
					--RELACIONA EL CLIENTE CREADO A TODAS LAS SUCURSALES EXISTENTES
					INSERT TravelAgencyBranch_Customers(TravelAgencyBranchId,CustomerId)
					SELECT TA.ID,C.ID FROM TravelAgencyBranches AS TA,Customer AS C WHERE C.ID = (SELECT ID FROM Customer WHERE ThirdPartyId = @intThirdPartyIDInserted)

					--INSERTA Aud_TransactionLog	
					IF NOT EXISTS (SELECT TransTypeCode FROM Aud_TransactionType WHERE [Description] = 'Creación de Cliente ONLINE')
					BEGIN
						INSERT INTO Aud_TransactionType([TransTypeCode],[Description],[ImageIndex])
						VALUES		(900,'Creación de Cliente ONLINE',3)
					END		

					INSERT INTO Aud_TransactionLog([DocumentValue],[TransTypeCode],[TransDate],[UserName])
					VALUES		('',900,GETDATE(),'Robot_User')

					COMMIT TRAN
					SELECT 1		
				END TRY
				BEGIN CATCH
					ROLLBACK
					SELECT 0
				END CATCH		
			END
			ELSE 
				SELECT 2
		END
	END
	ELSE
	BEGIN		
		SELECT 3 --NO TIENE HABILITADA LA OPCION DE CREACION DE CLIENTE ONLINE
	END
END
