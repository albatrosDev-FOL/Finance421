Imports DB_Component_V2
Imports System.Data.SqlClient
Imports System.Data.SqlDbType
Imports System

Public Class clsFeeCliente

#Region "Variables"
    Private mintID As Integer
    Private mintCustomerID As Integer
    Private mintFeeNal As Integer
    Private mintFeeInt As Integer
    Private mDateFee As Date
    Private mstrUdlFileName As String
    Private mstrNombre As String
    Private mstrApellido As String
    Private mstrDocNum As String
    Private objParameters As Collection

    Private mintFeeNalPrev As Integer
    Private mintFeeIntPrev As Integer
    Private mintFeeNalPost As Integer
    Private mintFeeIntPost As Integer

    Private mstrFeeNalPrev As String
    Private mstrFeeIntPrev As String
    Private mstrFeeNalPost As String
    Private mstrFeeIntPost As String

    'Los tipos de tiquete a los que se les puede aplicar el Fee
    Public Enum FEEType As Integer
        TKTNacional = 1
        TKTInterNacional = 2
    End Enum


#End Region

#Region "Properties"
    Public Property FeeNalPrev() As String
        Get
            Return mstrFeeNalPrev
        End Get
        Set(ByVal Value As String)
            mstrFeeNalPrev = Value
        End Set
    End Property

    Public Property FeeIntNalPrev() As String
        Get
            Return mstrFeeIntPrev
        End Get
        Set(ByVal Value As String)
            mstrFeeIntPrev = Value
        End Set
    End Property

    Public Property FeeNalPost() As String
        Get
            Return mstrFeeNalPost
        End Get
        Set(ByVal Value As String)
            mstrFeeNalPost = Value
        End Set
    End Property

    Public Property FeeIntNalPost() As String
        Get
            Return mstrFeeIntPost
        End Get
        Set(ByVal Value As String)
            mstrFeeIntPost = Value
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

    Public Property CustomerID() As Integer
        Get
            Return mintCustomerID
        End Get
        Set(ByVal Value As Integer)
            mintCustomerID = Value
        End Set
    End Property

    Public Property FeeNal() As Integer
        Get
            Return mintFeeNal
        End Get
        Set(ByVal Value As Integer)
            mintFeeNal = Value
        End Set
    End Property

    Public Property FeeInt() As Integer
        Get
            Return mintFeeInt
        End Get
        Set(ByVal Value As Integer)
            mintFeeInt = Value
        End Set
    End Property

    Public Property IdFeeNalPrev() As Integer
        Get
            Return mintFeeNalPrev
        End Get
        Set(ByVal Value As Integer)
            mintFeeNalPrev = Value
        End Set
    End Property

    Public Property IdFeeIntNalPrev() As Integer
        Get
            Return mintFeeIntPrev
        End Get
        Set(ByVal Value As Integer)
            mintFeeIntPrev = Value
        End Set
    End Property

    Public Property IdFeeNalPost() As Integer
        Get
            Return mintFeeNalPost
        End Get
        Set(ByVal Value As Integer)
            mintFeeNalPost = Value
        End Set
    End Property

    Public Property IdFeeIntNalPost() As Integer
        Get
            Return mintFeeIntPost
        End Get
        Set(ByVal Value As Integer)
            mintFeeIntPost = Value
        End Set
    End Property

    Public Property DateFee() As Date
        Get
            Return mDateFee
        End Get
        Set(ByVal Value As Date)
            mDateFee = Value
        End Set
    End Property

    Public Property Nombre() As String
        Get
            Return mstrNombre
        End Get
        Set(ByVal Value As String)
            mstrNombre = Value
        End Set
    End Property

    Public Property Apellido() As String
        Get
            Return mstrApellido
        End Get
        Set(ByVal Value As String)
            mstrApellido = Value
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

    Public Property DocumentNumber() As String
        Get
            Return mstrDocNum
        End Get
        Set(ByVal Value As String)
            mstrDocNum = Value
        End Set
    End Property

#End Region


