Imports DB_Component_V2

'Autor:             Ing. Daniel Torres De Janón
'Fecha Creacion:    04/02/2004
'Proposito:         Objeto de manejo de la tabla de Ciudades
'Modificado por:    
'Fecha Modificado:  

Public Class clsCities

#Region "Variables"
    Private mstrIataCode As String
    Private mstrName As String
    Private mstrCountryIataCode As String
    Private decPercentaje As Decimal
    Private decBase As Decimal
    Private strSearchCity As String
    Private decOptionbusca As Decimal

    Private mstrMessageError As String
    Private mstrUdlFileName As String
    Private objParameters As Collection

    Private mintCountryID As Integer

    Private mstrInitialIataCode As String
    Private mstrFinalIataCode As String
    Private mboolIsNew As Boolean


#End Region

#Region "Properties"

    Public Property IsNewCity() As Boolean
        Get
            Return mboolIsNew
        End Get
        Set(ByVal Value As Boolean)
            mboolIsNew = Value
        End Set
    End Property

    Public Property InitialIataCode() As String
        Get
            Return mstrInitialIataCode
        End Get
        Set(ByVal Value As String)
            mstrInitialIataCode = Value
        End Set
    End Property 'Código Iata de la ciudad Inicial

    Public Property FinalIataCode() As String
        Get
            Return mstrFinalIataCode
        End Get
        Set(ByVal Value As String)
            mstrFinalIataCode = Value
        End Set
    End Property 'Código Iata de la ciudad Final

    Public Property Busqueda() As String
        Get
            Return strSearchCity
        End Get
        Set(ByVal Value As String)
            strSearchCity = Value
        End Set
    End Property
    Public Property IataCode() As String
        Get
            Return mstrIataCode
        End Get
        Set(ByVal Value As String)
            mstrIataCode = Value
        End Set
    End Property 'Código Iata de la ciudad
    Public Property optbusca() As Decimal
        Get
            Return decOptionbusca
        End Get
        Set(ByVal Value As Decimal)
            decOptionbusca = Value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return mstrName
        End Get
        Set(ByVal Value As String)
            mstrName = Value
        End Set
    End Property 'Nombre de la ciudad

    Public Property CountryIataCode() As String
        Get
            Return mstrCountryIataCode
        End Get
        Set(ByVal Value As String)
            mstrCountryIataCode = Value
        End Set
    End Property 'Código Iata del país

    Public Property CountryID() As Integer
        Get
            Return mintCountryID
        End Get
        Set(ByVal Value As Integer)
            mintCountryID = Value
        End Set
    End Property 'Código ID del país
    Public Property Percentaje() As Decimal
        Get
            Return decPercentaje
        End Get
        Set(ByVal Value As Decimal)
            decPercentaje = Value
        End Set
    End Property
    Public Property Base() As Decimal
        Get
            Return decBase
        End Get
        Set(ByVal Value As Decimal)
            decBase = Value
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
    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        'If Len(Me.CountryIataCode) = 0 Then
        '    Throw New System.Exception("Falta establecer la propiedad del código IATA del país")
        'End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@strCountryIataCode", DbType.String, mstrCountryIataCode, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCities"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function 'Lista las ciudades

    Public Function ListByCountry() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intCountryID", DbType.Int16, mintCountryID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_ListCitiesByCountry"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function 'Lista las ciudades por pais

    Public Function LoadCodeDANE() As String
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@strIataCode", DbType.String, mstrIataCode, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LoadCodeDANE"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            If objDatabase.Dataset.Tables(0).Rows.Count > 0 Then
                Return objDatabase.Dataset.Tables(0).Rows(0).Item("DANECode")
            Else
                Return String.Empty
            End If
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListByBranch() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        objDatabase.UDLFile = "BackOffice.udl"
        objDatabase.SPName = "Sp_ListCitiesByBranch"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If



    End Function 'Lista las ciudades agrupadas por sucursal

    Public Function Search() As Boolean

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@txtBusca", DbType.String, strSearchCity, ParameterDirection.Input)
        AddParameter("@optionBusca", DbType.Decimal, decOptionbusca, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnection\" & mstrUdlFileName
        objDatabase.SPName = "Sp_searchcity"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset


        'If objDatabase.ExecuteSP(objParameters) Then

        ''Return objDatabase.Dataset
        ''dsCities = objDatabase.Dataset

        ' Else
        '    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        '     Return False
        ' End If

        objDatabase = Nothing

    End Function 'Carga una ciudad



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

        AddParameter("@strIataCode", DbType.String, mstrIataCode, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadCities"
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
                Me.Percentaje = objRow.Item("Percentaje")
                Me.Base = objRow.Item("Base")

                Return True
            Else
                Throw New System.Exception("No Hay existe ese aeropuerto")
                Return False

            End If
        Else
            Return False
        End If
    End Function 'Carga una ciudad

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

        'AddParameter("@strIataCode", DbType.String, mstrIataCode, ParameterDirection.Input)
        AddParameter("@strInitialIataCode", DbType.String, mstrInitialIataCode, ParameterDirection.Input)
        AddParameter("@strFinalIataCode", DbType.String, mstrFinalIataCode, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
        AddParameter("@strCountryIataCode", DbType.String, mstrCountryIataCode, ParameterDirection.Input)
        AddParameter("@decPercentaje", DbType.Decimal, decPercentaje, ParameterDirection.Input)
        AddParameter("@decBase", DbType.Decimal, decBase, ParameterDirection.Input)
        AddParameter("@isNewCity", DbType.Boolean, mboolIsNew, ParameterDirection.Input)
        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveCities"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        Else
            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)

            If objParameter.Value = 1 Then
                objAuditoria.DocumentValue = Me.IataCode
                objAuditoria.TypeCode = 58
                objAuditoria.User = strUsuario

            Else
                objAuditoria.DocumentValue = Me.IataCode
                objAuditoria.TypeCode = 57
                objAuditoria.User = strUsuario
            End If

            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()

            Return True

            objAuditoria = Nothing
            Return True
        End If

        objDatabase = Nothing
    End Function 'Graba la ciudad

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
