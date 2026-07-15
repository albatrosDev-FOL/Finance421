CREATE PROCEDURE [dbo].[sp_LoadCustomerParametersOnline] AS

SELECT *, A.FirstName + ' ' + A.LastName SalesManName, B.FirstName + ' ' + B.LastName AgentName, C.Codigo CodDIAN FROM CustomerOnlineParameters 
			INNER JOIN  dbo.Employee Employee_1 ON dbo.CustomerOnlineParameters.SalesManID = Employee_1.ID 
			INNER JOIN  dbo.Employee Employee_2 ON dbo.CustomerOnlineParameters.AgentID = Employee_2.ID 
			INNER JOIN  dbo.ThirdParties A ON Employee_1.ThirdPartyID= A.ID 
			INNER JOIN  dbo.ThirdParties B ON Employee_2.ThirdPartyID= B.ID 
			INNER JOIN dbo.ActividadEconomica C ON C.ID=CustomerOnlineParameters.CodeDIAN