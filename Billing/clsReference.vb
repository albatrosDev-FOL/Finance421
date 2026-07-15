Public Class clsReference
#Region "Variables"
  Private mintTravelAgencyBranchId As Integer
  Private mstrUdlFileName As String
  Private mstrNumber As String
  Private objParameters As Collection
  Private mstrDBError As String
  Private mintDBErrorId As Integer
  Private mintID As Integer
  Private mdsDetails As DataTable
  Private mstrAgentName As String
  Private mdtExpirationDate As DateTime
  Private mdtReferenceDate As DateTime
  Private mstrCoinIATACode As String
  Private mstrObservations As String
  Private mstrSalesManName As String
  Private mstrSalesTypeName As String
  Private mstrCustomerName As String
    Private mstrDocumentNumber As String
    Public Enum ShowAllIssuesEnum
        WithI = 1
        WithoutI = 2
    End Enum

#End Region

#Region "Properties"
  Public Property TravelAgencyBranchId() As Integer
    Get
      Return mintTravelAgencyBranchId
    End Get
    Set(ByVal Value As Integer)
      mintTravelAgencyBranchId = Value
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

  Public Property Number() As String
    Get
      Return mstrNumber
    End Get
    Set(ByVal Value As String)
      mstrNumber = Value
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

  Public Property dsDetails() As DataTable
    Get
      Return mdsDetails
    End Get
    Set(ByVal Value As DataTable)
      mdsDetails = Value
    End Set
  End Property

  Public Property AgentName() As String
    Get
      Return mstrAgentName
    End Get
    Set(ByVal Value As String)
      mstrAgentName = Value
    End Set
  End Property

  Public Property ExpirationDate() As DateTime
    Get
      Return mdtExpirationDate
    End Get
    Set(ByVal Value As DateTime)
      mdtExpirationDate = Value
    End Set
  End Property

  Public Property ReferenceDate() As DateTime
    Get
      Return mdtReferenceDate
    End Get
    Set(ByVal Value As DateTime)
      mdtReferenceDate = Value
    End Set
  End Property

  Public Property CoinIATACode() As String
    Get
      Return mstrCoinIATACode
    End Get
    Set(ByVal Value As String)
      mstrCoinIATACode = Value
    End Set
  End Property

  Public Property Observations() As String
    Get
      Return mstrObservations
    End Get
    Set(ByVal Value As String)
      mstrObservations = Value
    End Set
  End Property

  Public Property SalesManName() As String
    Get
      Return mstrSalesManName
    End Get
    Set(ByVal Value As String)
      mstrSalesManName = Value
    End Set
  End Property

  Public Property SalesTypeName() As String
    Get
      Return mstrSalesTypeName
    End Get
    Set(ByVal Value As String)
      mstrSalesTypeName = Value
    End Set
  End Property

  Public Property CustomerName() As String
    Get
      Return mstrCustomerName
    End Get
    Set(ByVal Value As String)
      mstrCustomerName = Value
    End Set
  End Property

  Public Property DocumentNumber() As String
    Get
      Return mstrDocumentNumber
    End Get
    Set(ByVal Value As String)
      mstrDocumentNumber = Value
    End Set
  End Property

  Public Property DBError() As String
    Get
      Return mstrDBError
    End Get
    Set(ByVal Value As String)
      mstrDBError = Value
    End Set
  End Property

  Public Property DBErrorId() As Integer
    Get
      Return mintDBErrorId
    End Get
    Set(ByVal Value As Integer)
      mintDBErrorId = Value
    End Set
  End Property
#End Region
    Public Enum TipoQueryEnum
        Todo
        Fechas
    End Enum


