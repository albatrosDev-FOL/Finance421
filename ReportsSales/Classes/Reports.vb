'Author:         Daniel Torres De Janón
'Creation Date:  13/04/2004
'Purpose:        Realiza la inserción de la transferencias
'Modified By:    
'Update Date:    

Imports DB_Component_V2

Public Class clsReports
#Region "Variables"
  Private mintFromTravelAgencyBranchID As Integer
  Private mintEvenTravelAgencyBranchID As Integer
  Private mstrFromDate As String
  Private mstrEvenDate As String

  Private mstrInvoiceNumber As String
  Private mstrSerieVoucher As String
  Private mstrNumberVoucher As String

  Private mstrUdlFileName As String
  Private objParameters As Collection
#End Region

#Region "Properties"

  Public Property FromTravelAgencyBranchID() As Integer
    Get
      Return mintFromTravelAgencyBranchID
    End Get
    Set(ByVal Value As Integer)
      mintFromTravelAgencyBranchID = Value
    End Set
  End Property

  Public Property EvenTravelAgencyBranchID() As Integer
    Get
      Return mintEvenTravelAgencyBranchID
    End Get
    Set(ByVal Value As Integer)
      mintEvenTravelAgencyBranchID = Value
    End Set
  End Property

  Public Property FromDate() As String
    Get
      Return mstrFromDate
    End Get
    Set(ByVal Value As String)
      mstrFromDate = Value
    End Set
  End Property

  Public Property EvenDate() As String
    Get
      Return mstrEvenDate
    End Get
    Set(ByVal Value As String)
      mstrEvenDate = Value
    End Set
  End Property

  Public Property InvoiceNumber() As String
    Get
      Return mstrInvoiceNumber
    End Get
    Set(ByVal Value As String)
      mstrInvoiceNumber = Value
    End Set
  End Property

  Public Property SerieVoucher() As String
    Get
      Return mstrSerieVoucher
    End Get
    Set(ByVal Value As String)
      mstrSerieVoucher = Value
    End Set
  End Property

  Public Property NumberVoucher() As String
    Get
      Return mstrNumberVoucher
    End Get
    Set(ByVal Value As String)
      mstrNumberVoucher = Value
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

		AddParameter("@intFromTravelAgencyBranch", DbType.Int32, mintFromTravelAgencyBranchID, ParameterDirection.Input)
		AddParameter("@intEvenTravelAgencyBranch", DbType.String, mintEvenTravelAgencyBranchID, ParameterDirection.Input)
		AddParameter("@strFromDate", DbType.String, mstrFromDate, ParameterDirection.Input)
		AddParameter("@strEvenDate", DbType.String, mstrEvenDate, ParameterDirection.Input)

		objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
		objDatabase.SPName = "sp_TransactionDailyReport"
		objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

		If objDatabase.ExecuteSP(objParameters) Then
			Return objDatabase.Dataset
		Else
			Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
		End If

		objDatabase = Nothing
	End Function

	Public Function ListInvoiceReports() As DataSet
		Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

		If Me.UdlFileName = "" Then
			Throw New System.Exception("Falta establecer la propiedad UdlFileName")
		End If

		objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

		objParameters = New Collection

		AddParameter("@travelagencybranchId", DbType.Int32, mintFromTravelAgencyBranchID, ParameterDirection.Input)
		objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
		objDatabase.SPName = "sp_ListInvoiceFormats"
		objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

		If objDatabase.ExecuteSP(objParameters) Then
			Return objDatabase.Dataset
		Else
			Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
		End If

		objDatabase = Nothing
	End Function

	Public Function ListReportStateBSP(ByVal strInitialDate As String, _
                                     ByVal strFinalDate As String, _
                                     ByVal strPresentationDate As String, _
                                     ByVal intSupplierID As Integer, _
                                     ByVal strIataCode As String, _
                                     ByVal intTypeReport As Integer, _
                                     ByVal strPeriodoSales As String, _
                                     ByVal intTravelAgencyBranchID As Integer) As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intTravelAgencyBranchID", DbType.Int32, intTravelAgencyBranchID, ParameterDirection.Input)
    AddParameter("@strInitialDate", DbType.String, strInitialDate, ParameterDirection.Input)
    AddParameter("@strFinalDate", DbType.String, strFinalDate, ParameterDirection.Input)
    AddParameter("@strPresentationDate", DbType.String, strPresentationDate, ParameterDirection.Input)
    AddParameter("@intSupplierID", DbType.Int32, intSupplierID, ParameterDirection.Input)
    AddParameter("@strIataCode", DbType.String, strIataCode, ParameterDirection.Input)
    AddParameter("@intTypeReport", DbType.Int32, intTypeReport, ParameterDirection.Input)
    AddParameter("@strPeriodoSales", DbType.String, strPeriodoSales, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_StateReportBsp"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If

    objDatabase = Nothing
  End Function

  Public Function ControlOfTicketDeliveries(ByVal strFromAerline As String, _
                                            ByVal strFromSerie As String, _
                                            ByVal strFromTicket As String, _
                                            ByVal strEvenAerline As String, _
                                            ByVal strEvenSerie As String, _
                                            ByVal strEvenTicket As String) As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@strFromAerline", DbType.String, strFromAerline, ParameterDirection.Input)
    AddParameter("@strFromSerie", DbType.String, strFromSerie, ParameterDirection.Input)
    AddParameter("@strFromTicket", DbType.String, strFromTicket, ParameterDirection.Input)
    AddParameter("@strEvenAerline", DbType.String, strEvenAerline, ParameterDirection.Input)
    AddParameter("@strEvenSerie", DbType.String, strEvenSerie, ParameterDirection.Input)
    AddParameter("@strEvenTicket", DbType.String, strEvenTicket, ParameterDirection.Input)
    
    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ControlOfTicketDeliveries"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If

    objDatabase = Nothing
  End Function

  Public Function ListVouchersByInvoice() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintFromTravelAgencyBranchID, ParameterDirection.Input)
    AddParameter("@strInvoiceNumber", DbType.String, mstrInvoiceNumber, ParameterDirection.Input)
    AddParameter("@strSerieVoucher", DbType.String, mstrSerieVoucher, ParameterDirection.Input)
    AddParameter("@strNumberVoucher", DbType.String, mstrNumberVoucher, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListVouchersByInvoice"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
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
