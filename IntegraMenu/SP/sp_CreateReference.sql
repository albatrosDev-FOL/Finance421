CREATE PROCEDURE [dbo].[sp_CreateReference] (@intRandom INT,		-- tiene identificados del exp
									@datFecha DATETIME,
									@strPNR VARCHAR(10),
									@strNIT VARCHAR(50),
									@strCoinIATACode VARCHAR(3),
									@intError INT OUTPUT ) AS
DECLARE @intId INT
DECLARE @intIdR INT
DECLARE @intIdFD INT
DECLARE @intBranch INT
DECLARE @intAgencia INT
DECLARE @intCustomer INT
DECLARE @cantRegis INT
DECLARE @contador INT
DECLARE @codigo VARCHAR(50)
DECLARE @proveedor VARCHAR(3)
DECLARE @intProveedor INT
DECLARE @intTipoProd INT
DECLARE @decComi DECIMAL(18, 4)
DECLARE @decComiPro DECIMAL(18, 4)
DECLARE @IssuerBankID INT
DECLARE @CardTypeID INT
DECLARE @CardClassID INT
DECLARE @bitBSPNac BIT
DECLARE @bitBSPInt BIT
DECLARE @intPromocion INT
DECLARE @intReferencia INT
DECLARE @intTercero INT
DECLARE @intIdA INT
DECLARE @strPromocion VARCHAR(4)
DECLARE @intVendedor INT
DECLARE @intTiqueteador INT

CREATE TABLE #temp_error (numero INT, sError VARCHAR(50))
CREATE TABLE #temp_NF (AgencyId INT, FileDetailIdAgency INT, FileDetailIdConsolidated INT)

-- toda la informaci�n ingresa a la oficina principal
SELECT @intBranch = Id, @intAgencia = AgencyID
FROM TravelAgencyBranches WHERE IsPrincipal = 1

IF @@ROWCOUNT = 0
	INSERT INTO #temp_error VALUES (1, 'no existe oficina principal')
	--SET @intError = 1	-- no existe oficina principal

-- viaja el NIT de la agencia que debe estar creado como cliente en la consolidadora
SELECT @intCustomer = Customer.Id, @intTercero = Customer.ThirdPartyId 
FROM Customer INNER JOIN ThirdParties ON
	ThirdParties.Id = Customer.ThirdPartyId
WHERE ThirdParties.DocumentNumber = @strNIT


IF @@ROWCOUNT = 0
	INSERT INTO #temp_error VALUES (2, 'no existe la agencia como cliente')
	--SET @intError = 2	-- no existe la agencia como cliente
