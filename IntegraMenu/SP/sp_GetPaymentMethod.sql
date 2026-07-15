CREATE PROCEDURE [dbo].[sp_GetPaymentMethod] (@intCustomerID int,
							 @strCodTar varchar(4),
							 @strNumTar varchar(20),
							 @strPax varchar(50),
							 @intPaymentID int output) As				   
DECLARE @intPaymentO INT
SELECT @intPaymentO = PaymentCards.ID
FROM PaymentCards
WHERE Number = @strNumTar AND CustomerID = @intCustomerID 

IF @intPaymentO IS NULL
	
	BEGIN
		DECLARE @intCardTypeID int
		
		SELECT @intCardTypeID = ID
		FROM PaymentCardClasses
		WHERE Code = @strCodTar
		
		INSERT INTO PaymentCards (CustomerID, OwnerName, Number, CardTypeID,
			CardClassID ) 
		VALUES (@intCustomerID, @strPax, @strNumTar, 2 ,@intCardTypeID )
		SELECT @intPaymentID = SCOPE_IDENTITY()
	
	END
ELSE
	EXEC SP_UpdateTCNumber
	SET @intPaymentID = @intPaymentO