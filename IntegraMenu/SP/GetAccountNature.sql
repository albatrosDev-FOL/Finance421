CREATE PROCEDURE GetAccountNature 
(
@Account VARCHAR(10)
)
AS
BEGIN
SELECT CountableNature
FROM [Backoffice].[dbo].[Accounts]
WHERE [AccountClass]+[AccountGroup]+[AccountGreater]+[SubAccount]+[AuxiliarAccount] = @Account
END

