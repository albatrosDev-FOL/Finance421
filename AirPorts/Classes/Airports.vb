'Autor:             Ing. Daniel Torres De Janón
'Fecha Creacion:    04/02/2004
'Proposito:         Objeto de manejo de la tabla de aeropuertos
'Modificado por:    
'Fecha Modificado:  

Public Class clsAirports

#Region "Variables"
    Private mstrIataCode As String
    Private mstrName As String
    Private mstrCountryIataCode As String
    Private mstrCountryName As String
    Private mstrMessageError As String

    Private mstrUdlFileName As String
    Private objParameters As Collection
#End Region

#Region "Properties"
    Public Property IataCode() As String
        Get
            Return mstrIataCode
        End Get
        Set(ByVal Value As String)
            mstrIataCode = Value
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

    Public Property CountryIataCode() As String
        Get
            Return mstrCountryIataCode
        End Get
        Set(ByVal Value As String)
            mstrCountryIataCode = Value
        End Set
    End Property

    Public Property CountryName() As String
        Get
            Return mstrCountryName
        End Get
        Set(ByVal Value As String)
            mstrCountryName = Value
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

#Region "Methodos"
    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsAirPort As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strIataCode", DbType.String, mstrIataCode, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadAirPort"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset



        If objDatabase.ExecuteSP(objParameters) Then
            dsAirPort = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

    If Not IsNothing(dsAirPort) Then
      If dsAirPort.Tables(0).Rows.Count <> 0 Then
        objRow = dsAirPort.Tables(0).Rows.Item(0)
        Me.IataCode = objRow.Item("IataCode")
        Me.Name = objRow.Item("Name")
        Me.CountryIataCode = objRow.Item("CountryIataCode")
        Me.CountryName = objRow.Item("CountryName")
        Return True
      Else
        Throw New System.Exception("No existe ese aeropuerto")
        Return False

      End If
    Else
      Return False

    End If
    End Function

    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strCountryIataCode", DbType.String, mstrCountryIataCode, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, Me.Name, ParameterDirection.Input)
        AddParameter("@strCodeIATA", DbType.String, mstrIataCode, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListAirPort"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function Save(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strIataCode", DbType.String, mstrIataCode, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
        AddParameter("@strCountryIataCode", DbType.String, mstrCountryIataCode, ParameterDirection.Input)
        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveAirPorts"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else

            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)

            If objParameter.Value = 1 Then
                objAuditoria.DocumentValue = Me.IataCode
                objAuditoria.TypeCode = 52
                objAuditoria.User = strUsuario

            Else
                objAuditoria.DocumentValue = Me.IataCode
                objAuditoria.TypeCode = 51
                objAuditoria.User = strUsuario
            End If

            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()

            Return True

            objAuditoria = Nothing
        End If

        objDatabase = Nothing
    End Function

    Public Function ValidateExistAirPort() As Boolean
        Dim i As Integer
        Dim objParameter As SqlClient.SqlParameter
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsAirPorts As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strIataCode", DbType.String, mstrIataCode, ParameterDirection.Input)
        AddParameter("@intExistAirPort", DbType.Int32, 0, ParameterDirection.Output)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ExistAirPort"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else

            objParameter = objParameters.Item(objParameters.Count)

            If objParameter.Value = 1 Then

                Return True ' si existe
            Else
                Return False ' no existe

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
