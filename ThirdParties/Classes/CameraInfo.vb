Public Class CameraInfo
    Private name As String = ""
    Private merchant As String = ""
    Private zone As String = ""
    Private address As String = ""
    Private neighborhood As String = ""
    Private country As String = ""
    Private city As String = ""
    Private isNew As String = ""
    Private mstrUdlFileName As String = ""
    Private objParameters As Collection

    Private mstrThirdPartyID As String

    Public Property Name1 As String
        Get
            Return name
        End Get
        Set(value As String)
            name = value
        End Set
    End Property

    Public Property Merchant1 As String
        Get
            Return merchant
        End Get
        Set(value As String)
            merchant = value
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

    Public Property Address1 As String
        Get
            Return address
        End Get
        Set(value As String)
            address = value
        End Set
    End Property

    Public Property Neighborhood1 As String
        Get
            Return neighborhood
        End Get
        Set(value As String)
            neighborhood = value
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

    Public Property MstrUdlFileName1 As String
        Get
            Return mstrUdlFileName
        End Get
        Set(value As String)
            mstrUdlFileName = value
        End Set
    End Property

    Public Property MstrThirdPartyID1 As String
        Get
            Return mstrThirdPartyID
        End Get
        Set(value As String)
            mstrThirdPartyID = value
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

    Public Function LoadByDocumentNumber(ByVal id As Integer) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.mstrUdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@id", DbType.Int32, id, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadCameraInfo"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            If objDatabase.Dataset.Tables(0).Rows.Count > 0 Then
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("Name_Business")) Then Me.name = objDatabase.Dataset.Tables(0).Rows(0).Item("Name_Business")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item("MerchantNo")) Then Me.merchant = objDatabase.Dataset.Tables(0).Rows(0).Item("MerchantNo")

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
        AddParameter("@thid", DbType.Int32, mstrThirdPartyID, ParameterDirection.Input)
        AddParameter("@isnew", DbType.Int32, isNew, ParameterDirection.Input)
        AddParameter("@name", DbType.String, name, ParameterDirection.Input)
        AddParameter("@merchant", DbType.Decimal, IIf(merchant.Equals(""), 0, merchant), ParameterDirection.Input)




        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_SaveCameraInfo"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            res = False

        Else

            Res = True


        End If

        objDatabase = Nothing
        Return Res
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
        If (String.IsNullOrEmpty(Me.name) Or String.IsNullOrEmpty(Me.merchant)) Then
            validate = False
        End If
        Return validate
    End Function
End Class
