CREATE PROCEDURE [dbo].[csp_bws_ins_payment]
								@FileDetailId INT,
								@PaymentMethodId INT, 
								@Value DECIMAL(18,4), 
								@PaymentCardId INT, 
								@VoucherNumber VARCHAR(15),
								@Authorization varchar(50) = '',
								@Number varchar(20) = null,
								@ClassCode varchar(4)= null,
								@ExpirationDate datetime = null
AS
DECLARE @PaymentClassId INT
DECLARE @CustomerId INT
DECLARE @CustomerName varchar(50)
SET @PaymentClassId = NULL
SET @CustomerId = NULL

if @PaymentCardId =0 set @PaymentCardId =null
if @PaymentMethodId=0 set @PaymentMethodId=null
if @VoucherNumber='' set @VoucherNumber=null

IF @ExpirationDate IS NULL SET @ExpirationDate = getdate()
-- validaci�n de datos de tarjeta
IF (@PaymentMethodId=1) 
BEGIN

	-- lectura del codigo del cliente
	SELECT @CustomerId = [File].CustomerId, 
		@CustomerName = Thirdparties.FirstName
	FROM Filedetails INNER JOIN [File]
		ON Filedetails.FileId = [File].Id
		INNER JOIN Customer
		ON Customer.Id = [File].CustomerId
		INNER JOIN Thirdparties
		ON Customer.Thirdpartyid = Thirdparties.Id
	WHERE Filedetails.Id = @FileDetailId

	IF (@PaymentCardId IS NULL)
	BEGIN
		SELECT @PaymentClassId = ID FROM PaymentCardClasses
		IF (@PaymentClassId IS NULL OR LEN(@Number)<4 )
		BEGIN
			RAISERROR ('Tajeta no puede ser creada por informaci�n insuficiente',16,1)
			RETURN
		END
		SELECT @PaymentCardId=Id FROM PaymentCards 
			WHERE RIGHT(Number,4) = RIGHT(@Number,4) AND CardClassId = @PaymentClassId 
			AND CardTypeId=2 AND CustomerId = @CustomerId

		IF (@PaymentCardId IS NULL)
		BEGIN
			INSERT INTO PaymentCards 
				(CustomerId, OwnerName, IssuerBankId, Number, CardTypeId, CardClassId, 
				IssueDate, ExpirationDate) VALUES 
				(@CustomerId, @CustomerName, NULL, @Number, 2, @PaymentClassId,
				getdate(), @ExpirationDate)
			
			/*Cambio de @@Identity To SCOPE_IDENTITY() 2013Ago28 JPDS*/
			--SET @PaymentCardId = @@IDENTITY
			SET @PaymentCardId = SCOPE_IDENTITY()
			
		END

	END
	
	IF (@PaymentCardId>0  AND NOT EXISTS (SELECT * FROM PaymentCards WHERE Id=@PaymentCardId AND CustomerId=@CustomerId))
	BEGIN
		RAISERROR ('Tajeta inv�lida',16,1)
		RETURN
	END
END
ELSE
	SET @PaymentCardId = NULL

IF @PaymentMethodId IS NULL
BEGIN
		RAISERROR ('Forma de pago inv�lida',16,1)
		RETURN
END	

INSERT INTO PAYMENTS
	(FileDetailId, PaymentMethodId, Value, PaymentCardId, VoucherNumber, [authorization])
	VALUES 
	(@FileDetailId, @PaymentMethodId, @Value, @PaymentCardId, @VoucherNumber, @authorization)


EXEC SP_UpdateTCNumber