#Region "Methodos"

    Public Function ListReference(ByVal Top10 As Boolean) As DataSet
        If Top10 Then
            Const TOPTEN As Integer = 2
            Return List(Now, Now, TOPTEN)
        Else
            Const BYNUMBER As Integer = 1
            Return List(Now, Now, BYNUMBER)
        End If
    End Function

    Public Function ListReference(ByVal dtInitialDate As DateTime, _
                                  ByVal dtFinalDate As DateTime) As DataSet
        Const RANGE As Integer = 3
        Return List(dtInitialDate, dtFinalDate, RANGE)
    End Function
    Public Function UpdateCheckedTicketValue(ByVal FileId As Integer, ByVal ValueCh As Decimal, ByVal FiledetailID As Integer, ByVal TktNumber As String) As Integer
        Dim intResult As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intFileID", DbType.Int32, FileId, ParameterDirection.Input)
        AddParameter("@intFiledetailID", DbType.Int32, FiledetailID, ParameterDirection.Input)
        AddParameter("@strTktNumber", DbType.String, TktNumber, ParameterDirection.Input)
        AddParameter("@decValue", DbType.String, ValueCh, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateCheckedTktValue"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If objDatabase.ExecuteSP(objParameters) Then
            objDatabase = Nothing
            intResult += 1
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
        End If

        Return intResult
    End Function

    Public Function DeleteExtraInfoFromHistoricalDB(ByVal dteFechaCorte As DateTime) As DataSet
        Dim intResult As Integer



        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@Fecha", DbType.DateTime, dteFechaCorte, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_DelDataQuality"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            intResult += 1
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
        End If

        Return objDatabase.Dataset
    End Function

   
    Public Function ObtenerFechaHistorico() As DataSet
        Dim intResult As Integer
        Dim dteFechaCorte As DateTime


        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@Fecha", DbType.DateTime, dteFechaCorte, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_DelDataQuality"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            objDatabase = Nothing
            intResult += 1
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
        End If

        Return objDatabase.Dataset
    End Function


    Public Function UpdateALLChecketdTktValues(ByVal FileId As Integer) As Integer
        Dim intResult As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intFileID", DbType.Int32, FileId, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateALLChecketdTktValues"

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If objDatabase.ExecuteSP(objParameters) Then
            objDatabase = Nothing
            intResult += 1
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
        End If

        Return intResult
    End Function
    Public Function ListCheckedTktsbyFileID(ByVal intFileID As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        Dim arrDatos As New ArrayList
        objParameters = New Collection

        AddParameter("@intFileID", DbType.Int32, intFileID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_listcheckedTktsByFileid"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function
    Public Function ListByTicket(ByVal strSerie As String, _
                                 ByVal strTicket As String) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@SerieNumber", DbType.String, strSerie, ParameterDirection.Input)
        AddParameter("@TicketNumber", DbType.String, strTicket, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_ReferenceByTicket"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

    Private Function List(ByVal InitialDate As Date, ByVal EndDate As Date, ByVal QueryType As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection
        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchId, ParameterDirection.Input)
        AddParameter("@InitialDate", DbType.DateTime, InitialDate, ParameterDirection.Input)
        AddParameter("@EndDate", DbType.DateTime, EndDate, ParameterDirection.Input)
        AddParameter("@ReferenceNumber", DbType.String, Me.Number, ParameterDirection.Input)
        AddParameter("@QueryType", DbType.Int32, QueryType, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_Reference"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function
   


    Public Function ListFATrace(ByVal intTipoDoc As Integer, ByVal intGDS As Integer, ByVal intEmpAgentID As Integer, ByVal TipoQuery As TipoQueryEnum, ByVal dteIni As DateTime, ByVal dteFin As DateTime, ByVal AllIssues As ShowAllIssuesEnum, ByVal TravelAgyID As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection

        AddParameter("@intTipoDoc", DbType.Int32, intTipoDoc, ParameterDirection.Input)
        AddParameter("@intGDS", DbType.Int32, intGDS, ParameterDirection.Input)
        AddParameter("@intEmpAgentID", DbType.Int32, intEmpAgentID, ParameterDirection.Input)
        AddParameter("@intTipoQuery", DbType.Int32, TipoQuery, ParameterDirection.Input)
        AddParameter("@dteIni", DbType.Date, dteIni, ParameterDirection.Input)
        AddParameter("@dteFin", DbType.Date, dteFin, ParameterDirection.Input)
        AddParameter("@intConIssues", DbType.Int32, AllIssues, ParameterDirection.Input)
        AddParameter("@TravelAgyID", DbType.Int32, TravelAgyID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SpP_LoadFATraces"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function


    Public Function ToGraph(ByVal intTipoDoc As Integer, ByVal dteIni As DateTime, ByVal dteFin As DateTime, ByVal intEmpAgentID As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection




        AddParameter("@Tipo", DbType.Int32, intTipoDoc, ParameterDirection.Input)
        AddParameter("@fechaini", DbType.Date, dteIni, ParameterDirection.Input)
        AddParameter("@fechafin", DbType.Date, dteFin, ParameterDirection.Input)
        AddParameter("@intTiq", DbType.Int32, intEmpAgentID, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_ParaGraficar"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

    Public Function ListFATracebyFileID(ByVal intFileID As Integer) As ArrayList
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        Dim arrDatos As New ArrayList
        Dim intIndice As Integer
        objParameters = New Collection

        AddParameter("@intFileID", DbType.Int32, intFileID, ParameterDirection.Input)
        

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_loadFATraceByFileid"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            If Not IsNothing(dsInvoice) Then
                If dsInvoice.Tables.Count > 0 Then
                    If dsInvoice.Tables(0).Rows.Count > 0 Then
                        For intIndice = 0 To dsInvoice.Tables(0).Rows.Count - 1
                            arrDatos.Add(dsInvoice.Tables(0).Rows(intIndice).Item(0))
                        Next
                    End If
                End If
            End If
            objDatabase = Nothing
            Return arrDatos
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function
    Public Function ListTktsbyFileIDReasonC(ByVal intFileID As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        Dim arrDatos As New ArrayList
        objParameters = New Collection

        AddParameter("@intFileID", DbType.Int32, intFileID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_listTktsByFileidReasonC"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function



    Public Function ListTktsbyFileIDIDE(ByVal intFileID As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        Dim arrDatos As New ArrayList
        objParameters = New Collection

        AddParameter("@intFileID", DbType.Int32, intFileID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_listTktsByFileidIDE"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

    Public Function ListTktsbyFileIDCC(ByVal intFileID As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        Dim arrDatos As New ArrayList
        objParameters = New Collection

        AddParameter("@intFileID", DbType.Int32, intFileID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_listTktsByFileidCC"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function
    Public Function ESExpedienteCompleto(ByVal intFileID As Integer) As Boolean
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        Dim arrDatos As New ArrayList
        Dim intIndice As Integer
        Dim blnResult As Boolean
        objParameters = New Collection

        AddParameter("@intFileID", DbType.Int32, intFileID, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LoadCompleteFile"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            If Not IsNothing(dsInvoice) Then
                If dsInvoice.Tables.Count > 0 Then
                    If dsInvoice.Tables(0).Rows.Count > 0 Then
                        intIndice = CInt(dsInvoice.Tables(0).Rows(0).Item("TipoDocumentoID"))
                        If intIndice = 4 Then
                            blnResult = True
                        End If
                    End If
                End If
            End If
            objDatabase = Nothing
            Return blnResult
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return blnResult
        End If
    End Function
    Public Function ValidateIftktExistsTA(ByVal AmadeusValidationValue As String, ByVal Fileid As Integer) As Boolean
        Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet
        oDb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        oDb.SPName = "sp_ValidarTktExistenteTA"
        objParameters = New Collection



        AddParameter("@AmadeusValidationValue", DbType.String, AmadeusValidationValue, ParameterDirection.Input)
        AddParameter("@Fileid", DbType.Int32, Fileid, ParameterDirection.Input)
        oDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If oDb.ExecuteSP(objParameters) Then
            ds = oDb.Dataset
            If Not IsNothing(ds) Then
                If ds.Tables.Count > 0 Then
                    If ds.Tables(0).Rows.Count > 0 Then
                        If ds.Tables(0).Rows(0).Item("Result") = 1 Then
                            Return False
                        Else
                            Return True
                        End If
                    Else
                        Return True
                    End If
                Else
                    Return True
                End If
            Else
                Return True
            End If

        Else
            Me.DBError = oDb.ErrorDescription
            Me.DBErrorId = oDb.ErrorNumber
            Return False
        End If
    End Function
    Public Function ValidateIftktExistsFEE(ByVal AmadeusValidationValue As String, ByVal Fileid As Integer) As Boolean
        Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim ds As DataSet
        oDb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
        oDb.SPName = "sp_ValidarTktExistenteFEE"
        objParameters = New Collection



        AddParameter("@AmadeusValidationValue", DbType.String, AmadeusValidationValue, ParameterDirection.Input)
        AddParameter("@Fileid", DbType.Int32, Fileid, ParameterDirection.Input)
        oDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If oDb.ExecuteSP(objParameters) Then
            ds = oDb.Dataset
            If Not IsNothing(ds) Then
                If ds.Tables.Count > 0 Then
                    If ds.Tables(0).Rows.Count > 0 Then
                        If ds.Tables(0).Rows(0).Item("Result") = 1 Then
                            Return False
                        Else
                            Return True
                        End If
                    Else
                        Return True
                    End If
                Else
                    Return True
                End If
            Else
                Return True
            End If

        Else
            Me.DBError = oDb.ErrorDescription
            Me.DBErrorId = oDb.ErrorNumber
            Return False
        End If
    End Function
    Public Function ObtenerFileDetailsID(ByVal intFileID As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        Dim arrDatos As New ArrayList
        objParameters = New Collection

        AddParameter("@intFileID", DbType.Int32, intFileID, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_ListCompleteFiledetailsByFileID"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function
    Public Function ObtenerDocCliente(ByVal intFileID As Integer) As String
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        Dim arrDatos As New ArrayList
        Dim strResult As String
        objParameters = New Collection

        AddParameter("@intFileID", DbType.Int32, intFileID, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LOADDOCFROMCUSTOMER"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            If Not IsNothing(dsInvoice) Then
                If dsInvoice.Tables.Count > 0 Then
                    If dsInvoice.Tables(0).Rows.Count > 0 Then
                        strResult = dsInvoice.Tables(0).Rows(0).Item("Documentnumber").ToString
                    End If
                End If
            End If
            objDatabase = Nothing
            Return strResult
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return strResult
        End If
    End Function
    Public Function ObtenerNombreCliente(ByVal intFileID As Integer) As String
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        Dim arrDatos As New ArrayList
        Dim strResult As String
        objParameters = New Collection

        AddParameter("@intCustomerID", DbType.Int32, intFileID, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_LOADNameFROMCUSTOMER"

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            If Not IsNothing(dsInvoice) Then
                If dsInvoice.Tables.Count > 0 Then
                    If dsInvoice.Tables(0).Rows.Count > 0 Then
                        strResult = dsInvoice.Tables(0).Rows(0).Item("CustomerName").ToString
                    End If
                End If
            End If
            objDatabase = Nothing
            Return strResult
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return strResult
        End If
    End Function
    Public Sub CompletarExpediente(ByVal intFileID As Integer, ByVal userName As String)
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim intResult As Integer
        Dim arrDatos As New ArrayList
        objParameters = New Collection

        AddParameter("@intFileID", DbType.Int32, intFileID, ParameterDirection.Input)
        AddParameter("@UserName", DbType.String, userName, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "SP_COMPLETEFILE"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
            intResult = 1
            objDatabase = Nothing
            'Return intResult
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            'Return intResult
        End If
    End Sub





    Public Function ListTipoDoc() As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_FAListDocumentTypes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function
    Public Function UpdateCustomerFromFile(ByVal objId As Integer, ByVal CurrentCustomerID As Integer, ByVal userName As String) As Integer
        Dim intResult As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intFileID", DbType.Int32, objId, ParameterDirection.Input)
        AddParameter("@intCurrentID", DbType.Int32, CurrentCustomerID, ParameterDirection.Input)
        AddParameter("@UserName", DbType.String, userName, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateCustomerToFiles"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If objDatabase.ExecuteSP(objParameters) Then
            objDatabase = Nothing
            intResult += 1
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
        End If

        Return intResult
    End Function
    Public Function UpdateCustomerCostCenterFromFile(ByVal FileId As Integer, ByVal CostCenterID As Integer, ByVal userName As String) As Integer
        Dim intResult As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intFileID", DbType.Int32, FileId, ParameterDirection.Input)
        AddParameter("@intCostCenterID", DbType.Int32, CostCenterID, ParameterDirection.Input)
        AddParameter("@UserName", DbType.String, userName, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateCustomerCostCenterToFiles"

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If objDatabase.ExecuteSP(objParameters) Then
            objDatabase = Nothing
            intResult += 1
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
        End If

        Return intResult
    End Function
    Public Function UpdateAllCustomerCostCenterFromFile(ByVal FileId As Integer) As Integer
        Dim intResult As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intFileID", DbType.Int32, FileId, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateALLCustomerCostCenterToFiles"

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If objDatabase.ExecuteSP(objParameters) Then
            objDatabase = Nothing
            intResult += 1
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
        End If

        Return intResult
    End Function
    Public Function UpdateAllIDEmpleadoFromFile(ByVal FileId As Integer) As Integer
        Dim intResult As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intFileID", DbType.Int32, FileId, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateALLIDEmpleadotoFiles"

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If objDatabase.ExecuteSP(objParameters) Then
            objDatabase = Nothing
            intResult += 1
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
        End If

        Return intResult
    End Function
    Public Function UpdateAllReasonCodeFromFile(ByVal FileId As Integer) As Integer
        Dim intResult As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intFileID", DbType.Int32, FileId, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateALLReasonCodetoFiles"

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If objDatabase.ExecuteSP(objParameters) Then
            objDatabase = Nothing
            intResult += 1
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
        End If

        Return intResult
    End Function
    Public Function UpdateCustomerIDEmployeeFile(ByVal FileId As Integer, ByVal EmployeeID As Integer, ByVal userName As String) As Integer
        Dim intResult As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intFileID", DbType.Int32, FileId, ParameterDirection.Input)
        AddParameter("@intEmployeeID", DbType.Int32, EmployeeID, ParameterDirection.Input)
        AddParameter("@UserName", DbType.String, userName, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateCustomerIDEmployeeFiles"

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If objDatabase.ExecuteSP(objParameters) Then
            objDatabase = Nothing
            intResult += 1
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
        End If

        Return intResult
    End Function
    Public Function UpdateCustomerReasonCodeFile(ByVal FileId As Integer, ByVal ReasonCodeID As Integer, ByVal userName As String) As Integer
        Dim intResult As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intFileID", DbType.Int32, FileId, ParameterDirection.Input)
        AddParameter("@intReasonCodeID", DbType.Int32, ReasonCodeID, ParameterDirection.Input)
        AddParameter("@UserName", DbType.String, userName, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateCustomerReasonCodeFiles"


        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If objDatabase.ExecuteSP(objParameters) Then
            objDatabase = Nothing
            intResult += 1
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
        End If

        Return intResult
    End Function
    Public Function UpdateCustomerServiceOrderbyFile(ByVal FileId As Integer, ByVal ServiceOrder As String, ByVal userName As String) As Integer
        Dim intResult As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intFileID", DbType.Int32, FileId, ParameterDirection.Input)
        AddParameter("@strServiceOrder", DbType.String, ServiceOrder, ParameterDirection.Input)
        AddParameter("@UserName", DbType.String, userName, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateCustomerOrderServicebyFiles"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If objDatabase.ExecuteSP(objParameters) Then
            objDatabase = Nothing
            intResult += 1
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
        End If

        Return intResult
    End Function
    Public Function UpdateCustomerTRMbyFile(ByVal FileId As Integer, ByVal TRM As Decimal) As Integer
        Dim intResult As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intFileID", DbType.Int32, FileId, ParameterDirection.Input)
        AddParameter("@decTRM", DbType.Int32, TRM, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateCustomerTRMFiles"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If objDatabase.ExecuteSP(objParameters) Then
            objDatabase = Nothing
            intResult += 1
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
        End If

        Return intResult
    End Function
    Public Function UpdateCustomerObservationsbyFile(ByVal FileId As Integer, ByVal Observations As String) As Integer
        Dim intResult As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection
        AddParameter("@intFileID", DbType.Int32, FileId, ParameterDirection.Input)
        AddParameter("@strObservations", DbType.String, Observations, ParameterDirection.Input)
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_UpdateCustomerObservationsFiles"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        If objDatabase.ExecuteSP(objParameters) Then
            objDatabase = Nothing
            intResult += 1
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
        End If

        Return intResult
    End Function
    Public Function ListTipoCustomer() As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "Sp_FAListCustomerTypes"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function


	Public Function ListAirLog(ByVal dteFeChaIni As DateTime, ByVal dteFechaFinal As DateTime, ByVal GDSID As Integer, ByVal TravelAgyID As Integer) As DataSet
		Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
		Dim dsInvoice As DataSet

		objParameters = New Collection

		objDatabase.UDLFile = mstrUdlFileName
		AddParameter("@dteFechaIni", DbType.Date, dteFeChaIni, ParameterDirection.Input)
		AddParameter("@dteFechafinal", DbType.Date, dteFechaFinal, ParameterDirection.Input)
		AddParameter("@GDS", DbType.Int32, GDSID, ParameterDirection.Input)
		AddParameter("@TravelAgyID", DbType.Int32, TravelAgyID, ParameterDirection.Input)

		objDatabase.SPName = "sp_LoadLograce"
		objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

		If objDatabase.ExecuteSP(objParameters) Then
			dsInvoice = objDatabase.Dataset
			objDatabase = Nothing
			Return dsInvoice
		Else
			Me.DBError = objDatabase.ErrorDescription
			Me.DBErrorId = objDatabase.ErrorNumber
			Return Nothing
		End If
	End Function

	Public Function ListEBfailrLog(ByVal dteFeChaIni As DateTime, ByVal dteFechaFinal As DateTime) As DataSet
		Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
		Dim dsInvoice As DataSet

		objParameters = New Collection

		objDatabase.UDLFile = mstrUdlFileName
		AddParameter("@dteIni", DbType.Date, dteFeChaIni, ParameterDirection.Input)
		AddParameter("@dteFin", DbType.Date, dteFechaFinal, ParameterDirection.Input)

		objDatabase.SPName = "SP_LOAD_ElectronicBillingStatus"
		objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

		If objDatabase.ExecuteSP(objParameters) Then
			dsInvoice = objDatabase.Dataset
			objDatabase = Nothing
			Return dsInvoice
		Else
			Me.DBError = objDatabase.ErrorDescription
			Me.DBErrorId = objDatabase.ErrorNumber
			Return Nothing
		End If
	End Function



	Public Function ListCities() As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection

        objDatabase.UDLFile = mstrUdlFileName
       

        objDatabase.SPName = "Sp_ListCitiesByBranch"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

    Public Function LoadCustomerIDFromFileID(ByVal intFileID As Integer) As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        Dim intResult As Integer
        objParameters = New Collection

        objDatabase.UDLFile = mstrUdlFileName
        AddParameter("@FileID", DbType.Int32, intFileID, ParameterDirection.Input)


        objDatabase.SPName = "sp_load_Customer_From_File"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            If Not IsNothing(dsInvoice) Then
                If dsInvoice.Tables.Count > 0 Then
                    If dsInvoice.Tables(0).Rows.Count > 0 Then
                        intResult = dsInvoice.Tables(0).Rows(0).Item(0)
                    End If
                End If
            End If
            objDatabase = Nothing
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            intResult = 0
        End If
        Return intResult
    End Function

    Public Function LoadIfShowsThirdPartiesLoad() As Boolean
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        Dim strResult As String
        Dim blnResult As Boolean


        objDatabase.UDLFile = mstrUdlFileName



        objDatabase.SPName = "sp_LoadIfShowsThirdpartiesLoad"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            If Not IsNothing(dsInvoice) Then
                If dsInvoice.Tables.Count > 0 Then
                    If dsInvoice.Tables(0).Rows.Count > 0 Then
                        strResult = dsInvoice.Tables(0).Rows(0).Item(0).ToString()
                    End If
                End If
            End If
            objDatabase = Nothing
            Select Case strResult
                Case "With_SalesOnline"
                    blnResult = True
                Case "Without_SalesOnline"
                    blnResult = False
            End Select
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            blnResult = False
        End If
        Return blnResult
    End Function


    Public Function LoadCustomernameFromID(ByVal intCustomerID As Integer) As String
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        Dim strResult As String
        objParameters = New Collection

        objDatabase.UDLFile = mstrUdlFileName
        AddParameter("@FileID", DbType.Int32, intCustomerID, ParameterDirection.Input)


        objDatabase.SPName = "sp_load_Customer_From_ID"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            If Not IsNothing(dsInvoice) Then
                If dsInvoice.Tables.Count > 0 Then
                    If dsInvoice.Tables(0).Rows.Count > 0 Then
                        strResult = dsInvoice.Tables(0).Rows(0).Item("Cliente").ToString
                    End If
                End If
            End If
            objDatabase = Nothing
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            strResult = ""
        End If
        Return strResult
    End Function
    Public Function UpdateFileIssues(ByVal intFileID As Integer) As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim intResult As Integer
        objParameters = New Collection

        objDatabase.UDLFile = mstrUdlFileName
        AddParameter("@FileID", DbType.Int32, intFileID, ParameterDirection.Input)


        objDatabase.SPName = "SP_UpdateFAIssueXDocument"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) Then
            'dsInvoice = objDatabase.Dataset
            'If Not IsNothing(dsInvoice) Then
            '    If dsInvoice.Tables.Count > 0 Then
            '        If dsInvoice.Tables(0).Rows.Count > 0 Then
            '            intResult = dsInvoice.Tables(0).Rows(0).Item(0)
            '        End If
            '    End If
            'End If
            objDatabase = Nothing
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            intResult = 0
        End If
        Return intResult
    End Function

    Public Function LoadCustomerTypeIDFromFileID(ByVal intCustomerID As Integer) As Integer
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        Dim intResult As Integer
        objParameters = New Collection

        objDatabase.UDLFile = mstrUdlFileName
        AddParameter("@intCustomerID", DbType.Int32, intCustomerID, ParameterDirection.Input)


        objDatabase.SPName = "SP_LOADCUSTOMERTYPEBYCUSTOMERID"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            If Not IsNothing(dsInvoice) Then
                If dsInvoice.Tables.Count > 0 Then
                    If dsInvoice.Tables(0).Rows.Count > 0 Then
                        intResult = dsInvoice.Tables(0).Rows(0).Item(0)
                    End If
                End If
            End If
            objDatabase = Nothing
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            intResult = 0
        End If
        Return intResult
    End Function
    Public Function LoadOIDByTravelAgencyBranchID(ByVal intSucID As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection

        objDatabase.UDLFile = mstrUdlFileName
        objDatabase.SPName = "sp_LoadOIDsBYTAID"
        AddParameter("@TAID", DbType.Int32, intSucID, ParameterDirection.Input)
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

    Public Function LoadGDS() As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection

        objDatabase.UDLFile = mstrUdlFileName
        objDatabase.SPName = "sp_LoadGDS"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function
    Public Function LoadPercent(ByVal dteFeChaIni As DateTime, ByVal dteFechaFinal As DateTime, ByVal GDSID As Integer, ByVal TravelAgyID As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection
        AddParameter("@dteFechaIni", DbType.Date, dteFeChaIni, ParameterDirection.Input)
        AddParameter("@dteFechafinal", DbType.Date, dteFechaFinal, ParameterDirection.Input)
        AddParameter("@GDS", DbType.Int32, GDSID, ParameterDirection.Input)
        AddParameter("@TravelAgyID", DbType.Int32, TravelAgyID, ParameterDirection.Input)
        objDatabase.UDLFile = mstrUdlFileName
        objDatabase.SPName = "sp_LoadPercent"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function
    Public Function LoadPercentFiles(ByVal dteFeChaIni As DateTime, ByVal dteFechaFinal As DateTime, ByVal GDSID As Integer, ByVal intTipoQuery As Integer, ByVal TravelAgyID As Integer) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet

        objParameters = New Collection
        AddParameter("@dteFechaIni", DbType.Date, dteFeChaIni, ParameterDirection.Input)
        AddParameter("@dteFechafinal", DbType.Date, dteFechaFinal, ParameterDirection.Input)
        AddParameter("@GDS", DbType.Int32, GDSID, ParameterDirection.Input)
        AddParameter("@intTipoQuery", DbType.Int32, intTipoQuery, ParameterDirection.Input)
        AddParameter("@TravelAgyID", DbType.Int32, TravelAgyID, ParameterDirection.Input)
        objDatabase.UDLFile = mstrUdlFileName
        objDatabase.SPName = "sp_LoadPercentFiles"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing
            Return dsInvoice
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

    Public Function CompleteFiles() As Integer
        'Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        'Dim dsInvoice As DataSet

        'objParameters = New Collection
        'objDatabase.UDLFile = mstrUdlFileName
        'objDatabase.SPName = "sp_completesFilesA"
        'objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        'If objDatabase.ExecuteSP(objParameters) Then
        '    Return 1
        'Else
        '    Me.DBError = objDatabase.ErrorDescription
        '    Me.DBErrorId = objDatabase.ErrorNumber
        '    Return Nothing
        'End If
    End Function


    Public Function Load() As Boolean
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsInvoice As DataSet
        objParameters = New Collection

        AddParameter("@ReferenceId", DbType.Int32, Me.ID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_Load_Reference"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsInvoice = objDatabase.Dataset
            objDatabase = Nothing

            If dsInvoice.Tables(0).Rows.Count Then
                PopulateHeader(dsInvoice.Tables(0).Rows(0))
                Me.dsDetails = dsInvoice.Tables(1)
                Return True
            Else
                Return False
            End If
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return False
        End If
    End Function

    Private Sub PopulateHeader(ByVal Row As DataRow)
        Me.AgentName = Row.Item("EmpAgentName").ToString
        Me.ExpirationDate = Row.Item("ExpirationDate")
        Me.ReferenceDate = Row.Item("ReferenceDate")
        Me.Number = Row.Item("ReferenceNumber").ToString
        Me.CustomerName = Row.Item("CustomerName").ToString
        Me.CoinIATACode = Row.Item("CoinIATACode").ToString
        If Not IsDBNull(Row.Item("Observation")) Then Me.Observations = Row.Item("Observation").ToString
        Me.SalesManName = Row.Item("EmpSalesManName").ToString
        If Not IsDBNull(Row.Item("SalesTypeName")) Then Me.SalesTypeName = Row.Item("SalesTypeName").ToString
        Me.DocumentNumber = Row.Item("DocumentNumber").ToString
    End Sub

    Public Function Cancel(ByVal bAnulTkt As Boolean) As Boolean
        Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        oDb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objParameters = New Collection

        AddTxParameterSptx("@ReferenceId", SqlDbType.Int, Me.ID, 4, ParameterDirection.Input)
        AddTxParameterSptx("@ANULTKT", SqlDbType.Bit, bAnulTkt, 1, ParameterDirection.Input)

        If oDb.OpenCx_Tx Then
            oDb.BeginTrans()
            Try
                oDb.SPName = "SP_UPD_INS_CANCEL_Reference"
                oDb.ExecuteSP_Tx(objParameters, False)
                oDb.CommmitTrans()
            Catch ex As Exception
                oDb.RollBackTrans()
                Return False
            End Try
        End If
        Return True
    End Function

    Public Sub AddParameter(ByVal Name As String, _
                            ByVal Type As System.Data.DbType, _
                            ByVal Value As Object, _
                            ByVal Direction As System.Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Sub

    Private Function AddTxParameterSptx(ByVal Name As String, _
                                        ByVal Type As System.Data.SqlDbType, _
                                        ByVal Value As Object, _
                                        ByVal size As Integer, _
                                        ByVal Direction As Data.ParameterDirection)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Function
#End Region
End Class
