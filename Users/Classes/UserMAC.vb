Imports DB_Component_V2

Public Class UserMAC

#Region "Variables"

    Private mintUserId As Integer
    Private mintTravelAgyBranchId As Integer
    Private mstrMAC As String
    Private mstrUsuario As String
    Private mstrSucursal As String
    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private mstrMensaje As String
    Private mintBandera As Integer

#End Region


#Region "Properties"

    Public Property Bandera() As Integer
        Get
            Return mintBandera
        End Get
        Set(ByVal Value As Integer)
            mintBandera = Value
        End Set
    End Property


    Public Property Mensaje() As String
        Get
            Return mstrMensaje
        End Get
        Set(ByVal Value As String)
            mstrMensaje = Value
        End Set
    End Property


    Public Property Usuario() As String
        Get
            Return mstrUsuario
        End Get
        Set(ByVal Value As String)
            mstrUsuario = Value
        End Set
    End Property

    Public Property Sucursal() As String
        Get
            Return mstrSucursal
        End Get
        Set(ByVal Value As String)
            mstrSucursal = Value
        End Set
    End Property

    Public Property UserId() As Integer
        Get
            Return mintUserId
        End Get
        Set(ByVal Value As Integer)
            mintUserId = Value
        End Set
    End Property

    Public Property TravelAgyBranchId() As Integer
        Get
            Return mintTravelAgyBranchId
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgyBranchId = Value
        End Set
    End Property

    Public Property MAC() As String
        Get
            Return mstrMAC
        End Get
        Set(ByVal Value As String)
            mstrMAC = Value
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


    Public Function ListUsuario() As DataSet

        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@strUsuario", DbType.String, mstrUsuario, ParameterDirection.Input)
        AddParameter("@intTravelAgyBranchId", DbType.Int32, mintTravelAgyBranchId, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_ListUsuarioMAC"
        If objDatabase.ExecuteSP(objParameters) = True Then
            Return objDatabase.Dataset

        Else
            Return Nothing
        End If

        objDatabase = Nothing

    End Function


    Public Function ListSucursal() As DataSet

        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@strSucursal", DbType.String, mstrSucursal, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_ListSucursalMAC"
        If objDatabase.ExecuteSP(objParameters) = True Then
            Return objDatabase.Dataset

        Else
            Return Nothing
        End If

        objDatabase = Nothing

    End Function


    Public Function List() As DataSet

        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@strUsuario", DbType.String, mstrUsuario, ParameterDirection.Input)
        AddParameter("@strSucursal", DbType.String, mstrSucursal, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_ListUserMAC"
        If objDatabase.ExecuteSP(objParameters) = True Then
            Return objDatabase.Dataset

        Else
            Return Nothing
        End If

        objDatabase = Nothing

    End Function


    Public Function Save(ByVal strUsuario As String) As Boolean

        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        AddParameter("@intUserId", DbType.Int32, mintUserId, ParameterDirection.Input)
        AddParameter("@intTravelAgyBranchId", DbType.Int32, mintTravelAgyBranchId, ParameterDirection.Input)
        AddParameter("@strMAC", DbType.String, mstrMAC, ParameterDirection.Input)
        AddParameter("@intBandera", DbType.Int32, mintBandera, ParameterDirection.InputOutput)
        AddParameter("@cant", DbType.Int32, 0, ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveUserMAC"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        Else

            If objParameters.Item(4).Value = 7 Then

                Me.Mensaje = "Usuario ya tiene Dirección MAC para esta sucursal"

            Else

                objAuditoria = New LogAuditoria.clsLog

                objParameter = objParameters.Item(objParameters.Count)

                If objParameter.Value = 0 Then          'REGISTRO NUEVO
                    objAuditoria.DocumentValue = mintUserId.ToString & " " & mstrMAC
                    objAuditoria.TypeCode = 230                 'Creación Dirección MAC
                    objAuditoria.User = strUsuario
                    Me.Mensaje = "Dirección MAC guardada"

                Else
                    objAuditoria.DocumentValue = mintUserId.ToString & " " & mstrMAC
                    objAuditoria.TypeCode = 231                 'Modificación Dirección MAC
                    objAuditoria.User = strUsuario
                    Me.Mensaje = "Dirección MAC modificada"
                End If

                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.Save()

                Return True

                objAuditoria = Nothing

            End If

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

#End Region


End Class
