CREATE VIEW [dbo].[AC_VW_PaymentCards]
AS
SELECT        ID AS PaymentCardID, CustomerID, OwnerName, Number, IssueDate, ExpirationDate, CardTypeID, CardClassID
FROM            dbo.PaymentCards