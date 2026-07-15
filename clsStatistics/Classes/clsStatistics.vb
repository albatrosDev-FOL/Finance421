Public Class clsStatistics

#Region "Variables"
    Private mintTravelAgencyID As Integer 'Identificación de la Agencia
    Private mstrTravelAgencyName As String

    Private mdatInitialDate As Date
    Private mdatFinalDate As Date

    Private mintMonth As Integer
    Private mintYear As Integer

    Private mstrUdlFileName As String
    Private objParameters As Collection
#End Region

#Region "Properties"

    Public Property TravelAgencyID() As Integer
        Get
            Return mintTravelAgencyID
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyID = Value
        End Set
    End Property

    Public Property TravelAgencyName() As String
        Get
            Return mstrTravelAgencyName
        End Get
        Set(ByVal Value As String)
            mstrTravelAgencyName = Value
        End Set
    End Property

    Public Property InitialDate() As Date
        Get
            Return mdatInitialDate
        End Get
        Set(ByVal Value As Date)
            mdatInitialDate = Value
        End Set
    End Property

    Public Property FinalDate() As Date
        Get
            Return mdatFinalDate
        End Get
        Set(ByVal Value As Date)
            mdatFinalDate = Value
        End Set
    End Property

    Public Property Month() As Integer
        Get
            Return mintMonth
        End Get
        Set(ByVal Value As Integer)
            mintMonth = Value
        End Set
    End Property

    Public Property Year() As Integer
        Get
            Return mintYear
        End Get
        Set(ByVal Value As Integer)
            mintYear = Value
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

    Public Function ExpensesBudget() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@intMonth", DbType.Int32, mintMonth, ParameterDirection.Input)
        AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ExpensesBudgetByAccount"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function SalesBudget() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@intMonth", DbType.Int32, mintMonth, ParameterDirection.Input)
        AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SalesBudgetByAccount"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function SoldTickets() As Decimal
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@intMonth", DbType.Int32, mintMonth, ParameterDirection.Input)
        AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SoldTickets"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset.Tables(0).Rows(0).Item(0)

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function AverageTicketValue() As Decimal
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim AverageTicket As Decimal

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@intMonth", DbType.Int32, mintMonth, ParameterDirection.Input)
        AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_AverageTicketValue"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0).Item(0)) And Not IsDBNull(objDatabase.Dataset.Tables(1).Rows(0).Item(0)) And Int(objDatabase.Dataset.Tables(1).Rows(0).Item(0)) > 0 Then
                AverageTicket = Int(objDatabase.Dataset.Tables(0).Rows(0).Item(0)) / Int(objDatabase.Dataset.Tables(1).Rows(0).Item(0))
                Return AverageTicket
            End If
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function PortfolioRotationValue() As Decimal
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_PortfolioRotationValue"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            If objDatabase.Dataset.Tables(0).Rows.Count > 0 Then
                Return objDatabase.Dataset.Tables(0).Rows(0).Item(0)
            End If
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

#End Region

End Class
