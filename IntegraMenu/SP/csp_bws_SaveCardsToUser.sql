CREATE PROCEDURE [dbo].[csp_bws_SaveCardsToUser]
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
              
      EXEC SP_UpdateTCNumber        
      SELECT @@identity ID

if @@error <>0
	Select 'Codigo de error: ' + str(@@error)
	