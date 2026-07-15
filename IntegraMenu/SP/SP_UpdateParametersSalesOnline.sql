-- =============================================
-- Author:		Maria Camila Arciniegas
-- Create date: 22-04-2016
-- Description:	Parametrizacion ventas Online
-- =============================================

CREATE PROCEDURE [dbo].[SP_UpdateParametersSalesOnline](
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
						 @PaymentsType int
						 ) As  
BEGIN
 
DECLARE @PRODUCT_TA AS INT 
DECLARE @PRODUCT_FEE AS INT 

UPDATE  CustomerOnlineParameters SET 
           EconomicActivitiID = @EconomicActivitiID ,CustomerTypeId=@CustomerTypeId,ZoneId=@ZoneId,SalesManID=@AgentID,
		   AgentID=@SalesManID,CustomerGroupID=@CustomerGroupID,CountryID=@CountryID,CodeDIAN=@CodeDIAN
	

IF  @H_TA = 1 AND @H_FEE = 1 
BEGIN

SELECT     @PRODUCT_TA =  ProductID  FROM SubProducts WHERE ID = @SubproductTA
SELECT     @PRODUCT_FEE =  ProductID  FROM SubProducts WHERE ID = @SubproductFEE

	 UPDATE ParametersOnline SET
			   TravelAgencyBranchId=@TravelAgencyBranchId,H_RC=@H_RC,H_Invoice=@H_Invoice,H_Customer=@H_Customer,H_TA=@H_TA,H_FEE=@H_FEE,
			   H_IVA_TA=@H_IVA_TA,H_IVA_FEE=@H_IVA_FEE,ProductTA=@PRODUCT_TA,ProductFEE=@PRODUCT_FEE,SubproductTA=@SubproductTA,
			   SubProductFEE=@SubProductFEE,Destination=@Destination, SalesType=@SalesType,PaymentRC=@PaymentsType 
END

IF  @H_TA = 0 AND @H_FEE = 0 
BEGIN
	UPDATE ParametersOnline SET
			   TravelAgencyBranchId=@TravelAgencyBranchId,H_RC=@H_RC,H_Invoice=@H_Invoice,H_Customer=@H_Customer,H_TA=@H_TA,H_FEE=@H_FEE,
			   H_IVA_TA=0,H_IVA_FEE=0,ProductTA=0,ProductFEE=0,SubproductTA=0,SubProductFEE=0,Destination=@Destination, SalesType=@SalesType,PaymentRC=@PaymentsType
END

IF  @H_TA = 1 AND @H_FEE = 0
BEGIN
SELECT     @PRODUCT_TA =  ProductID  FROM SubProducts WHERE ID = @SubproductTA

	 UPDATE ParametersOnline SET
			   TravelAgencyBranchId=@TravelAgencyBranchId,H_RC=@H_RC,H_Invoice=@H_Invoice,H_Customer=@H_Customer,H_TA=@H_TA,H_FEE=@H_FEE,
			   H_IVA_TA=@H_IVA_TA,H_IVA_FEE=0,ProductTA=@PRODUCT_TA,ProductFEE=0,SubproductTA=@SubproductTA,
			   SubProductFEE=0,Destination=@Destination, SalesType=@SalesType,PaymentRC=@PaymentsType

END

IF  @H_TA = 0 AND @H_FEE = 1 
BEGIN
SELECT     @PRODUCT_FEE =  ProductID  FROM SubProducts WHERE ID = @SubproductFEE

	 UPDATE ParametersOnline SET
			   TravelAgencyBranchId=@TravelAgencyBranchId,H_RC=@H_RC,H_Invoice=@H_Invoice,H_Customer=@H_Customer,H_TA=@H_TA,H_FEE=@H_FEE,
			   H_IVA_TA=@H_IVA_TA,H_IVA_FEE=@H_IVA_FEE,ProductTA=0,ProductFEE=@PRODUCT_FEE,SubproductTA=0,
			   SubProductFEE=@SubProductFEE,Destination=@Destination, SalesType=@SalesType,PaymentRC=@PaymentsType

END

if Exists( select [Nit] from [dbo].[Companies] where nit='8909009431')
UPDATE  CustomerOnlineParameters SET HOrderonwatch = 1 
END
