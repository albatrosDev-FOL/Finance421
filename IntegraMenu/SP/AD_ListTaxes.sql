CREATE PROCEDURE [dbo].[AD_ListTaxes] @SubProduct int
AS
BEGIN
	SET NOCOUNT ON;

SELECT TOP 1 TAXES.AmadeusCode
FROM     SubProductTaxeS INNER JOIN Taxes ON TAXES.ID = SubProductTaxes.TaxesID 
WHERE  (SubProductID = @SubProduct) AND TAXES.VisualizationTypeId=1
END

