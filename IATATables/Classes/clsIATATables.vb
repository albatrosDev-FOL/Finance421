'Autor:             Ing. Elkin Rodriguez 
'Fecha Creacion:    04/02/2004
'Proposito:         Objeto de manejo de tablas IATA
'Modificado por:    Elkin Rodriguez 
'Fecha Modificado:  27/02/2004
Imports DB_Component_V2
Imports LogAuditoria
Public Class clsIATATables

#Region "Variables"
    Private mstrTableName As String
    Private mstrIataCode As String
    Private mstrName As String
    Private mstrCountryIataCode As String
    Private mstrCountryName As String
    Private mstrMessageError As String

    Private mstrUdlFileName As String
    Private objParameters As Collection
#End Region

#Region "Properties"
    Public Property TableName() As String
        Get
            Return mstrTableName
        End Get
        Set(ByVal Value As String)
            mstrTableName = Value
        End Set
    End Property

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

#Region "Methods"

    
    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strTableName", DbType.String, mstrTableName, ParameterDirection.Input)
        AddParameter("@strCountryIATACode", DbType.String, mstrCountryIataCode, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListIATATable"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsCities As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strTableName", DbType.String, mstrTableName, ParameterDirection.Input)
        AddParameter("@strIATACode", DbType.String, mstrIataCode, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadIATATable"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsCities = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsCities) Then
            If dsCities.Tables(0).Rows.Count <> 0 Then
                objRow = dsCities.Tables(0).Rows.Item(0)
                Me.IataCode = objRow.Item("IataCode")
                Me.Name = objRow.Item("Name")
                Me.CountryIataCode = objRow.Item("CountryIataCode")
                'Me.CountryName = objRow.Item("CountryName")

                Return True
            Else
                Throw New System.Exception("No Hay existe ese aeropuerto")
                Return False

            End If
        Else
            Return False
        End If
    End Function

    Public Function Save() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strTableName", DbType.String, mstrTableName, ParameterDirection.Input)
        AddParameter("@strIataCode", DbType.String, mstrIataCode, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
        AddParameter("@strCountryIataCode", DbType.String, mstrCountryIataCode, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveIATATable"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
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

#End Region

End Class
