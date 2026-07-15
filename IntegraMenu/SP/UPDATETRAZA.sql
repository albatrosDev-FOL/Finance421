create PROCEDURE [dbo].[UpdateTraza](@invoiceid INT, @Mensaje varchar(500), @GDSFILEID int)
AS
BEGIN
UPDATE InvoiceToPDF SET StateID=1 WHERE InvoiceID=@invoiceid

Update GDSFile
set ErrorDescription = REPLACE(ErrorDescription,'PDF pendiente de generar',@Mensaje)
WHERE id=@GDSFILEID 

END