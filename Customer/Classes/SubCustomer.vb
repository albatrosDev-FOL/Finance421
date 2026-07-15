Imports DB_Component_V2
Imports DB_Component_V2.DataBaseCompV2
Imports System.Environment


Public Class SubCustomer


#Region "Variables"

    Private dsSubt As DataSet
    Private objParameters As Collection
    Private mstrUdlFileName As String
    Private strUsuario As String

#End Region


#Region "Propiedades"

    Public Property Subt() As DataSet
        Get
            Return dsSubt
        End Get
        Set(ByVal Value As DataSet)
            dsSubt = Value
        End Set
    End Property

    Public Property Usuario() As String
        Get
            Return strUsuario
        End Get
        Set(ByVal Value As String)
            strUsuario = Value
        End Set
    End Property

    Public Property UdlFileName() As String
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
        End Set
    End Property



#End Region

#Region "Methods"

    Public Function IsSub(ByVal Tercero As Integer, ByVal isCustomer As Boolean) As Boolean

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation, esSub As Boolean = False

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@Tercero", DbType.Int32, Tercero, ParameterDirection.Input)
        AddParameter("@isCustomer", DbType.Boolean, isCustomer, ParameterDirection.Input)
        AddParameter("@isSub", DbType.Int32, 0, ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_IsSub"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
            If objParameters.Item(3).value() > 0 Then
                esSub = True
            End If
        End If

        Return esSub
        objDatabase = Nothing

    End Function

    Public Function List(ByVal Tercero As Integer, ByVal isCustomer As Boolean) As Boolean

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@Tercero", DbType.Int32, Tercero, ParameterDirection.Input)
        AddParameter("@isCustomer", DbType.Boolean, isCustomer, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListSubCP"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Subt = objDatabase.Dataset
            Return True
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return True
        End If

        objDatabase = Nothing

    End Function

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)

    End Function


    Public Function SaveCustomer(ByVal IdOriginal As Integer, ByVal FirstName As String, ByVal LastName As String, ByVal DocumentTypeID As Integer,
                                 ByVal DocumentNumber As String, ByVal SubCode As String, ByVal CityIataCode As String, ByVal PhoneNumber As String,
                                 ByVal FaxNumber As String, ByVal Address As String, ByVal MobilePhoneNumber As String, ByVal Email As String,
                                 ByVal POBox As String, ByVal TaxPayerTypeID As Integer, ByVal CodeDANE As String, ByVal CountryID As Integer,
                                 ByVal ActividadEconomica As Integer, ByVal Naturaleza As String, ByVal VerificationDigit As Integer,
                                 ByVal AlternateEmail As String, ByVal ElectronicBilling As Integer, ByVal StablishmentInfoID As Integer,
                                 ByVal CameraInfoID As Integer, ByVal TributaryInfoID As Integer,      'CUSTOMER                                
                                 ByVal mintHReasonCode As Boolean, ByVal mintHCostCenter As Boolean, ByVal MintHEmployees As Boolean,
                                 ByVal mintHOrderonwatch As Boolean, ByVal mintSalesManID As Integer, ByVal mintAgentID As Integer,
                                 ByVal mintFirstVigency As Integer, ByVal mintSecondVigency As Integer, ByVal mintThirdVigency As Integer,
                                 ByVal mintEconomicActivitiID As Integer, ByVal mdecCreditQuota As Decimal, ByVal mstrConditionOfSale As String,
                                 ByVal mstrNit As String, ByVal mintCustomerTypeID As Integer, ByVal mintExpirationDays As Integer,
                                 ByVal mintZoneID As Integer, ByVal mblnEnabled As Boolean, ByVal mblnTransactionfee As Boolean,
                                 ByVal mintCustomerGroupID As Integer, ByVal mblnAddressOfCostCenter As Boolean, ByVal mintValidateCup As Boolean,
                                 ByVal dtFechaCreacion As DateTime, ByVal mintDocumentToGenerate As Integer, ByVal Usuario As String) As Boolean


        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation, resul As Boolean

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@IdOriginal", DbType.Int32, IdOriginal, ParameterDirection.Input)
        AddParameter("@FirstName", DbType.String, FirstName, ParameterDirection.Input)
        AddParameter("@LastName", DbType.String, LastName, ParameterDirection.Input)
        AddParameter("@DocumentTypeID", DbType.Int32, DocumentTypeID, ParameterDirection.Input)
        AddParameter("@DocumentNumber", DbType.String, DocumentNumber, ParameterDirection.Input)
        AddParameter("@SubCode", DbType.String, SubCode, ParameterDirection.Input)
        AddParameter("@CityIataCode", DbType.String, CityIataCode, ParameterDirection.Input)
        AddParameter("@PhoneNumber", DbType.String, PhoneNumber, ParameterDirection.Input)
        AddParameter("@FaxNumber", DbType.String, FaxNumber, ParameterDirection.Input)
        AddParameter("@Address", DbType.String, Address, ParameterDirection.Input)
        AddParameter("@MobilePhoneNumber", DbType.String, MobilePhoneNumber, ParameterDirection.Input)
        AddParameter("@Email", DbType.String, Email, ParameterDirection.Input)
        AddParameter("@POBox", DbType.String, POBox, ParameterDirection.Input)
        AddParameter("@TaxPayerTypeID", DbType.Int32, TaxPayerTypeID, ParameterDirection.Input)
        AddParameter("@CodeDANE", DbType.String, CodeDANE, ParameterDirection.Input)
        AddParameter("@CountryID", DbType.Int32, CountryID, ParameterDirection.Input)
        AddParameter("@ActividadEconomica", DbType.Int32, ActividadEconomica, ParameterDirection.Input)
        AddParameter("@Naturaleza", DbType.String, Naturaleza, ParameterDirection.Input)
        AddParameter("@VerificationDigit", DbType.Int32, VerificationDigit, ParameterDirection.Input)
        AddParameter("@AlternateEmail", DbType.String, AlternateEmail, ParameterDirection.Input)
        AddParameter("@ElectronicBilling", DbType.Int32, 0, ParameterDirection.Input)        ' TOMADOS DE ORIGINAL
        AddParameter("@StablishmentInfoID", DbType.Int32, 0, ParameterDirection.Input)       ' TOMADOS DE ORIGINAL
        AddParameter("@CameraInfoID", DbType.Int32, 0, ParameterDirection.Input)             ' TOMADOS DE ORIGINAL
        AddParameter("@TributaryInfoID", DbType.Int32, 0, ParameterDirection.Input)          ' TOMADOS DE ORIGINAL
        AddParameter("@intHReasonCode", DbType.Boolean, False, ParameterDirection.Input)
        AddParameter("@intHCostCenter", DbType.Boolean, False, ParameterDirection.Input)
        AddParameter("@intHEmployees", DbType.Boolean, False, ParameterDirection.Input)
        AddParameter("@intHOrderonwatch", DbType.Boolean, mintHOrderonwatch, ParameterDirection.Input)
        AddParameter("@intSalesManID", DbType.Int32, mintSalesManID, ParameterDirection.Input)
        AddParameter("@intAgentID", DbType.Int32, mintAgentID, ParameterDirection.Input)
        AddParameter("@intFirstVigency", DbType.Int32, mintFirstVigency, ParameterDirection.Input)
        AddParameter("@intSecondVigency", DbType.Int32, mintSecondVigency, ParameterDirection.Input)
        AddParameter("@intThirdVigency", DbType.Int32, mintThirdVigency, ParameterDirection.Input)
        AddParameter("@intEconomicActivitiID", DbType.Int32, mintEconomicActivitiID, ParameterDirection.Input)
        AddParameter("@decCreditQuota", DbType.Decimal, mdecCreditQuota, ParameterDirection.Input)
        AddParameter("@strConditionOfSale", DbType.String, mstrConditionOfSale, ParameterDirection.Input)
        AddParameter("@strNIT", DbType.String, mstrNit, ParameterDirection.Input)
        AddParameter("@intCustomerTypeID", DbType.Int32, mintCustomerTypeID, ParameterDirection.Input)
        AddParameter("@intCreditDays", DbType.Int32, mintExpirationDays, ParameterDirection.Input)
        AddParameter("@intZoneID", DbType.Int32, mintZoneID, ParameterDirection.Input)
        AddParameter("@blnEnabled", DbType.Boolean, mblnEnabled, ParameterDirection.Input)
        AddParameter("@blnTransactionFee", DbType.Boolean, mblnTransactionfee, ParameterDirection.Input)
        AddParameter("@intCustomerGroupID", DbType.Int32, mintCustomerGroupID, ParameterDirection.Input)
        AddParameter("@blnAddressOfCostCenter", DbType.Boolean, mblnAddressOfCostCenter, ParameterDirection.Input)
        AddParameter("@intValidateCup", DbType.Boolean, mintValidateCup, ParameterDirection.Input)
        AddParameter("@dtFechaCreacion", DbType.DateTime, dtFechaCreacion, ParameterDirection.Input)
        AddParameter("@intDocumentToGenerate", DbType.Int32, mintDocumentToGenerate, ParameterDirection.Input)
        AddParameter("@Usuario", DbType.String, Usuario, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveSubCustomer"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
            resul = True
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        Return resul
        objDatabase = Nothing

    End Function


    Public Function SaveSupplier(ByVal IdOriginal As Integer, ByVal FirstName As String, ByVal LastName As String, ByVal DocumentTypeID As Integer,
                                 ByVal DocumentNumber As String, ByVal SubCode As String, ByVal CityIataCode As String, ByVal PhoneNumber As String,
                                 ByVal FaxNumber As String, ByVal Address As String, ByVal MobilePhoneNumber As String, ByVal Email As String,
                                 ByVal POBox As String, ByVal TaxPayerTypeID As Integer, ByVal CodeDANE As String, ByVal CountryID As Integer,
                                 ByVal ActividadEconomica As Integer, ByVal Naturaleza As String, ByVal VerificationDigit As Integer,
                                 ByVal AlternateEmail As String, ByVal ElectronicBilling As Integer, ByVal StablishmentInfoID As Integer,
                                 ByVal CameraInfoID As Integer, ByVal TributaryInfoID As Integer,      'supp                                
                                 ByVal TicketStock As Boolean, ByVal VaucherStock As Boolean, ByVal ReportsInternationalTicketsToBSP As Boolean,
                                 ByVal ReportsNationalTicketsToBSP As Boolean, ByVal VauchersInToReport As Boolean, ByVal AmadeusIataCode As String,
                                 ByVal Acronym As String, ByVal SupplierTypeID As Integer, ByVal TipContMan As Integer, ByVal Idcm As String,
                                 ByVal dateCM As DateTime, ByVal Usuario As String) As Boolean

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation, resul As Boolean

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@IdOriginal", DbType.Int32, IdOriginal, ParameterDirection.Input)
        AddParameter("@FirstName", DbType.String, FirstName, ParameterDirection.Input)
        AddParameter("@LastName", DbType.String, LastName, ParameterDirection.Input)
        AddParameter("@DocumentTypeID", DbType.Int32, DocumentTypeID, ParameterDirection.Input)
        AddParameter("@DocumentNumber", DbType.String, DocumentNumber, ParameterDirection.Input)
        AddParameter("@SubCode", DbType.String, SubCode, ParameterDirection.Input)
        AddParameter("@CityIataCode", DbType.String, CityIataCode, ParameterDirection.Input)
        AddParameter("@PhoneNumber", DbType.String, PhoneNumber, ParameterDirection.Input)
        AddParameter("@FaxNumber", DbType.String, FaxNumber, ParameterDirection.Input)
        AddParameter("@Address", DbType.String, Address, ParameterDirection.Input)
        AddParameter("@MobilePhoneNumber", DbType.String, MobilePhoneNumber, ParameterDirection.Input)
        AddParameter("@Email", DbType.String, Email, ParameterDirection.Input)
        AddParameter("@POBox", DbType.String, POBox, ParameterDirection.Input)
        AddParameter("@TaxPayerTypeID", DbType.Int32, TaxPayerTypeID, ParameterDirection.Input)
        AddParameter("@CodeDANE", DbType.String, CodeDANE, ParameterDirection.Input)
        AddParameter("@CountryID", DbType.Int32, CountryID, ParameterDirection.Input)
        AddParameter("@ActividadEconomica", DbType.Int32, ActividadEconomica, ParameterDirection.Input)
        AddParameter("@Naturaleza", DbType.String, Naturaleza, ParameterDirection.Input)
        AddParameter("@VerificationDigit", DbType.Int32, VerificationDigit, ParameterDirection.Input)
        AddParameter("@AlternateEmail", DbType.String, AlternateEmail, ParameterDirection.Input)
        AddParameter("@ElectronicBilling", DbType.Int32, ElectronicBilling, ParameterDirection.Input)
        AddParameter("@StablishmentInfoID", DbType.Int32, StablishmentInfoID, ParameterDirection.Input)
        AddParameter("@CameraInfoID", DbType.Int32, CameraInfoID, ParameterDirection.Input)
        AddParameter("@TributaryInfoID", DbType.Int32, TributaryInfoID, ParameterDirection.Input)
        AddParameter("@TicketStock", DbType.Boolean, TicketStock, ParameterDirection.Input)
        AddParameter("@VaucherStock", DbType.Boolean, VaucherStock, ParameterDirection.Input)
        AddParameter("@ReportsInternationalTicketsToBSP", DbType.Boolean, ReportsInternationalTicketsToBSP, ParameterDirection.Input)
        AddParameter("@ReportsNationalTicketsToBSP", DbType.Boolean, ReportsNationalTicketsToBSP, ParameterDirection.Input)
        AddParameter("@VauchersInToReport", DbType.Boolean, VauchersInToReport, ParameterDirection.Input)
        AddParameter("@AmadeusIataCode", DbType.String, AmadeusIataCode, ParameterDirection.Input)
        AddParameter("@Acronym", DbType.String, Acronym, ParameterDirection.Input)
        AddParameter("@SupplierTypeID", DbType.Int32, SupplierTypeID, ParameterDirection.Input)
        AddParameter("@TipContMan", DbType.Int32, TipContMan, ParameterDirection.Input)
        AddParameter("@Idcm", DbType.String, Idcm, ParameterDirection.Input)
        AddParameter("@dateCM", DbType.DateTime, dateCM, ParameterDirection.Input)
        AddParameter("@Usuario", DbType.String, Usuario, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveSubSupplier"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
            resul = True
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        Return resul
        objDatabase = Nothing
    End Function


    ''' <summary>
    ''' Valida si existe el código del subproveedor de acuerdo al Id del proveedor principal
    ''' </summary>
    ''' <param name="strCode">Código de proveedor a buscar</param>
    ''' <param name="intThirdPartyId">Id del proveedor principal</param>
    ''' <returns>DataTable Info Subproveedor con el código ya asignado</returns>
    Public Function ValidateCodeThirdPartySub(strCode As String, intThirdPartyId As Integer) As DataTable

        Try

            Dim objDatabase As New clsDbOperation
            Dim dsCustomer As DataSet
            objParameters = New Collection
            AddParameter("@Code", DbType.String, strCode, ParameterDirection.Input)
            AddParameter("@customer", DbType.Int32, 0, ParameterDirection.Input)
            AddParameter("@ThirdPartyId_Prim", DbType.Int32, intThirdPartyId, ParameterDirection.Input)

            objDatabase.UDLFile = SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "SP_ValidateCodeThirdPartySub"
            objDatabase.ResultType = clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                dsCustomer = objDatabase.Dataset

                If dsCustomer.Tables.Count() > 0 Then
                    If dsCustomer.Tables(0).Rows.Count() > 0 Then
                        Return dsCustomer.Tables(0)
                    End If
                End If

                Return Nothing

            Else
                Throw New Exception(objDatabase.ErrorDescription.ToString() + " " + objDatabase.ErrorNumber.ToString())
            End If

        Catch ex As Exception
            Throw New Exception(ex.Message)
        End Try

    End Function




#End Region


End Class




