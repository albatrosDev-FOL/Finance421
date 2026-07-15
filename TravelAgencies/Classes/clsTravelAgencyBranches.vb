'Author:         ELIZABETH GONZALEZ
'Creation Date:  02/11/2004
'Purpose:        Travel Agencies table
'Modified By:    
'Update Date:  

Imports DB_Component_V2

Public Class clsTravelAgencyBranches

#Region "Variables"
    Private mintID As Integer
    Private mstrName As String
    Private mstrAddress As String
    Private mstrPhone As String
    Private mstrMobile As String
    Private mstrEmail As String
    Private mstrPOBox As String
    Private mstrWebPage As String
    Private mstrFax As String
    Private mintAgencyID As Integer
    Private mintCompanyID As Integer
    Private mstrCityIataCode As String
    Private mintIataCode As Integer
    Private mstrAmadeusOfficeID As String
    Private mintCostCenter As Integer
    Private mintDecimales As Integer
    Private mintTraza As Integer
    Private mblnIsPrincipal As Boolean
    Private mblnIsNew As Boolean
    Private mblnUEN As Boolean
    Private mstrUdlFileName As String
    Private mstrudlFileNameAut As String
    Private mblnMapCustomers As Boolean
    Private mblnMapSuppliers As Boolean
    Private mblnMapEmployees As Boolean
    Private mblnMapDocuments As Boolean
    Private mintReferenceBranchID As Integer

    Private objParameters As Collection

    'Manejo de Fee por Cliente
    'Variable que almacena el boolean de si maneja Fee por cliente automatico o no... 
    Private mBolFee As Boolean

#End Region

#Region "Properties"

    Public Property ActivarTraza() As Integer
        Get
            Return mintTraza
        End Get
        Set(ByVal Value As Integer)
            mintTraza = Value
        End Set
    End Property
    Public Property Decimales() As Integer
        Get
            Return mintDecimales
        End Get
        Set(ByVal Value As Integer)
            mintDecimales = Value
        End Set
    End Property

    Public Property FeeAutomatic() As Boolean
        Get
            Return mBolFee
        End Get
        Set(ByVal Value As Boolean)
            mBolFee = Value
        End Set
    End Property

    Public Property ID() As Integer
        Get
            Return mintID
        End Get
        Set(ByVal Value As Integer)
            mintID = Value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return mstrName
        End Get
        Set(ByVal Value As String)
            mstrName = Value
        End Set
    End Property

    Public Property Address() As String
        Get
            Return mstrAddress
        End Get
        Set(ByVal Value As String)
            mstrAddress = Value
        End Set
    End Property

    Public Property Phone() As String
        Get
            Return mstrPhone
        End Get
        Set(ByVal Value As String)
            mstrPhone = Value
        End Set
    End Property

    Public Property Mobile() As String
        Get
            Return mstrMobile
        End Get
        Set(ByVal Value As String)
            mstrMobile = Value
        End Set
    End Property

    Public Property Email() As String
        Get
            Return mstrEmail
        End Get
        Set(ByVal Value As String)
            mstrEmail = Value
        End Set
    End Property

    Public Property POBox() As String
        Get
            Return mstrPOBox
        End Get
        Set(ByVal Value As String)
            mstrPOBox = Value
        End Set
    End Property

    Public Property WebPage() As String
        Get
            Return mstrWebPage
        End Get
        Set(ByVal Value As String)
            mstrWebPage = Value
        End Set
    End Property

    Public Property Fax() As String
        Get
            Return mstrFax
        End Get
        Set(ByVal Value As String)
            mstrFax = Value
        End Set
    End Property

    Public Property AgencyID() As Integer
        Get
            Return mintAgencyID
        End Get
        Set(ByVal Value As Integer)
            mintAgencyID = Value
        End Set
    End Property

    Public Property CompanyID() As Integer
        Get
            Return mintCompanyID
        End Get
        Set(ByVal Value As Integer)
            mintCompanyID = Value
        End Set
    End Property

    Public Property CityIataCode() As String
        Get
            Return mstrCityIataCode
        End Get
        Set(ByVal Value As String)
            mstrCityIataCode = Value
        End Set
    End Property

    Public Property IataCode() As Integer
        Get
            Return mintIataCode
        End Get
        Set(ByVal Value As Integer)
            mintIataCode = Value
        End Set
    End Property

    Public Property AmadeusOfficeID() As String
        Get
            Return mstrAmadeusOfficeID
        End Get
        Set(ByVal Value As String)
            mstrAmadeusOfficeID = Value
        End Set
    End Property



    Public Property CostCenter() As Integer
        Get
            Return mintCostCenter
        End Get
        Set(ByVal Value As Integer)
            mintCostCenter = Value
        End Set
    End Property

    Public Property IsPrincipal() As Boolean
        Get
            Return mblnIsPrincipal
        End Get
        Set(ByVal Value As Boolean)
            mblnIsPrincipal = Value
        End Set
    End Property


    Public Property UEN() As Boolean
        Get
            Return mblnUEN
        End Get
        Set(ByVal Value As Boolean)
            mblnUEN = Value
        End Set
    End Property

    Public Property IsNew() As Boolean
        Get
            Return mblnIsNew
        End Get
        Set(ByVal Value As Boolean)
            mblnIsNew = Value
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
    Public Property UdlFileNameAut() As String
        Get
            Return mstrudlFileNameAut
        End Get
        Set(ByVal Value As String)
            mstrudlFileNameAut = Value
        End Set
    End Property
    Public Property MapCustomers() As Boolean
        Get
            Return mblnMapCustomers
        End Get
        Set(ByVal Value As Boolean)
            mblnMapCustomers = Value
        End Set
    End Property
    Public Property MapSuppliers() As Boolean
        Get
            Return mblnMapSuppliers
        End Get
        Set(ByVal Value As Boolean)
            mblnMapSuppliers = Value
        End Set
    End Property
    Public Property MapEmployees() As Boolean
        Get
            Return mblnMapEmployees
        End Get
        Set(ByVal Value As Boolean)
            mblnMapEmployees = Value
        End Set
    End Property
    Public Property MapDocuments() As Boolean
        Get
            Return mblnMapDocuments
        End Get
        Set(ByVal Value As Boolean)
            mblnMapDocuments = Value
        End Set
    End Property
    Public Property ReferenceBranchID() As Integer
        Get
            Return mintReferenceBranchID
        End Get
        Set(ByVal Value As Integer)
            mintReferenceBranchID = Value
        End Set
    End Property

