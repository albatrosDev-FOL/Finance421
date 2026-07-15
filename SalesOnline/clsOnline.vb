Imports System.Windows.Forms
Imports DB_Component_V2

Namespace clsOnline
    Public Class clsOnline
        Public oParams As Collection
        Public TravelAgencyBranchId As Integer
        Dim objParameter As SqlClient.SqlParameter
        Private objParameters As Collection
        Private intMenu As Integer
        Private mstrIataCode As String
        Private mstrName As String
        Private mstrMessageError As String
        Private mstrUdlFileName As String
        Private mintTravelAgencyBranchId As Integer
        Private mstrNumber As String
        Private mintThirdParyId As Integer

        Public Property Menu() As Integer
            Get
                Return intMenu
            End Get
            Set(ByVal Value As Integer)
                intMenu = Value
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
        Public Property TravelAgencyId() As Integer
            Get
                Return mintTravelAgencyBranchId
            End Get
            Set(ByVal Value As Integer)
                mintTravelAgencyBranchId = Value
            End Set
        End Property
        Public Property ThirdParyId() As Integer
            Get
                Return mintThirdParyId
            End Get
            Set(ByVal Value As Integer)
                mintThirdParyId = Value
            End Set
        End Property


        Public Property Number() As String
            Get
                Return mstrNumber
            End Get
            Set(ByVal Value As String)
                mstrNumber = Value
            End Set
        End Property



        Public Function SaveConfiguration(ByVal EconomicActivitiID As Integer,
                                          ByVal CustomerTypeId As Integer, ByVal ZoneId As Integer,
                                          ByVal SalesManID As Integer, ByVal AgentID As Integer,
                                          ByVal CustomerGroupID As Integer, ByVal CountryID As Integer,
                                          ByVal CodeDIAN As String, ByVal TravelAgencyBranchId As Integer,
                                          ByVal H_RC As Integer, ByVal H_Invoice As Integer,
                                          ByVal H_Customer As Integer, ByVal H_TA As Integer,
                                          ByVal H_FEE As Integer, ByVal H_IVA_TA As Integer,
                                          ByVal H_IVA_FEE As Integer,
                                          ByVal SubproductTA As Integer, ByVal SubProductFEE As Integer,
                                          ByVal Destination As Integer, ByVal SalesType As Integer,
                                          ByVal PaymentType As Integer, ByVal Regimen As Integer, ByVal PriceReference As Integer) As Boolean
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection
            AddParameterSp("@EconomicActivitiID", SqlDbType.Int, EconomicActivitiID)
            AddParameterSp("@CustomerTypeId", SqlDbType.Int, CustomerTypeId)
            AddParameterSp("@ZoneId", SqlDbType.Int, ZoneId)
            AddParameterSp("@SalesManID", SqlDbType.Int, SalesManID)
            AddParameterSp("@AgentID", SqlDbType.Int, AgentID)
            AddParameterSp("@CustomerGroupID", SqlDbType.Int, CustomerGroupID)
            AddParameterSp("@CountryID", SqlDbType.Int, CountryID)
            AddParameterSp("@CodeDIAN", SqlDbType.VarChar, CodeDIAN)
            AddParameterSp("@TravelAgencyBranchId", SqlDbType.Int, TravelAgencyBranchId)
            AddParameterSp("@H_RC", SqlDbType.Bit, H_RC)
            AddParameterSp("@H_Invoice", SqlDbType.Bit, H_Invoice)
            AddParameterSp("@H_Customer", SqlDbType.Bit, H_Customer)
            AddParameterSp("@H_TA", SqlDbType.Bit, H_TA)
            AddParameterSp("@H_FEE", SqlDbType.Bit, H_FEE)
            AddParameterSp("@H_IVA_TA", SqlDbType.Bit, H_IVA_TA)
            AddParameterSp("@H_IVA_FEE", SqlDbType.Bit, H_IVA_FEE)
            AddParameterSp("@SubproductTA", SqlDbType.Int, SubproductTA)
            AddParameterSp("@SubProductFEE", SqlDbType.Int, SubProductFEE)
            AddParameterSp("@Destination", SqlDbType.Int, Destination)
            AddParameterSp("@SalesType", SqlDbType.Int, SalesType)
            AddParameterSp("@PaymentType", SqlDbType.Int, PaymentType)
            AddParameterSp("@Regimen", SqlDbType.Int, Regimen)
            AddParameterSp("@PriceReference", SqlDbType.Int, PriceReference)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_insParametersSalesOnline"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If objDatabase.ExecuteSP(oParams) Then
                Return True
            Else
                objDatabase = Nothing
                Return False
            End If

        End Function

        Public Function LoadCompleteFile(ByVal pnr As String, ByVal travelagyid As Integer, ByVal Coin As String, ByVal customerid As Integer) As DataSet
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection
            AddParameterSp("@pnr", SqlDbType.VarChar, pnr)
            AddParameterSp("@travelagyid", SqlDbType.Int, travelagyid)
            AddParameterSp("@coin", SqlDbType.VarChar, Coin)
            AddParameterSp("@idcustomer", SqlDbType.Int, customerid)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "EB_LoadFilebyPNR"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If objDatabase.ExecuteSP(oParams) Then
                Return objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)
            End If
            objDatabase = Nothing


        End Function
        Public Function SaveConfigurationRemarks(ByVal Remark As String, ByVal Desc As String, ByVal TypeD As Integer, Byval Act As Boolean) As Boolean
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection
            AddParameterSp("@raw", SqlDbType.VarChar, Remark)
            AddParameterSp("@desc", SqlDbType.VarChar, Desc)
            AddParameterSp("@typ", SqlDbType.Int, TypeD)
            AddParameterSp("@act", SqlDbType.Bit, Act)


            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_InsertRemarks"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If objDatabase.ExecuteSP(oParams) Then
                Return True
            Else
                objDatabase = Nothing
                Return False
            End If

        End Function

        Public Function UpdateConfigurationRemarks(ByVal code As Integer, ByVal Desc As String, ByVal TypeD As Integer, Byval Act As Boolean) As Boolean

       
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
        Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
 End Function
        Public Function LIST(ByVal Top10 As Boolean) As DataSet
            If Top10 Then
                Const TOPTEN As Integer = 2
                Return ListInvoice(Now, Now, TOPTEN)
            Else
                Const BYNUMBER As Integer = 1
                Return ListInvoice(Now, Now, BYNUMBER)
            End If
        End Function

        Public Function LIST(ByVal InDate As Date, ByVal endDate As Date) As DataSet
            Const RANGE As Integer = 3
            Return ListInvoice(InDate, endDate, RANGE)
        End Function

        Private Function ListInvoice(ByVal InitialDate As Date, ByVal EndDate As Date, ByVal QueryType As Integer) As DataSet
            Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim dsInvoice As DataSet

            objParameters = New Collection
            AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
            AddParameter("@QueryType", DbType.Int32, QueryType, ParameterDirection.Input)
            AddParameter("@InitialDate", DbType.DateTime, InitialDate, ParameterDirection.Input)
            AddParameter("@EndDate", DbType.DateTime, EndDate, ParameterDirection.Input)
            AddParameter("@InvoiceNumber", DbType.String, Me.Number, ParameterDirection.Input)
            AddParameter("@ThirdpartyID", DbType.Int32, mintThirdParyId, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "sp_List_Invoice"
            objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then
                dsInvoice = objDatabase.Dataset
                objDatabase = Nothing
                Return dsInvoice
            Else
                Return Nothing
            End If
        End Function


        Public Function UpdateConfiguration(ByVal EconomicActivitiID As Integer,
                                      ByVal CustomerTypeId As Integer, ByVal ZoneId As Integer,
                                      ByVal SalesManID As Integer, ByVal AgentID As Integer,
                                      ByVal CustomerGroupID As Integer, ByVal CountryID As Integer,
                                      ByVal CodeDIAN As String, ByVal TravelAgencyBranchId As Integer,
                                      ByVal H_RC As Integer, ByVal H_Invoice As Integer,
                                      ByVal H_Customer As Integer, ByVal H_TA As Integer,
                                      ByVal H_FEE As Integer, ByVal H_IVA_TA As Integer,
                                      ByVal H_IVA_FEE As Integer,
                                      ByVal SubproductTA As Integer, ByVal SubProductFEE As Integer,
                                      ByVal Destination As Integer, ByVal SalesType As Integer,
                                      ByVal radioButsel As Integer, ByVal Regimen As Integer, ByVal PriceReference As Integer) As Boolean
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection
            AddParameterSp("@EconomicActivitiID", SqlDbType.Int, EconomicActivitiID)
            AddParameterSp("@CustomerTypeId", SqlDbType.Int, CustomerTypeId)
            AddParameterSp("@ZoneId", SqlDbType.Int, ZoneId)
            AddParameterSp("@SalesManID", SqlDbType.Int, SalesManID)
            AddParameterSp("@AgentID", SqlDbType.Int, AgentID)
            AddParameterSp("@CustomerGroupID", SqlDbType.Int, CustomerGroupID)
            AddParameterSp("@CountryID", SqlDbType.Int, CountryID)
            AddParameterSp("@CodeDIAN", SqlDbType.VarChar, CodeDIAN)
            AddParameterSp("@TravelAgencyBranchId", SqlDbType.Int, TravelAgencyBranchId)
            AddParameterSp("@H_RC", SqlDbType.Bit, H_RC)
            AddParameterSp("@H_Invoice", SqlDbType.Bit, H_Invoice)
            AddParameterSp("@H_Customer", SqlDbType.Bit, H_Customer)
            AddParameterSp("@H_TA", SqlDbType.Bit, H_TA)
            AddParameterSp("@H_FEE", SqlDbType.Bit, H_FEE)
            AddParameterSp("@H_IVA_TA", SqlDbType.Bit, H_IVA_TA)
            AddParameterSp("@H_IVA_FEE", SqlDbType.Bit, H_IVA_FEE)
            AddParameterSp("@SubproductTA", SqlDbType.Int, SubproductTA)
            AddParameterSp("@SubProductFEE", SqlDbType.Int, SubProductFEE)
            AddParameterSp("@Destination", SqlDbType.Int, Destination)
            AddParameterSp("@SalesType", SqlDbType.Int, SalesType)
            AddParameterSp("@PaymentsType", SqlDbType.Int, radioButsel)
            AddParameterSp("@Regimen", SqlDbType.Int, Regimen)
            AddParameterSp("@PriceReference", SqlDbType.Int, PriceReference)
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_UpdateParametersSalesOnline"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If objDatabase.ExecuteSP(oParams) Then
                Return True
            Else
                objDatabase = Nothing
                Return False
            End If

        End Function

        Public Function SaveOfficeID(ByVal Office As String) As Boolean
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection

            AddParameterSp("@OfficeID", SqlDbType.VarChar, Office)
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_InsOfficeID"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If objDatabase.ExecuteSP(oParams) Then
                Return True
            Else
                objDatabase = Nothing
                Return False
            End If

        End Function

        Public Function DeleteOfficeID(ByVal Office As String) As Boolean
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection

            AddParameterSp("@OfficeID", SqlDbType.VarChar, Office)
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_DeleteOfficeID"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If objDatabase.ExecuteSP(oParams) Then
                Return True
            Else
                objDatabase = Nothing
                Return False
            End If

        End Function

        Public Function DeleteSign(ByVal Office As String, ByVal Sign As String) As Boolean
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection

            AddParameterSp("@OfficeID", SqlDbType.VarChar, Office)
            AddParameterSp("@Sign", SqlDbType.VarChar, Sign)
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_DeleteSign"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If objDatabase.ExecuteSP(oParams) Then
                Return True
            Else
                objDatabase = Nothing
                Return False
            End If

        End Function

        Public Function SaveSign(ByVal Sign As String) As Boolean
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection

            AddParameterSp("@Sign", SqlDbType.VarChar, Sign)
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_InsSign"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If objDatabase.ExecuteSP(oParams) Then
                Return True
            Else
                objDatabase = Nothing
                Return False
            End If

        End Function

        Public Function SaveOfficeIdSign(ByVal OfficeId As String, ByVal Sign As String) As Boolean
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If
            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection
            AddParameterSp("@OfficeId", SqlDbType.VarChar, OfficeId)
            AddParameterSp("@Sign", SqlDbType.VarChar, Sign)
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_InsOfficeIDSign"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            If objDatabase.ExecuteSP(oParams) Then
                Return True
            Else
                objDatabase = Nothing
                Return False
            End If

        End Function

        Public Function ListMenu() As DataSet

            Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_LoadOfficeID"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If objDatabase.ExecuteSP() Then
                Return objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)
            End If
            objDatabase = Nothing
        End Function

        Public Function Loademarks() As DataSet

            Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_loadRemarks"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If objDatabase.ExecuteSP() Then
                Return objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)
            End If
            objDatabase = Nothing
        End Function
        Public Function ListParametersOnline() As DataSet

            Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "sp_LoadParametersOnline"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If objDatabase.ExecuteSP() Then
                Return objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)
            End If
            objDatabase = Nothing
        End Function

        Public Function ListParametersDefault() As DataSet

            Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "sp_LoadParametersDefault"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If objDatabase.ExecuteSP() Then
                Return objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)
            End If
            objDatabase = Nothing
        End Function


        Public Function ListCustomerParametersOnline() As DataSet

            Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "sp_LoadCustomerParametersOnline"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If objDatabase.ExecuteSP() Then
                Return objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)
            End If
            objDatabase = Nothing
        End Function


        Public Function ListSubMenu(ByRef OfficeId As String) As DataSet

            Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection
            AddParameterSp("@OfficeId", SqlDbType.VarChar, OfficeId)
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_LoadOfficeIDSign"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If objDatabase.ExecuteSP(oParams) Then
                Return objDatabase.Dataset
            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

        End Function


        Public Function ListPriceRegimen(ByRef Tabla As Integer) As DataSet

            Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection
            AddParameterSp("@tabla", SqlDbType.Int, Tabla)
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "sp_ListPriceRegimen"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If objDatabase.ExecuteSP(oParams) Then
                Return objDatabase.Dataset
            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

        End Function


        Private Function AddParameterSp(ByVal Name As String, ByVal Type As System.Data.SqlDbType,
                               ByVal Value As Object)

            Dim oParam As New SqlClient.SqlParameter(Name, Type)
            oParam.Value = Value
            oParams.Add(oParam)
        End Function


        Public Function ListCustomerType(ByVal param As Integer) As DataSet
            Dim objDatabase As DataBaseCompV2.clsDbOperation

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DataBaseCompV2.clsDbOperation
            oParams = New Collection


            AddParameterSp("@param", SqlDbType.Int, param)
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

            objDatabase.SPName = "sp_LoadCustomerTypeOnline"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(oParams) Then
                Return objDatabase.Dataset

            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Function 'Lista los Países

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function
    End Class
End Namespace
