Imports DB_Component_V2

'Author:          Ing. Daniel Torres
'Creation Date:   02/03/2004
'Purpose:         Clases que guarda toda la información de los ID de Empleados
'Modified By:    
'Update Date:  

Public Class clsEmployeeID
#Region "Variables"
    Private mintID As Integer
    Private mintCustomerID As Integer
    Private mstrCustomerName As String
    Private mstrCustomerEmployeeID As String
    Private mstrName As String
    Private mbooInactivo As Boolean
    Private mensaje As String

    Private mstrMessageError As String
    Private mstrUdlFileName As String
    Private objParameters As Collection
#End Region

#Region "Properties"

    Public Property Inactivo() As Boolean
        Get
            Return mbooInactivo
        End Get
        Set(ByVal Value As Boolean)
            mbooInactivo = Value
        End Set
    End Property

    Public Property ID() As Integer
        Get
            Return mintID
        End Get
        Set(ByVal Value As Integer)
            mintID = Value
        End Set
    End Property 'Consecutivo del Empleado

    Public Property CustomerID() As Integer
        Get
            Return mintCustomerID
        End Get
        Set(ByVal Value As Integer)
            mintCustomerID = Value
        End Set
    End Property 'ID del Cliente

    Public Property CustomerName() As String
        Get
            Return mstrCustomerName
        End Get
        Set(ByVal Value As String)
            mstrCustomerName = Value
        End Set
    End Property 'Nombre Cliente

    Public Property CustomerEmployeeID() As String
        Get
            Return mstrCustomerEmployeeID
        End Get
        Set(ByVal Value As String)
            mstrCustomerEmployeeID = Value
        End Set
    End Property 'Código del Empleado

    Public Property Name() As String
        Get
            Return mstrName
        End Get
        Set(ByVal Value As String)
            mstrName = Value
        End Set
    End Property 'Descripción del Empleado

    Public Property UdlFileName() As String
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
        End Set
    End Property 'Archivo donde se encuentra la ruta de la base de datos

    Public Property MessageError() As String
        Get
            Return mstrMessageError
        End Get
        Set(ByVal Value As String)
            mstrMessageError = Value
        End Set
    End Property 'Message de error

#End Region

#Region "Methods"
    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intCustomerID", DbType.Int32, CustomerID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCustomersEmployeeID"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Lista los ID de Empleados por cliente

    Public Function ListAll() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intCustomerID", DbType.Int32, CustomerID, ParameterDirection.Input)
        AddParameter("@ShowAll", DbType.Boolean, True, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCustomersEmployeeID"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Lista los ID de Empleados por cliente



    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadCustomerEmployeeID"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Me.ID = objDatabase.Dataset.Tables(0).Rows(0).Item("ID")
            Me.CustomerID = objDatabase.Dataset.Tables(0).Rows(0).Item("CustomerID")
            Me.CustomerName = objDatabase.Dataset.Tables(0).Rows(0).Item("CustomerName")
            Me.CustomerEmployeeID = objDatabase.Dataset.Tables(0).Rows(0).Item("CustomerEmployeeID")
            Me.Name = objDatabase.Dataset.Tables(0).Rows(0).Item("Name")
            Me.Inactivo = objDatabase.Dataset.Tables(0).Rows(0).Item("Inactivo")

            Return True
        Else
            Return False

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function 'Carga la información de una Razón de viaje

    Public Function Save(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@intCustomerID", DbType.Int32, mintCustomerID, ParameterDirection.Input)
        AddParameter("@strCustomerEmployeeID", DbType.String, mstrCustomerEmployeeID, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
        AddParameter("@Inactivo", DbType.Boolean, mbooInactivo, ParameterDirection.Input)
        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveCustomerEmployeeID"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        Else

            If mbooInactivo Then
                mensaje = " Inactivo"
            Else
                mensaje = ""
            End If

            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)

            If objParameter.Value = 1 Then
                objAuditoria.DocumentValue = Me.CustomerEmployeeID + mensaje
                objAuditoria.TypeCode = 75
                objAuditoria.User = strUsuario

            Else
                objAuditoria.DocumentValue = Me.CustomerEmployeeID + mensaje
                objAuditoria.TypeCode = 74
                objAuditoria.User = strUsuario
            End If

            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()
            Return True

            objAuditoria = Nothing
        End If
        objDatabase = Nothing
    End Function 'Graba la información de la razón de Viaje

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function

#End Region
End Class
