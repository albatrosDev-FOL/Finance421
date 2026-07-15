CREATE PROCEDURE TCNumberInitial
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE TreasuryPaymentsDetail SET DETAIL = replace(LEFT (Detail,ISNULL(NULLIF(CHARINDEX('-', Detail) -1, -1), LEN(Detail))),'-','')  + ' ' + 'XXXXXXXXXXXX' + REPLICATE (0 ,4-LEN(RIGHT((replace(RIGHT (Detail,(LEN(Detail)-ISNULL(NULLIF(CHARINDEX('-', Detail) -1, -1), LEN(Detail)))),'-','')),4))) + RIGHT((replace(RIGHT (Detail,(LEN(Detail)-ISNULL(NULLIF(CHARINDEX('-', Detail) -1, -1), LEN(Detail)))),'-','')),4) where PaymentMethodID = 1 and AccountingDocumentID = 4 and CustomerCardsID = 0 AND  Detail not like '%XXXXXXXXXXXX%'
	UPDATE TreasuryPaymentsDetail SET Detail = replace(LEFT (Detail,ISNULL(NULLIF(CHARINDEX('T.C', Detail) -1, -1), LEN(Detail))),'T.C','')  + 'T.C ' + 'XXXXXXXXXXXX' + REPLICATE (0 ,4-LEN(RIGHT((replace(RIGHT (Detail,(LEN(Detail)-ISNULL(NULLIF(CHARINDEX('T.C', Detail) -1, -1), LEN(Detail)))),'T.C','')),4))) + RIGHT((replace(RIGHT (Detail,(LEN(Detail)-ISNULL(NULLIF(CHARINDEX('T.C', Detail) -1, -1), LEN(Detail)))),'T.C','')),4) where PaymentMethodID = 1 and AccountingDocumentID = 4 and CustomerCardsID <> 0 AND  Detail not like '%XXXXXXXXXXXX%'

END
