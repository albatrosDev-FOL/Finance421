DECLARE @existe INT
SELECT @existe = COUNT(*) FROM AppParameters WHERE ID = 20 
IF @existe = 0
BEGIN


-- PARA TODAS LAS AGENCIAS
INSERT AppParameters (ID, Name) VALUES (20, 'Aplicación depósito - cruce monedas')
INSERT AppParameterByTravelAgencyBranch (TravelAgencyBranchId, ParameterId, BooleanValue)
SELECT ID, 20, 0
FROM TravelAgencyBranches

---PARA PROMOTORA
--INSERT AppParameters (ID, Name) VALUES (20, 'Aplicación depósito - cruce monedas')
--INSERT AppParameterByTravelAgencyBranch (TravelAgencyBranchId, ParameterId, BooleanValue)
--SELECT ID, 20, 1
--FROM TravelAgencyBranches

END
