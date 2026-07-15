CREATE PROCEDURE isOnlineOID --abc123,firma1
(
	@OID VARCHAR(10),
	@SIGN VARCHAR(10) 
)
AS
BEGIN
	DECLARE @Response BIT = 0

	IF EXISTS (SELECT [OfficeId] FROM [dbo].[OfficeIdSigNOnline] WHERE [OfficeId] = @OID AND [Sign] = @SIGN)
	BEGIN 
		SET @Response = 1 
	END
	ELSE 
	BEGIN
		IF EXISTS (SELECT [OfficeId] FROM [dbo].[OfficeIdSignOnline] WHERE [OfficeId] = @OID) AND EXISTS (SELECT [Sign] FROM [dbo].[OfficeIdSignOnline] WHERE [Sign] = @SIGN)
		BEGIN
			SET @Response = 0 
		END
		ELSE IF EXISTS (SELECT [OfficeId] FROM [dbo].[OfficeIdSignOnline] WHERE [OfficeId] = @OID) AND NOT EXISTS (SELECT [Sign] FROM [dbo].[OfficeIdSignOnline] WHERE [Sign] = @SIGN)
		BEGIN
			SET @Response = 0 
		END
		ELSE IF EXISTS (SELECT OfficeID FROM [dbo].OfficeIDOnline WHERE OfficeID = @OID)
		BEGIN
			SET @Response = 1 
		END
	END

	SELECT @Response As Response,ISNULL((SELECT H_Customer FROM ParametersOnline),0) As CreateCustomer
END