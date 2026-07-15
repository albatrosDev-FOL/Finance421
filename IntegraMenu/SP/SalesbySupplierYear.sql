CREATE PROCEDURE [dbo].[sp_SalesbySupplierYear] 
	-- Add the parameters for the stored procedure here
	@SInitialDate datetime = null,
	@SFinalDate datetime = null,
	@ScusThirdPartyId int = 0, 
	@SShowAerealSales bit = 0,
	@Coin bit = 0,
	@ReportType as int = 0

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

create TABLE #TempSales (
	Indicator varchar(1),
	DocumentNumber varchar(10),
	DocumentDate datetime,
	TRM decimal(18,4),
	CoinIATACode varchar(3),
	SaleDate datetime,
	SaleNumber varchar(10),
	InvoiceId int,
	InvoiceNumber varchar(10),
	ServiceOrder varchar(20),
	ExpirationDate datetime,
	DocStateID int,
	InvoiceDocStateID int,
	InvoiceDate datetime,
	BalanceValue decimal(18,4),
	SalesTypeId int,
	SalesTypeName varchar(100),
	CusThirdPartyId int,
	CusName varchar(102),
	CusDocumentNumber varchar(50),
	CusPhoneNumber varchar(50),
	CusAddress varchar(100),
	CustomerGroupId int, 
	CustomerGroupName varchar(100),
	CustomerReasonCodeId int,
	CustomerReasonCodeName varchar(100),
	CustomerEmployeeID int, 
	CustomerEmployeeName varchar(200),
	TravelAgyBranchId int,
	TravelAgyBranchName varchar(100),
	CityBranchIATA varchar(100),
	CityBranchName varchar(100),
	BranchIataCode varchar(50),
	AgencyId int, 
	AgencyName varchar(100),
	EmpSalesManId int,
	SalesName varchar(100),
	EmpAgentId int,
	AgentName varchar(100),
	FileDetailId int,
	ProductStateId int,
	Fare decimal(18,4),
	FareWithTaxes decimal(18,4),
	AmadeusValidationValue varchar(50),
	Pax varchar(62),
	PaxType varchar(5),
	TourCode varchar(15),
	ReferenceDate datetime,
	ReferenceValue decimal(18,4),
	TicketIATACode varchar(50),
	DestinationID int,
	DestinationName varchar(50),
	SupThirdPartyID int,
	SupName varchar(102),
	SupDocumentNumber varchar(50),
	supAmadeusIATACode varchar(3),
	SupAcronym varchar(3),
	SubProductId int,
	SubProductName varchar(100),
	SubProductTypeId int,
	SubProductTypeName varchar(50),
	ProductId int,
	ProductName varchar(100),
	ProductTypeId int,
	ProdyctTypeName varchar(50),
	Itinerary varchar(200),
	DepartureDate datetime,
	Class varchar(10),
	SegmentNumber varchar(20),
	CostCenter varchar(30),
	CCostCenterId varchar(100),
	costCenterName varchar(100),
	CostCenterAddress varchar(100),
	CostCenterPhone varchar(20),
	PagoCredito decimal(18,4),
	PagoEfectivoCheque decimal(18,4),
	PagoCreditoAgencia decimal(18,4),
	AdultsNumber int, 
	ChildrenNumber int, 
	Localizador varchar(20),
	PlanSupName varchar(50),
	IvaValue decimal(18,4),
	IvaPercentage decimal(18,4),
	TasaTaxes decimal(18,4),
	GasTaxes decimal(18,4),
	OtherTaxes decimal(18,4),
	AgyCommissionVal decimal(18,4),
	AgyComission decimal(18,4),
	LastRC varchar(20)

)
	INSERT INTO #TempSales
	Exec sp_ReadInvoiceDetail @InitialDate=@SInitialDate,@FinalDate=@SFinalDate,@cusThirdPartyId=@ScusThirdPartyId,@ShowAerealSales=@SShowAerealSales
	

	if @Coin = 1 --pesos
		BEGIN 
			select AgencyName , TravelAgyBranchName,  Indicator,year(documentdate) as [year],SubProductId  ,SubProductTypeName  as SubProductName , 
			Case WHEN CoinIATACode = 'COP'
					 THEN Sum (Fare)
					  ELSE  Sum (Fare * TRM  ) END AS Fare, 
			COUNT (DocumentNumber) as totalTKT,
			 SupName , CoinIATACode 
			from #TempSales
			where  Indicator <> 'D'  and SubProductId in (3,12) 
			and InvoiceDocStateID = 1
			group by AgencyName, TravelAgyBranchName, Indicator,year(documentdate), SubProductId, SubProductTypeName ,  SupName , CoinIATACode
			order by Indicator,  year(documentdate), SupName , SubProductName	

		END
	ELSE-- en dolares
		BEGIN
			select AgencyName , TravelAgyBranchName,  Indicator,year(documentdate) as [year],SubProductId  ,SubProductTypeName  as SubProductName , 
			Case WHEN CoinIATACode = 'USD'
					 THEN Sum (Fare)
					  ELSE  Sum (Fare / TRM  ) END AS Fare, 
			COUNT (DocumentNumber) as totalTKT,
			 SupName , CoinIATACode 
			from #TempSales
			where  Indicator <> 'D'  and SubProductId in (3,12) 
			and InvoiceDocStateID = 1
			group by AgencyName, TravelAgyBranchName, Indicator,year(documentdate), SubProductId, SubProductTypeName ,  SupName , CoinIATACode
			order by Indicator,  year(documentdate), SupName , SubProductName	
		end

END
GO
