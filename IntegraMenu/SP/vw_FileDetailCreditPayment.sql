CREATE VIEW [dbo].[vw_FileDetailCreditPayment]
AS
SELECT        FileDetailId, SUM(Value) AS Value, VoucherNumber, [Authorization]
FROM            dbo.Payments
WHERE        (PaymentMethodId = 1)
GROUP BY FileDetailId, VoucherNumber, [Authorization]