BEGIN TRANSACTION 
	
	SELECT @intId = MAX(Id) + 1 FROM [File]

	IF @intId IS NULL
		SET @intId = 1

	INSERT INTO [File] (Id, CreationDate, PNR, AgencyBranchId, UserCode, CustomerId, 
		FileStateId, CoinIATACode, IATACode) 
	VALUES (@intId, @datFecha, @strPNR, @intBranch, '', @intCustomer, 3,	--remision
		@strCoinIATACode, '')

	--SET @intId = @@IDENTITY
	IF @@ERROR > 0
		INSERT INTO #temp_error VALUES (3, 'error al guardar file')
		--SET @intError = 3	-- error al guardar file

	UPDATE AccountingDocumentNumber SET @intReferencia = DocumentNumber = DocumentNumber + 1
	WHERE TravelAgencyBranchID = @intBranch AND AccountingDocumentID = 9
	
			
	SELECT TOP 1 @intVendedor = Id
	FROM Employee WHERE EmployeeTypeId = 1 ORDER BY Id
	
	SELECT TOP 1 @intTiqueteador = Id
	FROM Employee WHERE EmployeeTypeId = 2 ORDER BY Id
		
	SELECT @intIdR = MAX(Id) + 1 FROM Reference
	IF @intIdR IS NULL
		SET @intIdR = 1
	
	INSERT INTO Reference (ID, ReferenceNumber, ThirdPartyId, ReferenceDate,
		ExpirationDate, CoinIATACode, Observation, EmpSalesmanId,
		EmpAgentId, TravelAgyBranchId, DocStateId, ThirdPartyTypeId,
		SalesTypeId)
	VALUES (@intIdR,  CAST(@intReferencia AS VARCHAR(10)), @intTercero, @datFecha,
		@datFecha, @strCoinIATACode, 'Generado autom�ticamente',
		ISNULL(@intVendedor, 0), ISNULL(@intTiqueteador, 0), @intBranch,
		1, 1, 1	)	 

	--SET @intIdR = @@IDENTITY
	IF @@ERROR > 0
		INSERT INTO #temp_error VALUES (14, 'error al guardar Reference')
		--SET @intError = 14	-- error al guardar Reference
		
	SELECT IDENTITY(int, 1,1) AS ID_Num, NFileDetails.*
	INTO #temp_f
	FROM NFileDetails WHERE random = @intRandom
	ORDER BY codigo

	SELECT @cantRegis = @@rowcount
	SELECT @contador = 1

	
	WHILE @contador <= @cantRegis
	
	BEGIN
		
		SELECT @codigo = codigo, @proveedor = Supplier, @intIdA = IdA,
			@intTipoProd = CASE WHEN SubProductId = 1 THEN 6 ELSE 10 END 
		FROM #temp_f WHERE ID_Num = @contador
		
		-- buscamos el id del proveedor
		SELECT @intProveedor = Id, 
			@bitBSPNac = ReportsNationalTicketsToBSP,
			@bitBSPInt = ReportsInternationalTicketsToBSP
		FROM Supplier WHERE AmadeusIataCode = @proveedor
		
		IF @@ROWCOUNT = 0
			BEGIN
			INSERT INTO #temp_error VALUES (4, 'no existe el proveedor')
			--SET @intError = 4	-- no existe el proveedor
			BREAK
			END
		
		-- ver si hay promocion
		SELECT @strPromocion = StockSpecialId
		FROM NTicket WHERE codigo = @codigo
		
		-- la promocion debe existir con los 4 primero digitos como codigo
		SELECT @intPromocion =  Id, @decComiPro = PorComision 
		FROM StockSpecial WHERE LEFT(StockSpecial.Name, 4) = @strPromocion
		
		IF @intPromocion IS NULL
			BEGIN
			SET @intPromocion = 0
			SET @decComiPro = 0
			END
		
		-- comision de tkt	FALTA MIRAR PARA PROMOCIONES 
		SELECT @decComi = SubProducts.ComissionPercentage
		FROM SubProducts INNER JOIN Products ON
			SubProducts.ProductID = Products.ID 
		INNER JOIN ProductByTravelAgencyBranch ON
			Products.ID = ProductByTravelAgencyBranch.ProductID 
		INNER JOIN SubProductSuppliers ON
			SubProducts.Id = SubProductSuppliers.SubProductID
		WHERE Products.ProductTypeID = @intTipoProd AND
			ProductByTravelAgencyBranch.TravelAgencyBranchID = @intBranch AND
			SubProductSuppliers.SupplierID = @intProveedor
		
		IF @@ROWCOUNT = 0
			BEGIN
			INSERT INTO #temp_error VALUES (5, 'no existe el subproducto comision')
			--SET @intError = 5	-- no existe el subproducto comision
			BREAK
			END
		
		IF @decComiPro > 0 
			SET @decComi = @decComiPro
				
		-- en subproductid viaja 1 nac o 7 internac (quemar en consolidadora???) 
		INSERT FileDetails (SubProductId, FareWithTaxes, Fare, AmadeusValidationValue,
			FileId, TMR, PaxFirstName, PaxLastName, PaxType, CEmyId, CReasonCodeId,
			CCostCenterId, ProductStateId, DestinationID, SupplierId, ReferenceValue,
			ReferenceDate, PAYMENTMODIFIED, ForeignFare, TourCode, AgyCommission,
			AgyCommissionVal, TktCommission, TktCommissionVal, VenCommission,
			VenCommissionVal)
		SELECT SubProductId,	-- ver si tengo que convertir a algo
			FareWithTaxes, Fare, codigo, @intId, TMR, PaxFirstName, PaxLastName,
			PaxType, NULL, NULL, NULL, 2,	-- ProductStateId por facturar
			NULL, @intProveedor, 0, @datFecha, 0, ForeignFare, '',
			@decComi, (Fare * @decComi / 100),
			0, 0, 0, 0
		FROM #temp_f WHERE ID_Num = @contador

		/*Cambio de @@Identity To SCOPE_IDENTITY() 2013Ago28 JPDS*/
		--SET @intIdFD = @@IDENTITY
		SET @intIdFD = SCOPE_IDENTITY()
		
		IF @@ERROR > 0
			BEGIN
			INSERT INTO #temp_error VALUES (6, 'error al guardar filedetails')
			--SET @intError = 6	-- error al guardar filedetails
			BREAK
			END
			
		DELETE FROM NFileDetails WHERE codigo = @codigo


		INSERT INTO ReferenceDetail (ReferenceId, FileDetailId) 
		VALUES (@intIdR, @intIdFD)

		IF @@ERROR > 0
			BEGIN
			SET @intError = 15	-- error al guardar ReferenceDetail
			BREAK
			END
	
		INSERT INTO #temp_NF VALUES (@intCustomer, @intIdA, @intIdFD)
	
		--  los codigos de impuestos tienen que ser unicos y existir en todas las 
		--  agencias
		INSERT FileTaxes (TaxId, Value, FileDetailsId, Base)
		SELECT Taxes.Id, NFileTaxes.Value, @intIdFD, NFileTaxes.Base
		FROM NFileTaxes INNER JOIN Taxes ON
			Taxes.AmadeusCode = NFileTaxes.TaxCode
		WHERE NFileTaxes.codigo = @codigo	
		
		IF @@ERROR > 0
			BEGIN
			INSERT INTO #temp_error VALUES (7, 'error al guardar filetaxes')
			--SET @intError = 7	-- error al guardar filetaxes
			BREAK
			END
			
		DELETE FROM NFileTaxes WHERE codigo = @codigo
		
		INSERT INTO Stock (SupplierId, SerieNumber, TicketNumber,
			UseSupplierId, UseDate, ProductStateId, StockTypeID,
			TravelAgencyID, AgentID, AgencyBranchId, InvoiceNumber,
			TicketTypeID, 
			StockSpecialId, 
			SubProductID) 
		SELECT CASE WHEN @bitBSPNac = 1 AND @intTipoProd = 6 THEN 10
			WHEN @bitBSPInt = 1 AND @intTipoProd = 10 THEN 10
			ELSE @intProveedor END, 
			SerieNumber, TicketNumber, @intProveedor,
			@datFecha, 2, CASE WHEN @intTipoProd = 6 THEN 1 ELSE 2 END,
			@intAgencia, 0, @intBranch, CAST(@intReferencia AS VARCHAR(10)),
			CASE WHEN @intTipoProd = 6 THEN 1 ELSE 2 END,
			@intPromocion,
			CASE WHEN @intTipoProd = 6 THEN 1 ELSE 7 END
		FROM NTicket WHERE codigo = @codigo	
			
		
		SELECT IDENTITY(int, 1,1) AS ID_Num, @intIdFD AS FileDetailId,
			@intProveedor AS SupplierId, SerieNumber, TicketNumber, 
			IsConjunted, IsChecked, IsElectronic, 
			@intPromocion AS StockSpecialId, IATACode
		INTO #temp_tick
		FROM NTicket WHERE codigo = @codigo	
		
		INSERT Ticket (Id, FileDetailId, SupplierId, SerieNumber, TicketNumber,
			IsConjunted, IsChecked, IsElectronic, StockSpecialId,
			IATACode) 
		SELECT (SELECT ISNULL(MAX(Id), 1) FROM Ticket) + ID_Num,
			FileDetailId, SupplierId, SerieNumber, TicketNumber, 
			IsConjunted, IsChecked, IsElectronic, 
			StockSpecialId, IATACode
		FROM #temp_tick
		
		IF @@ERROR > 0
			BEGIN
			INSERT INTO #temp_error VALUES (8, 'error al guardar ticket')
			--SET @intError = 8	-- error al guardar ticket
			BREAK
			END	
		
		DROP TABLE #temp_tick
		
		DELETE FROM NTicket WHERE codigo = @codigo
		
		
		INSERT CheckedTicket (FileDetailId, TicketNumber, TicketValue,
			couponnumber) 
		SELECT @intIdFD, TicketNumber, TicketValue, couponnumber
		FROM NCheckedTicket WHERE codigo = @codigo	
	
		IF @@ERROR > 0
			BEGIN
			INSERT INTO #temp_error VALUES (9, 'error al guardar chequedticket')
			--SET @intError = 9	-- error al guardar chequedticket
			BREAK
			END
				
		DELETE FROM NCheckedTicket WHERE codigo = @codigo

			
		SELECT IDENTITY(int, 1,1) AS ID_Num, 
			AirClasses.Id, NItinerary.DepartureDate, NItinerary.ArrivalDate, 
			NItinerary.FlightNumber, @intIdFD AS fd,  
			NItinerary.DepartureAirportIATACode, NItinerary.ArrivalAirportIATACode, 
			NItinerary.Refund
		INTO #temp_i
		FROM NItinerary INNER JOIN AirClasses ON
			AirClasses.Name = NItinerary.AirClass
		WHERE NItinerary.codigo = @codigo
		
		-- las clases en AirClasses deben existir en las agencias y ser unicas
		INSERT Itinerary (Id, AirClassId, DepartureDate, ArrivalDate, FlightNumber, 
			FiledetailId, DepartureAirportIATACode, ArrivalAirportIATACode, Refund) 
		SELECT (SELECT ISNULL(MAX(Id), 1) FROM Itinerary) + ID_Num, 
			Id, DepartureDate, ArrivalDate, FlightNumber, fd,  
			DepartureAirportIATACode, ArrivalAirportIATACode, Refund
		FROM #temp_i 
		
		IF @@ERROR > 0
			BEGIN
			INSERT INTO #temp_error VALUES (10, 'error al guardar Itinerary')
			--SET @intError = 10	-- error al guardar Itinerary
			BREAK
			END
		
		DELETE FROM NItinerary WHERE codigo = @codigo
		DROP TABLE #temp_i
				
		-- para crear las tarjetas debe al menos existir una en la tabla PaymentCards
		SELECT TOP 1 @IssuerBankID = IssuerBankID, @CardTypeID = CardTypeID, 
			@CardClassID = CardClassID
		FROM PaymentCards
		ORDER BY Id
		
		IF @@ROWCOUNT = 0
			BEGIN
			INSERT INTO #temp_error VALUES (11, 'no existe ninguna tarjeta')
			--SET @intError = 11	-- no existe ninguna tarjeta
			BREAK
			END
		
		-- HACER DISTINCT PARA NPayments.PaymentCard
		INSERT PaymentCards (CustomerID, OwnerName, IssuerBankID,
			Number, CardTypeID, CardClassID, IssueDate, ExpirationDate
			)
		SELECT DISTINCT @intCustomer, '', @IssuerBankID, NPayments.PaymentCard,
			@CardTypeID, @CardClassID, @datFecha, @datFecha 
		FROM NPayments LEFT JOIN PaymentCards ON
			NPayments.PaymentCard = PaymentCards.Number
		WHERE PaymentCards.Id IS NULL 
		
		
		IF @@ERROR > 0
			BEGIN
			INSERT INTO #temp_error VALUES (12, 'error al guardar PaymentCards')
			--SET @intError = 12	-- error al guardar PaymentCards
			BREAK
			END
		
		-- los codigos de metodos de pago deben existir en las agencias y ser unicos
		-- los numeros de tarjetas deben ser unicos
		INSERT Payments (FileDetailId, PaymentMethodId, Value, PaymentCardId,
			VoucherNumber, [Authorization])
		SELECT @intIdFD, PaymentMethod.Id, NPayments.Value, PaymentCards.Id,
			NPayments.VoucherNumber, NPayments.[Authorization]
		FROM NPayments INNER JOIN PaymentMethod ON
			PaymentMethod.Code = NPayments.Payment
		INNER JOIN PaymentCards ON
			PaymentCards.Number = NPayments.PaymentCard
		WHERE NPayments.codigo = @codigo	
		
		SELECT @intError = @intError + @@ERROR	
		
		IF @@ERROR > 0
			BEGIN
			INSERT INTO #temp_error VALUES (13, 'error al guardar Payments')
			--SET @intError = 13	-- error al guardar Payments
			BREAK
			END
		
		DELETE FROM NPayments WHERE codigo = @codigo
		
		SELECT @contador = @contador + 1
	
	END
	
	INSERT FileDetailsSend
	SELECT * FROM #temp_NF
	

