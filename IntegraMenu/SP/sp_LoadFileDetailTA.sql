CREATE PROCEDURE [dbo].[sp_LoadFileDetailTA] (@FileDetailID Int) As

SET DATEFORMAT ymd

DECLARE @vartemp decimal(18,2)
DECLARE @varint INT
DECLARE @varString varchar(50)
DECLARE @Supplier INT
DECLARE @IDTA INT
DECLARE @IDFEE INT
DECLARE @Agency INT
DECLARE @TipoSubproducto INT
DECLARE @FEESubproducto INT
DECLARE @FEEProveedor INT
DECLARE @FEEAgency BIT
DECLARE @TA BIT
DECLARE @FEE BIT
SET @vartemp = 0
SET @varString = ''
SET @varint = 0

BEGIN
DECLARE @TMR as decimal(18,4)

	Select @TMR=TMR from FileDetails WITH (NOLOCK) WHERE FileDetails.ID = @FileDetailID
	IF @TMR=0
	Update FileDetails
	SET TMR=1
	WHERE FileDetails.ID = @FileDetailID

	SELECT FileDetails.*, --[File].CreationDate, 
		CAST(STR(Year([File].CreationDate), 4, 0) + '-' + LTRIM(STR(Month([File].CreationDate), 2, 0)) + '-' +
		LTRIM(STR(Day([File].CreationDate),2,0)) AS DATETIME) AS CreationDate,
		@varString AS Itinerary, @varString AS VieneyVa, @vartemp AS TAliquidado,
		SubProducts.SubProductTypeID, [File].AgencyBranchId, [File].CustomerId,
		CASE WHEN [File].CoinIATACode = 'COP' THEN ROUND(FileDetails.Fare / ISNULL(FileDetails.TMR,1), 2) ELSE FileDetails.Fare END AS dolares,
		@varint AS SubProductIdTA, @varint AS TaxIdTA, @vartemp AS TaxPorcTA, @vartemp AS ValIVATA,
		@vartemp AS FEEliquidado,
		CASE WHEN SubProducts.SubProductTypeID = 1 THEN ISNULL(CustomerFeeAgency.FeeNacional, 0) 
		WHEN SubProducts.SubProductTypeID = 7 THEN ISNULL(CustomerFeeAgency.FeeInternacional, 0) 
		ELSE 0 END AS SProductFEE
	INTO #temp_Invoice
	FROM FileDetails WITH (NOLOCK)  
	INNER JOIN [File]  WITH (NOLOCK) ON FileDetails.FileId = [File].Id
	INNER JOIN SubProducts WITH (NOLOCK) ON FileDetails.SubProductID = SubProducts.ID	
	LEFT JOIN CustomerFeeAgency WITH (NOLOCK)  ON [File].CustomerId = CustomerFeeAgency.CustomerID
	WHERE FileDetails.ID = @FileDetailID

	SELECT @Agency = AgencyBranchId, @TipoSubproducto = SubProductTypeID FROM #temp_Invoice

	-- @TA se calcula TA
	SELECT @TA = BooleanValue FROM AppParameterByTravelAgencyBranch WITH (NOLOCK) 
	WHERE ParameterId = 9 AND TravelAgencyBranchId = @Agency

	----------------

	SELECT itinerarybase.FiledetailId,
	itinerarybase.DepartureAirportIATACode + itinerarybase.ArrivalAirportIATACode + CASE WHEN itinerarybase.ArrivalAirportIATACode = itinerarySecond.DepartureAirportIATACode
                   THEN ISNULL(itinerarySecond.ArrivalAirportIATACode, '') ELSE ISNULL(itinerarySecond.DepartureAirportIATACode, '') + ISNULL(itinerarySecond.ArrivalAirportIATACode, '') 
                  END + CASE WHEN itinerarySecond.ArrivalAirportIATACode = itineraryThird.DepartureAirportIATACode THEN ISNULL(itineraryThird.ArrivalAirportIATACode, '') 
                  ELSE ISNULL(itineraryThird.DepartureAirportIATACode, '') + ISNULL(itineraryThird.ArrivalAirportIATACode, '') 
                  END + CASE WHEN itineraryThird.ArrivalAirportIATACode = itineraryFourth.DepartureAirportIATACode THEN ISNULL(itineraryFourth.ArrivalAirportIATACode, '') 
                  ELSE ISNULL(itineraryFourth.DepartureAirportIATACode, '') + ISNULL(itineraryFourth.ArrivalAirportIATACode, '') END AS Itinerary
				  INTO #TEMPI
			FROM     dbo.Itinerary AS itinerarybase WITH (NOLOCK) 
			INNER JOIN dbo.vw_minItineraryId  WITH (NOLOCK)  ON dbo.vw_minItineraryId.minItineraryId = itinerarybase.Id 
			
			LEFT OUTER JOIN  (SELECT dbo.Itinerary.Id, dbo.Itinerary.FiledetailId, dbo.Itinerary.DepartureAirportIATACode, dbo.Itinerary.ArrivalAirportIATACode, AirClasseSecond.Name
                       FROM      dbo.Itinerary WITH (NOLOCK)INNER JOIN
                                         dbo.AirClasses AS AirClasseSecond WITH (NOLOCK) ON dbo.Itinerary.AirClassId = AirClasseSecond.ID) AS itinerarySecond ON itinerarybase.Id = itinerarySecond.Id - 1 AND 
                  itinerarybase.FiledetailId = itinerarySecond.FiledetailId LEFT OUTER JOIN
                      (SELECT Itinerary_2.Id, Itinerary_2.FiledetailId, Itinerary_2.DepartureAirportIATACode, Itinerary_2.ArrivalAirportIATACode, AirClasseThird.Name
                       FROM      dbo.Itinerary AS Itinerary_2  WITH (NOLOCK) INNER JOIN
                                         dbo.AirClasses AS AirClasseThird  WITH (NOLOCK) ON Itinerary_2.AirClassId = AirClasseThird.ID) AS itineraryThird ON itinerarybase.Id = itineraryThird.Id - 2 AND 
                  itinerarybase.FiledetailId = itineraryThird.FiledetailId LEFT OUTER JOIN
                      (SELECT Itinerary_1.Id, Itinerary_1.FiledetailId, Itinerary_1.DepartureAirportIATACode, Itinerary_1.ArrivalAirportIATACode, AirClasseFourth.Name
                       FROM      dbo.Itinerary AS Itinerary_1  WITH (NOLOCK) INNER JOIN
                                         dbo.AirClasses AS AirClasseFourth  WITH (NOLOCK) ON Itinerary_1.AirClassId = AirClasseFourth.ID) AS itineraryFourth ON itinerarybase.Id = itineraryFourth.Id - 3 AND 
                  itinerarybase.FiledetailId = itineraryFourth.FiledetailId
				  Where itinerarybase.FiledetailId=@FileDetailID
	-------

	IF @TA = 1
	BEGIN
	
		UPDATE #temp_Invoice SET Itinerary = ISNULL(vw_Itinerario.Itinerary, '')
		FROM #temp_Invoice INNER JOIN vw_Itinerario ON #temp_Invoice.ID = vw_Itinerario.FiledetailId 

		UPDATE #temp_Invoice SET Itinerary = ISNULL(#TEMPI.Itinerary, '')
		FROM #temp_Invoice INNER JOIN #TEMPI ON #temp_Invoice.ID = #TEMPI.FiledetailId 

		UPDATE #temp_Invoice SET VieneyVa = CASE WHEN LEN(Itinerary) > 6 AND LEFT(Itinerary, 3) = RIGHT(Itinerary, 3) THEN 'RT' ELSE 'OW' END
	
		--Calcula TALiquidado Entre fechas nacional
		UPDATE #temp_Invoice SET TAliquidado = TA_Parameter.Value
		FROM #temp_Invoice INNER JOIN TA_Parameter  WITH (NOLOCK) ON #temp_Invoice.CreationDate BETWEEN TA_Parameter.InitialDate AND TA_Parameter.FinalDate
			AND #temp_Invoice.VieneyVa = TA_Parameter.[Name]
		WHERE #temp_Invoice.SubProductTypeID = 1 AND  #temp_Invoice.Fare <> 0

		--Calcula TALiquidado Entre fechas inter
		UPDATE #temp_Invoice SET TAliquidado = ROUND(ISNULL(TA_Parameter.Value, 0) * #temp_Invoice.TMR, 2), VieneyVa = TA_Parameter.Name 
		FROM #temp_Invoice INNER JOIN TA_Parameter ON #temp_Invoice.dolares BETWEEN TA_Parameter.inicial AND TA_Parameter.final AND 
			#temp_Invoice.CreationDate BETWEEN TA_Parameter.InitialDate AND TA_Parameter.FinalDate
		WHERE #temp_Invoice.SubProductTypeID = 7 AND TA_Parameter.Type = 'I' AND #temp_Invoice.Fare <> 0

		--24	Tarifa Administrativa       SubProductTypes
		UPDATE #temp_Invoice SET SubProductIdTA = (SELECT TOP 1 Id FROM SubProducts WHERE SubProductTypeID = 24)
		
		UPDATE #temp_Invoice SET TaxIdTA = Taxes.Id, TaxPorcTA = Taxes.Percentage, ValIVATA = #temp_Invoice.TAliquidado * Taxes.Percentage / 100
		FROM #temp_Invoice INNER JOIN SubProductTaxes ON #temp_Invoice.SubProductIdTA = SubProductTaxes.SubProductID
		INNER JOIN Taxes ON SubProductTaxes.TaxesID = Taxes.Id
		WHERE Taxes.VisualizationTypeId = 1
		
		SELECT @Supplier = Supplier.ID
		FROM ThirdParties WITH (NOLOCK)  INNER JOIN Supplier WITH (NOLOCK)  ON ThirdParties.ID = Supplier.ThirdPartyID 
		INNER JOIN Companies  WITH (NOLOCK) ON ThirdParties.DocumentNumber = Companies.Nit
	
		SELECT SubProductIdTA, ROUND(TAliquidado,0) + ROUND(ValIVATA,0) AS FareWithTaxes , ROUND(TAliquidado,0) AS Fare, REPLACE(AmadeusValidationValue, '-', '(') AS AmadeusValidationValue, 
				FileId, TMR, PaxFirstName, PaxLastName, PaxType, CEmyId, CReasonCodeId, CCostCenterId, ProductStateId, DestinationID, 
				@Supplier AS Supplier, ReferenceValue, ReferenceDate, PAYMENTMODIFIED, TourCode, TaxIdTA, ROUND(ValIVATA,0) AS VALIVA, @IDTA, ROUND(TAliquidado,0) AS LIQUIDADO
			FROM #temp_Invoice  
	END
END
