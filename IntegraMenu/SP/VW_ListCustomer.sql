CREATE VIEW [dbo].[Vw_ListCustomer]
AS
SELECT        dbo.ThirdParties.DocumentNumber AS Documento, dbo.ThirdParties.FirstName AS Nombres, dbo.ThirdParties.LastName AS Apellidos, 
                         dbo.ThirdParties.Address AS Dirreccion, dbo.ThirdParties.PhoneNumber AS Telefono, dbo.Cities.Name AS Ciudad, dbo.Customer.ConditionOfSale AS Condicion, 
                         dbo.TravelAgencies.ID, dbo.TravelAgencyBranch_Customers.TravelAgencyBranchId, dbo.TravelAgencies.Name, dbo.Customer.SalesManID, dbo.Customer.AgentID, 
                         dbo.Customer.CustomerTypeId, dbo.Customer.WasOnlineCreated, dbo.CustomerType.Name AS TypeC, dbo.Customer.FechaCreacion
FROM            dbo.ThirdParties INNER JOIN
                         dbo.Customer ON dbo.ThirdParties.ID = dbo.Customer.ThirdPartyId INNER JOIN
                         dbo.Cities ON dbo.ThirdParties.CityIataCode = dbo.Cities.IATACode INNER JOIN
                         dbo.TravelAgencyBranch_Customers ON dbo.Customer.ID = dbo.TravelAgencyBranch_Customers.CustomerId INNER JOIN
                         dbo.TravelAgencyBranches ON dbo.TravelAgencyBranch_Customers.TravelAgencyBranchId = dbo.TravelAgencyBranches.ID INNER JOIN
                         dbo.TravelAgencies ON dbo.TravelAgencyBranches.AgencyID = dbo.TravelAgencies.ID INNER JOIN
                         dbo.CustomerType ON dbo.Customer.CustomerTypeId = dbo.CustomerType.ID