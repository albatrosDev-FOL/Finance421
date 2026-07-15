USE BackOffice

IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_InsInitial]') AND type in (N'P', N'PC'))
DROP PROCEDURE [dbo].[sp_InsInitial]
GO


CREATE PROCEDURE [dbo].[sp_InsInitial] (@txtNombre VARCHAR(200), 
										@txtNIT VARCHAR(200),
										@txtDireccion VARCHAR(200),
										@txtTelefono VARCHAR(200),
										@txtMovil VARCHAR(200),
										@txtMail VARCHAR(200),
										@txtPostal VARCHAR(200),
										@txtWeb VARCHAR(200),
										@cboCiudad VARCHAR(200),
										@txtIATA VARCHAR(200),
										@txtOfficeID VARCHAR(200),
										@intError INT OUTPUT) AS

BEGIN

	DECLARE @reg INT, @reg1 INT, @reg2 INT, @reg3 INT 
	SET @intError = 0

	BEGIN TRANSACTION

	UPDATE Autenticacion..Aut_TravelAgency SET Name = @txtNombre
	SELECT @intError = @intError + @@ERROR
	
	UPDATE Autenticacion..Aut_TABranches SET Name = @txtNombre, IATACode = @txtIATA
	SELECT @intError = @intError + @@ERROR

	UPDATE Companies SET Name = @txtNombre, Nit = @txtNIT  
	SELECT @intError = @intError + @@ERROR
		
	UPDATE TravelAgencies SET Name = @txtNombre, [Address] = @txtDireccion, Phone = @txtTelefono, Mobile = @txtMovil,
		Email = @txtMail, POBox = @txtPostal, webPage = @txtWeb
	SELECT @intError = @intError + @@ERROR
	
	UPDATE TravelAgencyBranches SET Name = @txtNombre, [Address] = @txtDireccion, Phone = @txtTelefono, Mobile = @txtMovil,
		Email = @txtMail, POBox = @txtPostal, webPage = @txtWeb, CityIataCode = @cboCiudad, IataCode = @txtIATA, AmadeusOfficeID = @txtOfficeID
	SELECT @intError = @intError + @@ERROR
	
	INSERT INTO ThirdParties (FirstName, LastName, DocumentTypeID, DocumentNumber, CityIataCode, PhoneNumber, FaxNumber,
		[Address], MobilePhoneNumber, Email, POBox, TaxPayerTypeID, CodeDANE, CountryID, ActividadEconomica, Naturaleza)
     VALUES (@txtNombre, '', 4, @txtNIT, @cboCiudad, @txtTelefono, '', @txtDireccion, @txtMovil, @txtMail, @txtPostal, 4,
		'11001', 35, 1, 'Jurídica')  
	SET @reg = SCOPE_IDENTITY()
	SELECT @intError = @intError + @@ERROR           
    
    INSERT INTO Supplier (ThirdPartyID, TicketStock, VaucherStock, ReportsInternationalTicketsToBSP, ReportsNationalTicketsToBSP,
		VauchersInToReport, AmadeusIataCode, Acronym)
    VALUES (@reg, 0, 0, 0, 0, 0, 'W07', 'W7')
    SET @reg1 = SCOPE_IDENTITY() 
    SELECT @intError = @intError + @@ERROR 
    
    ------
    INSERT TravelAgencyBranch_Suppliers (TravelAgencyBranchId, SupplierID)
    SELECT Id, @reg1 FROM TravelAgencyBranches
    SELECT @intError = @intError + @@ERROR
    ------
    
    UPDATE AppParameterByTravelAgencyBranch SET NumericValue = @reg1
	WHERE ParameterId = 14 OR ParameterId = 15  
	SELECT @intError = @intError + @@ERROR
	
	INSERT INTO Employee (ThirdPartyID, FirstCommisionDays,SecondCommisionDays, ReduceCommisionPercentage, EmployeeTypeId, isActive)
    VALUES (@reg, 0, 0, 0, 1, 1) 
    SET @reg2 = SCOPE_IDENTITY()
    SELECT @intError = @intError + @@ERROR
          
    INSERT INTO Employee (ThirdPartyID, FirstCommisionDays,SecondCommisionDays, ReduceCommisionPercentage, EmployeeTypeId, isActive)
    VALUES (@reg, 0, 0, 0, 2, 1)        
	SET @reg3 = SCOPE_IDENTITY()
	SELECT @intError = @intError + @@ERROR

	--
	INSERT TravelAgencyBranch_Employees (TravelAgencyBranchId, EmployeeID)
    SELECT Id, @reg2 FROM TravelAgencyBranches
    SELECT @intError = @intError + @@ERROR
    
    INSERT TravelAgencyBranch_Employees (TravelAgencyBranchId, EmployeeID)
    SELECT Id, @reg3 FROM TravelAgencyBranches
	SELECT @intError = @intError + @@ERROR
	
	IF @intError > 0
		ROLLBACK TRAN
	ELSE
		COMMIT TRANSACTION
	
	
	
		
END

GO
