IF (SELECT COUNT(*) FROM #temp_error)  > 0

	BEGIN
	
		ROLLBACK TRAN
		
		SELECT IDENTITY(int, 1,1) AS ID_Num, codigo
		INTO #temp_ff
		FROM NFileDetails WHERE random = @intRandom
		
		SET @cantRegis = @@ROWCOUNT
		
		DELETE FROM NFileDetails WHERE random = @intRandom
		SET @contador = 1

		WHILE @contador <= @cantRegis
		BEGIN
			SELECT @codigo = codigo 
			FROM #temp_ff WHERE ID_Num = @contador
				
			DELETE FROM NFileTaxes WHERE codigo = @codigo
			DELETE FROM NTicket WHERE codigo = @codigo
			DELETE FROM NCheckedTicket WHERE codigo = @codigo
			DELETE FROM NItinerary WHERE codigo = @codigo
			DELETE FROM NPayments WHERE codigo = @codigo
	
			SELECT @contador = @contador + 1
		END
		
		DELETE FROM #temp_NF
		SELECT FileDetailIdAgency, FileDetailIdConsolidated
		FROM #temp_NF
			
		SELECT 0 AS cicloId, 0 AS cicloTipo, numero AS errorN, sError AS errorMensaje
		FROM #temp_error
		
	END
	
ELSE	
	BEGIN
	
		COMMIT TRANSACTION	
		SELECT FileDetailIdAgency, FileDetailIdConsolidated
		FROM #temp_NF
		SELECT 0 AS cicloId, 0 AS cicloTipo, numero AS errorN, sError AS errorMensaje
		FROM #temp_error
		
				
	END

	EXEC SP_UpdateTCNumber 