#Region "Metodos"

    Public Function List() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCustomerFEE"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function List(ByVal objCustomerFee As FeeCliente.clsFeeCliente) As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCustomerFeeSearch"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@strDocumentNumber", DbType.String, objCustomerFee.DocumentNumber, ParameterDirection.Input)
        AddParameter("@strFirstName", DbType.String, objCustomerFee.Nombre, ParameterDirection.Input)
        AddParameter("@strLastName", DbType.String, objCustomerFee.Apellido, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function

    Public Function LoadCustomerFee() As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim dsLoadFee As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadCustomerFEE"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intCustomerID", DbType.Int32, mintCustomerID, ParameterDirection.Input)


        If objDatabase.ExecuteSP(objParameters) Then
            dsLoadFee = objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsLoadFee) Then
            If dsLoadFee.Tables(0).Rows.Count > 0 Then
                objRow = dsLoadFee.Tables(0).Rows.Item(0)
                Me.ID = objRow("ID")
                Me.DocumentNumber = objRow("DocumentNumber")
                Me.CustomerID = objRow("CustomerID")
                Me.Nombre = Trim(objRow("FirstName"))
                Me.Apellido = Trim(objRow("LastName"))
                Me.FeeNal = objRow("FeeNal")
                Me.FeeInt = objRow("FeeInt")
                Return True
            Else
                Throw New System.Exception("El cliente no tiene Fee Asignado")
                Return False
            End If
        Else
            Throw New System.Exception("El cliente no tiene Fee Asignado")
            Return False
        End If

        objDatabase = Nothing

    End Function

    Public Function LoadFee() As DataSet

        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ConfigurationFEE"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing

    End Function

    Public Function SaveItem(ByVal strUsuario As String) As Boolean

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveCustomerFEE"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@ID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@DateFee", DbType.DateTime, mDateFee, ParameterDirection.Input)
        AddParameter("@CustomerID", DbType.Int32, mintCustomerID, ParameterDirection.Input)
        AddParameter("@FeeNacional", DbType.Int32, mintFeeNal, ParameterDirection.Input)
        AddParameter("@FeeInternacional", DbType.Int32, mintFeeInt, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            objAuditoria = New LogAuditoria.clsLog
            objAuditoria.User = strUsuario
            objAuditoria.UdlFileName = Me.UdlFileName

            If mintID > 0 Then
                objAuditoria.TypeCode = 217

                Dim detalle As String
                detalle = "Cliente: " & mstrDocNum

                If mintFeeNalPrev <> mintFeeNalPost Then
                    detalle = detalle & " FeeNal: " & mstrFeeNalPrev & "/" & mstrFeeNalPost
                End If

                If mintFeeIntPrev <> mintFeeIntPost Then
                    detalle = detalle & " FeeInt: " & mstrFeeIntPrev & "/" & mstrFeeIntPost
                End If

                'objAuditoria.DocumentValue = "Cliente: " & mstrDocNum & " FeeNal: " & mintFeeNalPrev & "/" & mintFeeNalPost & " FeeInt: " & mintFeeIntPrev & "/" & mintFeeIntPost
                objAuditoria.DocumentValue = detalle

            Else
                objAuditoria.TypeCode = 222
                objAuditoria.DocumentValue = "Cliente: " & mstrDocNum & " FeeNal: " & mstrFeeNalPost & " FeeInt: " & mstrFeeIntPost
            End If

            objAuditoria.Save()
            objAuditoria = Nothing
            Return True
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter
        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Function

    'Aladino 
    'Obtiene el ID del producto FEE del cliente
    'CustomerID = Es el id del cliente
    'Type = Es el tipo de Fee del que se quiere saber el producto (Nacional, Internacional)
    Public Function GetProductFee(ByVal CustomerID As Integer, ByVal Type As Integer) As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_GetCustomerProductFee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@CustomerID", DbType.Int64, CustomerID, ParameterDirection.Input)
        AddParameter("@Type", DbType.Int32, Type, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset.Tables(0).Rows(0).Item(0)
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function


    'Aladino
    'Obtiene el Price del subproducto del cliente
    'CustomerID = Es el id del cliente
    'Type = Es el tipo de Fee del que se quiere saber el producto (Nacional, Internacional)
    Public Function GetProductCostFee(ByVal CustomerID As Integer, ByVal Type As Integer) As Decimal

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "GetProductCostFee"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@CustomerID", DbType.Int64, CustomerID, ParameterDirection.Input)
        AddParameter("@Type", DbType.Int32, Type, ParameterDirection.Input)


        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset.Tables(0).Rows(0).Item(0)
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function

    Public Function GetCustomerFeeTaxesProducts(ByVal CustomerID As Integer, ByVal Type As Integer) As DataTable

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_GetCustomerFeeTaxesByProduct"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@CustomerID", DbType.Int64, CustomerID, ParameterDirection.Input)
        AddParameter("@Type", DbType.Int32, Type, ParameterDirection.Input)


        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset.Tables(0)
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function

    Public Function GetAgencyFeeInfo() As DataTable

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_GetAgencyFeeInfo"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
       
        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset.Tables(0)
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function

    Public Function ProductFeeConfigOK(ByVal ProductID As Integer, ByVal SubProductTypeId As Integer) As Boolean
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_CheckProductFeeConfig"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@ProductID", DbType.Int32, ProductID, ParameterDirection.Input)
        AddParameter("@SubProductTypeId", DbType.Int32, SubProductTypeId, ParameterDirection.Input)
        AddParameter("@bolProductConfigOK", DbType.Boolean, 0, ParameterDirection.Output)

        objDatabase.ExecuteSP(objParameters)
        objParameter = objParameters.Item(objParameters.Count)
        If objParameter.Value = True Then
            Return True
        Else
            Return False
        End If

        objDatabase = Nothing

    End Function

#End Region

End Class
