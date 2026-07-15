-- =============================================
-- Author:		Maria Camila Arciniegas
-- Create date: 22-04-2016
-- Description:	Parametrizacion ventas Online
-- =============================================


CREATE PROCEDURE [dbo].[SP_insParametersSalesOnline](
						 @EconomicActivitiID Int,
						 @CustomerTypeId Int,
						 @ZoneId Int,
						 @SalesManID Int,
						 @AgentID Int,
						 @CustomerGroupID Int,
						 @CountryID Int,
						 @CodeDIAN Int,
						 @TravelAgencyBranchId Int,
						 @H_RC bit,
						 @H_Invoice bit,
						 @H_Customer bit,
					     @H_TA bit,
						 @H_FEE bit,
						 @H_IVA_TA bit,
						 @H_IVA_FEE bit,
						 @SubproductTA Int,
						 @SubProductFEE Int,
						 @Destination Int,
						 @SalesType Int,
						 @PaymentType int
						 ) As  
BEGIN
 
DECLARE @PRODUCT_TA AS INT 
DECLARE @PRODUCT_FEE AS INT 
INSERT INTO CustomerOnlineParameters
           (EconomicActivitiID,CustomerTypeId,ZoneId,SalesManID,AgentID,CustomerGroupID,CountryID,CodeDIAN)
	   VALUES
           (@EconomicActivitiID,@CustomerTypeId,@ZoneId,@AgentID,@SalesManID,@CustomerGroupID,@CountryID,@CodeDIAN) 


IF  @H_TA = 1 AND @H_FEE = 1 
BEGIN

SELECT     @PRODUCT_TA =  ProductID  FROM SubProducts WHERE ID = @SubproductTA
SELECT     @PRODUCT_FEE =  ProductID  FROM SubProducts WHERE ID = @SubproductFEE

	INSERT INTO ParametersOnline
			   (TravelAgencyBranchId,H_RC,H_Invoice,H_Customer,H_TA,H_FEE,H_IVA_TA,H_IVA_FEE,ProductTA,ProductFEE,SubproductTA,SubProductFEE,Destination, SalesType, PaymentRC)
		 VALUES
			   (@TravelAgencyBranchId,@H_RC, @H_Invoice, @H_Customer,@H_TA,@H_FEE,@H_IVA_TA, @H_IVA_FEE, @PRODUCT_TA,@PRODUCT_FEE,@SubproductTA,@SubProductFEE,@Destination, @SalesType,@PaymentType)

END

IF  @H_TA = 0 AND @H_FEE = 0 
BEGIN
	INSERT INTO ParametersOnline
			   (TravelAgencyBranchId,H_RC,H_Invoice,H_Customer,H_TA,H_FEE,H_IVA_TA,H_IVA_FEE,ProductTA,ProductFEE,SubproductTA,SubProductFEE,Destination, SalesType,PaymentRC)
		 VALUES
			   (@TravelAgencyBranchId,@H_RC, @H_Invoice, @H_Customer,0,0,0, 0, 0,0,0,0,@Destination, @SalesType,@PaymentType)

END

IF  @H_TA = 1 AND @H_FEE = 0
BEGIN
SELECT     @PRODUCT_TA =  ProductID  FROM SubProducts WHERE ID = @SubproductTA

	INSERT INTO ParametersOnline
			   (TravelAgencyBranchId,H_RC,H_Invoice,H_Customer,H_TA,H_FEE,H_IVA_TA,H_IVA_FEE,ProductTA,ProductFEE,SubproductTA,SubProductFEE,Destination, SalesType,PaymentRC)
		 VALUES
			   (@TravelAgencyBranchId,@H_RC, @H_Invoice, @H_Customer,@H_TA,0,@H_IVA_TA, 0, @PRODUCT_TA,0,@SubproductTA,0,@Destination, @SalesType,@PaymentType)

END

IF  @H_TA = 0 AND @H_FEE = 1 
BEGIN
SELECT     @PRODUCT_FEE =  ProductID  FROM SubProducts WHERE ID = @SubproductFEE

	INSERT INTO ParametersOnline
			   (TravelAgencyBranchId,H_RC,H_Invoice,H_Customer,H_TA,H_FEE,H_IVA_TA,H_IVA_FEE,ProductTA,ProductFEE,SubproductTA,SubProductFEE,Destination, SalesType,PaymentRC)
		 VALUES
			   (@TravelAgencyBranchId,@H_RC, @H_Invoice, @H_Customer,0,@H_FEE,0, @H_IVA_FEE, 0,@PRODUCT_FEE,0,@SubProductFEE,@Destination, @SalesType,@PaymentType)

END
if Exists( select [Nit] from [dbo].[Companies] where nit='8909009431')
UPDATE  CustomerOnlineParameters SET HOrderonwatch = 1 
END