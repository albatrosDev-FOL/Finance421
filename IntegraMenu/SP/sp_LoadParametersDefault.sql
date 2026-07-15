CREATE PROCEDURE [dbo].[sp_LoadParametersDefault] AS

SELECT CustomerType.ID CustomerTypeID,Countries.ID CountriesID, ActividadEconomica.ID ActividadEconomicaID, ActividadEconomica.Codigo ActividadEconomicaName FROM CustomerType,Countries,ActividadEconomica WHERE UPPER(CustomerType.Name) = 'PERSONAL'
AND UPPER (Countries.Name) = 'COLOMBIA'
AND UPPER (ActividadEconomica.Name)='ASALARIADOS'