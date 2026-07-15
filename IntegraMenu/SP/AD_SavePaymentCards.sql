CREATE PROCEDURE [dbo].[AD_SavePaymentCards]
(  @iCustomerID  INT,
   @vOwnerName  varchar(50),
   @IssuerBankID INT,
   @vNumber     varchar(20),
   @iCardTypeID INT,
   @iCardClassID INT,
   @dIssueDate datetime,
   @dExpirationDate  datetime
    )
AS
	  IF(@IssuerBankID = 0)
		  SELECT @IssuerBankID = b.ID  FROM Banks b WHERE b.Name = 'AutDockBank'
		  
	INSERT INTO [PaymentCards]
		   ([CustomerID]
		   ,[OwnerName]
		   ,[IssuerBankID]
		   ,[Number]
		   ,[CardTypeID]
		   ,[CardClassID]
		   ,[IssueDate]
		   ,[ExpirationDate]
			)
	 VALUES
		   (@iCustomerID,@vOwnerName,
			@IssuerBankID,@vNumber,@iCardTypeID,
			  @iCardClassID,@dIssueDate,@dExpirationDate)
	  SELECT '0'