#End Region

#Region "Methods"
    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intAgencyID", DbType.Int32, mintAgencyID, ParameterDirection.Input)
        AddParameter("@intCountableCompanyID", DbType.Int32, mintCompanyID, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListAgencyBranches"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListBranchByIATACode() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@CityIataCode", DbType.String, mstrCityIataCode, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_ListBranchByCityIATACode"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function


    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsAgencies As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadAgencyBranch"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsAgencies = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsAgencies) Then
            If dsAgencies.Tables(0).Rows.Count <> 0 Then
                objRow = dsAgencies.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.Name = objRow.Item("Name")
                Me.Address = objRow.Item("Address")
                Me.Phone = objRow.Item("Phone")
                Me.Mobile = objRow.Item("Mobile")
                Me.Email = objRow.Item("Email")
                Me.POBox = objRow.Item("POBox")
                Me.WebPage = objRow.Item("WebPage")
                Me.Fax = objRow.Item("Fax")
                Me.AgencyID = objRow.Item("AgencyID")
                Me.CompanyID = objRow.Item("CompanyID")
                Me.CityIataCode = objRow.Item("CityIataCode")
                Me.IataCode = objRow.Item("IataCode")
                Me.AmadeusOfficeID = objRow.Item("AmadeusOfficeID")
                Me.CostCenter = objRow.Item("CostCenter")
                Me.IsPrincipal = objRow.Item("IsPrincipal")
                Me.UEN = dsAgencies.Tables(4).Rows(0).Item(0)
                If dsAgencies.Tables(1).Rows.Count <> 0 Then
                    Me.FeeAutomatic = dsAgencies.Tables(1).Rows(0).Item(0)
                    'Return True
                Else
                    Throw New System.Exception("la Agencia NO tiene configurada la opción de manejo del Fee.")
                    Return False
                End If


                If dsAgencies.Tables(3).Rows.Count <> 0 Then
                    Me.ActivarTraza = dsAgencies.Tables(3).Rows(0).Item(0)
                End If

                If dsAgencies.Tables(2).Rows.Count <> 0 Then
                    Me.Decimales = dsAgencies.Tables(2).Rows(0).Item(0)
                    Return True
                Else
                    'Throw New System.Exception("la Agencia NO tiene configurada la opción de manejo del Fee.")
                    Return False
                End If

                'Return True

            Else
                Throw New System.Exception("This travel agency branch doesn't exist")
                Return False
            End If
        Else
            Return False
        End If





    End Function

    Public Function Save() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objDatabase1 As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim blnBackOffice As Boolean
        Dim blnAutentication As Boolean
        Dim intBranchID As Integer

        If Me.UdlFileName = "" Or Me.UdlFileNameAut = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase1 = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase1.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrudlFileNameAut

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objParameters = New Collection

                AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
                AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
                AddParameter("@strAddress", DbType.String, mstrAddress, ParameterDirection.Input)
                AddParameter("@strPhone", DbType.String, mstrPhone, ParameterDirection.Input)
                AddParameter("@strMobile", DbType.String, mstrMobile, ParameterDirection.Input)
                AddParameter("@strEmail", DbType.String, mstrEmail, ParameterDirection.Input)
                AddParameter("@strPOBox", DbType.String, mstrPOBox, ParameterDirection.Input)
                AddParameter("@strWebPage", DbType.String, mstrWebPage, ParameterDirection.Input)
                AddParameter("@strFax", DbType.String, mstrFax, ParameterDirection.Input)
                AddParameter("@intAgencyID", DbType.Int32, mintAgencyID, ParameterDirection.Input)
                AddParameter("@intCountableCompanyID", DbType.Int32, mintCompanyID, ParameterDirection.Input)
                AddParameter("@strCityIataCode", DbType.String, mstrCityIataCode, ParameterDirection.Input)
                AddParameter("@intIataCode", DbType.Int32, mintIataCode, ParameterDirection.Input)
                AddParameter("@strAmadeusOfficeID", DbType.String, mstrAmadeusOfficeID, ParameterDirection.Input)
                AddParameter("@intCostCenter", DbType.Int32, mintCostCenter, ParameterDirection.Input)
                AddParameter("@blnIsPrincipal", DbType.Boolean, mblnIsPrincipal, ParameterDirection.Input)
                AddParameter("@blnMapCustomers", DbType.Boolean, mblnMapCustomers, ParameterDirection.Input)
                AddParameter("@blnMapSuppliers", DbType.Boolean, mblnMapSuppliers, ParameterDirection.Input)
                AddParameter("@blnMapEmployees", DbType.Boolean, mblnMapEmployees, ParameterDirection.Input)
                AddParameter("@blnMapDocuments", DbType.Boolean, mblnMapDocuments, ParameterDirection.Input)
                AddParameter("@intReferenceBranchID", DbType.Int32, mintReferenceBranchID, ParameterDirection.Input)
                AddParameter("@blnNew", DbType.Boolean, mblnIsNew, ParameterDirection.Input)

                objDatabase.SPName = "sp_SaveAgencyBranch"
                blnBackOffice = objDatabase.ExecuteSP_Tx(objParameters, True)
                'objParameter = objParameters.Item(objParameters.Count)
                'intBranchID = objParameter.Value


                If blnBackOffice = True Then
                    If objDatabase1.OpenCx_Tx() Then
                        objDatabase1.BeginTrans()
                        Try
                            objParameters = Nothing
                            objParameters = New Collection

                            AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
                            AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
                            AddParameter("@strIataCode", DbType.Int32, CStr(mintIataCode), ParameterDirection.Input)
                            AddParameter("@intAgencyID", DbType.Int32, mintAgencyID, ParameterDirection.Input)

                            objDatabase1.SPName = "sp_SaveTABranch"
                            objDatabase1.InsertParameters = objParameters
                            blnAutentication = objDatabase1.ExecuteSP_Tx(objParameters, True)

                            If blnAutentication = True Then
                                objDatabase.CommmitTrans()
                                objDatabase1.CommmitTrans()
                            End If
                        Catch ex As Exception
                            objDatabase1.RollBackTrans()
                            objDatabase.RollBackTrans()

                            Throw New System.Exception("No se pudo guardar la Sucursal " + ex.ToString)
                            Return False
                        Finally
                            objDatabase1.CloseCx_Tx()

                            objDatabase1 = Nothing
                        End Try
                    End If
                Else
                    objDatabase.RollBackTrans()
                    objDatabase.CloseCx_Tx()
                    objDatabase = Nothing
                End If
            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("No se pudo guardar la Sucursal " + ex.ToString)
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If
    End Function

    Public Function Principal(ByRef intExist As Integer) As Integer

        Dim intPrincipal As Integer
        Dim objParameter As SqlClient.SqlParameter

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation


        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@Exist", DbType.Int32, False, ParameterDirection.Output)
        AddParameter("@Principal", DbType.Int32, False, ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_Isprincipal"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then

            objParameter = objParameters.Item(1)
            intPrincipal = objParameter.Value
            objParameter = objParameters.Item(2)
            intExist = objParameter.Value

            Return intPrincipal


        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        objDatabase = Nothing

    End Function
    Public Function listTreavelInfo() As DataSet
        Dim result As New DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation


        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Exit Function
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadTravelAgyBranches"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then



            result = objDatabase.Dataset


        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)

        End If
        objDatabase = Nothing
        Return result
    End Function
    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function

    Public Function ListTypeStablismentType() As DataSet
        Dim result As New DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation


        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Exit Function
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_ListStablismentType"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then



            result = objDatabase.Dataset


        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)

        End If
        objDatabase = Nothing
        Return result
    End Function

    Public Function ValidateEnabledElectronicBilling() As Boolean
        Dim result As Boolean
        Try
            Dim supplier As Integer = 0
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = "BackOffice.udl"
            odb.SPName = "FE_GetEnabledElectronicBilling"
            odb.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            odb.ExecuteSP()
            Dim dsdatos As New DataSet
            dsdatos = odb.Dataset

            If Not IsNothing(dsdatos)
                If dsdatos.Tables.Count > 0
                    If dsdatos.Tables(0).Rows.Count > 0
                        result = Convert.ToBoolean(dsdatos.Tables(0).Rows(0)("HandleEB"))
                    End If
                End If
            End If
            Return result
        Catch ex As Exception
            'MsgBox(ex.Message)
            Throw ex
            'Return False
        End Try
    End Function

#End Region
End Class

