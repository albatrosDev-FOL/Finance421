Imports DB_Component_V2
Public Class StablismentCommercial
    Private name As String = ""
    Private merchantNo As Decimal
    Private address As String = ""
    Private zone As String = ""
    Private country As String = ""
    Private city As String = ""
    Private isNew As String = ""
    Private type As Int32
    Private mstrUdlFileName As String = ""
    Private objParameters As Collection
    Private mintDocumentTypeID As Integer
    Private mstrDocumentNumber As String
    Private neighborhood_ As String = ""

    Public Property Name1 As String
        Get
            Return name
        End Get
        Set(value As String)
            name = value
        End Set
    End Property

    Public Property MerchantNo1 As Decimal
        Get
            Return merchantNo
        End Get
        Set(value As Decimal)
            merchantNo = value
        End Set
    End Property

    Public Property Address1 As String
        Get
            Return address
        End Get
        Set(value As String)
            address = value
        End Set
    End Property

    Public Property Zone1 As String
        Get
            Return zone
        End Get
        Set(value As String)
            zone = value
        End Set
    End Property

    Public Property Country1 As String
        Get
            Return country
        End Get
        Set(value As String)
            country = value
        End Set
    End Property

    Public Property City1 As String
        Get
            Return city
        End Get
        Set(value As String)
            city = value
        End Set
    End Property

    Public Property Type1 As Integer
        Get
            Return type
        End Get
        Set(value As Integer)
            type = value
        End Set
    End Property

    Public Property MstrUdlFileName1 As String
        Get
            Return mstrUdlFileName
        End Get
        Set(value As String)
            mstrUdlFileName = value
        End Set
    End Property

    Public Property MstrDocumentNumber1 As String
        Get
            Return mstrDocumentNumber
        End Get
        Set(value As String)
            mstrDocumentNumber = value
        End Set
    End Property

    Public Property IsNew1 As String
        Get
            Return isNew
        End Get
        Set(value As String)
            isNew = value
        End Set
    End Property

    Public Property Neighborhood As String
        Get
            Return neighborhood_
        End Get
        Set(value As String)
            neighborhood_ = value
        End Set
    End Property

    Public Function LoadByDocumentNumber(ByVal id As Integer) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.mstrUdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@id", DbType.Int32, id, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadStablishment"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            If objDatabase.Dataset.Tables(0).Rows.Count > 0 Then
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("Name")) Then Me.name = objDatabase.Dataset.Tables(0).Rows(0).Item("Name")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("MerchantNo")) Then Me.merchantNo = objDatabase.Dataset.Tables(0).Rows(0).Item("MerchantNo")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("Address")) Then Me.address = objDatabase.Dataset.Tables(0).Rows(0).Item("Address")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("Zone")) Then Me.zone = objDatabase.Dataset.Tables(0).Rows(0).Item("Zone")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("CountryID")) Then Me.country = objDatabase.Dataset.Tables(0).Rows(0).Item("CountryID")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("CityIATACode")) Then Me.city = objDatabase.Dataset.Tables(0).Rows(0).Item("CityIATACode")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("TypeID")) Then Me.type = objDatabase.Dataset.Tables(0).Rows(0).Item("TypeID")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("Neighborhood")) Then Me.neighborhood_ = objDatabase.Dataset.Tables(0).Rows(0).Item("Neighborhood")

                Return True
            End If

            Return False
        Else
            Return False

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

        objDatabase = Nothing
    End Function
    Public Function Save() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim res As Boolean = False


        If Me.mstrUdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@thid", DbType.Int32, mstrDocumentNumber, ParameterDirection.Input)
        AddParameter("@isnew", DbType.Int32, isNew, ParameterDirection.Input)
        AddParameter("@name", DbType.String, name, ParameterDirection.Input)
        AddParameter("@merchant", DbType.String, merchantNo.ToString, ParameterDirection.Input)
        AddParameter("@address", DbType.String, address, ParameterDirection.Input)
        AddParameter("@zone", DbType.String, zone, ParameterDirection.Input)
        AddParameter("@country", DbType.Int32, IIf(country.Equals(""), Nothing, country), ParameterDirection.Input)
        AddParameter("@city", DbType.String, IIf(city.Equals(""), Nothing, city), ParameterDirection.Input)
        AddParameter("@type", DbType.Int32, IIf(type > 0, type, Nothing), ParameterDirection.Input)
        AddParameter("@neigh", DbType.String, neighborhood_, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_SaveStablishment"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            res = False

        Else

            res = True


        End If

        objDatabase = Nothing
        Return res
    End Function


    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function



    Public Function validateAttributes() As Boolean
        Dim validate As Boolean = True
        If (String.IsNullOrEmpty(Me.name) Or String.IsNullOrEmpty(Me.address) Or String.IsNullOrEmpty(Me.zone) Or String.IsNullOrEmpty(Me.country) Or String.IsNullOrEmpty(Me.city) Or String.IsNullOrEmpty(Me.merchantNo.ToString) Or String.IsNullOrEmpty(Me.type.ToString) Or String.IsNullOrEmpty(Me.neighborhood_.ToString)) Then
            validate = False
        End If
        Return validate
    End Function
End Class
