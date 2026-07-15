'Author:         ELKIN RODRIGUEZ
'Creation Date:  13/04/2004
'Purpose:        Realiza la inserción de la transferencias
'Modified By:    
'Update Date:    

Imports LogAuditoria
Imports DB_Component_V2
Imports Treasury.Treasury
Public Class clsBankingTransfer

#Region "Variables"
  Private mdtTransferDate As DateTime
  Private mstrSourceAccountNumber As String
  Private mstrObservation As String
  Private mintSourceBankID As Integer
  Private mstrDestinationAccountNumber As String
  Private mintDestinationBankID As Integer
  Private mintTransferNumber As String
  Private mdecAmount As Decimal
  Private mintTravelAgencyBranchID As Integer
  Private mintTravelAgencyID As Integer
  Private mintCompanyID As Integer
  Private mdsSettlements As DataSet
  Private mintConceptID As Integer
  Private mintThirdPartyID As Integer
  Private mdsPaymentDetail As DataSet
  Private mdecTRM As Decimal
  Private dtDateF As DateTime
  Private mintId As Integer
  Private mintTransferId As Integer
  Private mstrUdlFileName As String
  Private objParameters As Collection
  Private objParametersRegistriesDetails As Collection
  Private mintDocumentnumber As Integer
  Private mstrDocumentNumber As String
  Private mdsPaymentDetail1 As DataSet
#End Region

#Region "Properties"

  Public Property TRM() As Decimal
    Get
      Return mdecTRM
    End Get
    Set(ByVal Value As Decimal)
      mdecTRM = Value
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
    Public Property TransferID() As Integer
        Get
            Return mintTransferId
        End Get
        Set(ByVal Value As Integer)
            mintTransferId = Value
        End Set
    End Property
    Public Property ID() As Integer
        Get
            Return mintId
        End Get
        Set(ByVal Value As Integer)
            mintId = Value
        End Set
    End Property
    Public Property Observation() As String
        Get
            Return mstrObservation
        End Get
        Set(ByVal Value As String)
            mstrObservation = Value
        End Set
    End Property

    Public Property ThirdPartyID() As Integer
        Get
            Return mintThirdPartyID
        End Get
        Set(ByVal Value As Integer)
            mintThirdPartyID = Value
        End Set
    End Property

    Public Property TransferDate() As DateTime
        Get
            Return mdtTransferDate
        End Get
        Set(ByVal Value As DateTime)
            mdtTransferDate = Value
        End Set
    End Property

    Public Property SourceAccountNumber() As String
        Get
            Return mstrSourceAccountNumber
        End Get
        Set(ByVal Value As String)
            mstrSourceAccountNumber = Value
        End Set
    End Property

    Public Property SourceBankID() As Integer
        Get
            Return mintSourceBankID
        End Get
        Set(ByVal Value As Integer)
            mintSourceBankID = Value
        End Set
    End Property

    Public Property DestinationAccountNumber() As String
        Get
            Return mstrDestinationAccountNumber
        End Get
        Set(ByVal Value As String)
            mstrDestinationAccountNumber = Value
        End Set
    End Property

    Public Property DestinationBankID() As Integer
        Get
            Return mintDestinationBankID
        End Get
        Set(ByVal Value As Integer)
            mintDestinationBankID = Value
        End Set
    End Property

    Public Property TravelAgencyBranchID() As Integer
        Get
            Return mintTravelAgencyBranchID
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyBranchID = Value
        End Set
    End Property

    Public Property TravelAgencyID() As Integer
        Get
            Return mintTravelAgencyID
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyID = Value
        End Set
    End Property

    Public Property CompanyID() As Integer
        Get
            Return mintCompanyID
        End Get
        Set(ByVal Value As Integer)
            mintCompanyID = Value
        End Set
    End Property

    Public Property TransferNumber() As String
        Get
            Return mintTransferNumber
        End Get
        Set(ByVal Value As String)
            mintTransferNumber = Value
        End Set
    End Property

    Public Property Amount() As Decimal
        Get
            Return mdecAmount
        End Get
        Set(ByVal Value As Decimal)
            mdecAmount = Value
        End Set
    End Property

    Public Property PaymentDetail() As DataSet
        Get
            Return mdsPaymentDetail
        End Get
        Set(ByVal Value As DataSet)
            mdsPaymentDetail = Value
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

    Public Property DateFinal() As DateTime
        Get
            Return dtDateF
        End Get
        Set(ByVal Value As DateTime)
            dtDateF = Value
        End Set
    End Property
#End Region

#Region "Methods"

  Public Function Save(ByVal strUsuario As String) As Boolean
    Dim objDatabase As DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog
    Dim objParameter As SqlClient.SqlParameter
    Dim strDocExist As String
    Dim intTreasuryDocumentID As Integer

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DataBaseCompV2.clsDbOperation
    objParameters = New Collection

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

    If objDatabase.OpenCx_Tx() Then
      objDatabase.BeginTrans()
      Try
        objParameters = New Collection

        '*****INSERTA EL MOVIMIENTO DE LA CUENTA DE  ORIGEN***************
        AddParameter_PTX("@strObservation", System.Data.SqlDbType.VarChar, mstrObservation, ParameterDirection.Input, 50)
        AddParameter_PTX("@strSourceAccount", System.Data.SqlDbType.VarChar, mstrSourceAccountNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intSourceBankID", System.Data.SqlDbType.Int, mintSourceBankID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strDestinationAccount", System.Data.SqlDbType.VarChar, mstrDestinationAccountNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intDestinationBankID", System.Data.SqlDbType.Int, mintDestinationBankID, ParameterDirection.Input, 4)

        AddParameter_PTX("@decAmount", System.Data.SqlDbType.Decimal, mdecAmount, ParameterDirection.Input, 9)
        AddParameter_PTX("@intAgencyBranchID ", System.Data.SqlDbType.Int, mintTravelAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strDocumentNumber", System.Data.SqlDbType.VarChar, mstrDocumentNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@decTRM", System.Data.SqlDbType.Decimal, mdecTRM, ParameterDirection.Input, 9)
        AddParameter_PTX("@dtTransferDate", System.Data.SqlDbType.DateTime, mdtTransferDate, ParameterDirection.Input, 8)
        AddParameter_PTX("@strExist", System.Data.SqlDbType.VarChar, "0", ParameterDirection.InputOutput, 50)
        AddParameter_PTX("@intTreasuryDocumentID", System.Data.SqlDbType.Int, 0, ParameterDirection.InputOutput, 4)


        objDatabase.InsertParameters = objParameters
        objDatabase.SPName = "SP_SaveTransfer"
        objDatabase.ExecuteSP_Tx(objParameters, False)


        objParameter = objParameters.Item(objParameters.Count - 1)
        strDocExist = objParameter.Value

        objParameter = objParameters.Item(objParameters.Count)
        intTreasuryDocumentID = objParameter.Value

        If IsNumeric(strDocExist) Then
          If strDocExist = -1 Or strDocExist = 0 Then
            Throw New System.Exception("¡El número de la transferencia ya existe, verifique el número!")
            Return False
          End If
        End If

        '******************DATASET DE MEDIOS DE PAGO****************************
        objDatabase.InsertParameters = CreateRegistryPaymentDetail()
        objDatabase.InsertSpName_Tx = "SP_InsertTreasuryPaymentsDetail"

        Call UpDatePaymentDetails(strDocExist, intTreasuryDocumentID)
        objDatabase.UpdateDs(mdsPaymentDetail1.Tables(0), False)  '***DATASET

        'Ing. Daniel Torres 13/02/2006 Se agrego en el log de auditoria
        '************Auditoria*************************
        objAuditoria = New LogAuditoria.clsLog
        objParameter = objParameters.Item(objParameters.Count)

        '131 Recibo de Caja
        objAuditoria.UdlFileName = Me.UdlFileName
        objAuditoria.DocumentValue = mstrDocumentNumber
        objAuditoria.TypeCode = 128
        objAuditoria.User = strUsuario
        objAuditoria.Save()

        objDatabase.CommmitTrans()

        Return True

      Catch ex As Exception
        objDatabase.RollBackTrans()
        Throw New System.Exception("No se pudo guardar la transferencia " + ex.Message)
        Return False
      Finally
        objParameters = Nothing
        objDatabase.CloseCx_Tx()
        objDatabase = Nothing
      End Try
    End If
    objDatabase = Nothing
  End Function

  Public Function Anulate(ByVal strUsuario As String) As Boolean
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

    If objDatabase.OpenCx_Tx() Then
      objDatabase.BeginTrans()
      Try
        objParameters = New Collection

        '*****INSERTA EL MOVIMIENTO DE LA CUENTA DE  ORIGEN***************
        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, Me.mintTravelAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intTransferID", System.Data.SqlDbType.Int, Me.mintId, ParameterDirection.Input, 4)

        objDatabase.InsertParameters = objParameters
        objDatabase.SPName = "SP_SaveTransferAnulation"
        objDatabase.ExecuteSP_Tx(objParameters, False)

        'Ing. Daniel Torres 13/02/2006 Se agrego en el log de auditoria
        '************Auditoria*************************
        objAuditoria = New LogAuditoria.clsLog
        objParameter = objParameters.Item(objParameters.Count)

        '131 Recibo de Caja
        objAuditoria.UdlFileName = Me.UdlFileName
        objAuditoria.DocumentValue = Me.mintId.ToString
        objAuditoria.TypeCode = 155
        objAuditoria.User = strUsuario
        objAuditoria.Save()

        objDatabase.CommmitTrans()

        Return True

      Catch ex As Exception
        objDatabase.RollBackTrans()
        Throw New System.Exception("No se puede realizar la anulación de la transferencia " + ex.Message)
        Return False
      Finally
        objParameters = Nothing
        objDatabase.CloseCx_Tx()
        objDatabase = Nothing
      End Try
    End If
    objDatabase = Nothing
  End Function

  Public Function ValidacionCierre() As Boolean
    Dim objDatabase As DataBaseCompV2.clsDbOperation
    Dim objParameter As SqlClient.SqlParameter

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DataBaseCompV2.clsDbOperation
    objParameters = New Collection

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

      Try
        objParameters = New Collection

      AddParameter("@intAgencyBranchID", System.Data.SqlDbType.Int, Me.mintTravelAgencyBranchID, ParameterDirection.Input)
      AddParameter("@intTransferID", System.Data.SqlDbType.Int, Me.mintId, ParameterDirection.Input)
      AddParameter("@intResultado", System.Data.SqlDbType.Int, 0, ParameterDirection.InputOutput)

      objDatabase.InsertParameters = objParameters
      objDatabase.SPName = "SP_VerifiqueTransferAnulation"
      If objDatabase.ExecuteSP(objParameters) = True Then
        objParameter = objParameters.Item(objParameters.Count)
        If objParameter.Value > -1 Then
          Return True
        Else
          Return False
        End If
      Else
        Return False
      End If
    Catch ex As Exception
      Throw New System.Exception("No se puede realizar la verificación del cierre " + ex.Message)
      Return False
    Finally
      objParameters = Nothing
      objDatabase = Nothing
    End Try
    objDatabase = Nothing
  End Function


  Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)
    Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
    objParametersRegistriesDetails.Add(oParam)
  End Function

  Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection, ByVal Size As Integer)
    Dim oParam As New SqlClient.SqlParameter(Name, Type, Size)
    oParam.Value = Value
    oParam.Direction = Direction
    objParameters.Add(oParam)
  End Function

  Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
    Dim oParam = New SqlClient.SqlParameter
    oParam.ParameterName = Name
    oParam.DbType = Type
    oParam.Value = Value
    oParam.Direction = Direction
    objParameters.Add(oParam)
  End Function

  Private Function CreateRegistryPaymentDetail() As Collection
    objParametersRegistriesDetails = New Collection
    AddParameter_TX("@strDocumentNumber", System.Data.SqlDbType.VarChar, 50, "DocumentNumber")
    AddParameter_TX("@intAccountingDocumentID", System.Data.SqlDbType.Int, 4, "AccountingDocumentID")
    AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
    AddParameter_TX("@strDetail", System.Data.SqlDbType.VarChar, 50, "Detail")
    AddParameter_TX("@decAmount", System.Data.SqlDbType.Decimal, 9, "Amount")
    AddParameter_TX("@intCustomerCardsID", System.Data.SqlDbType.Int, 4, "CustomerCardsID")
    AddParameter_TX("@intPaymentMethodID", System.Data.SqlDbType.Int, 4, "PaymentMethodID")
    AddParameter_TX("@strAuthorizationCode", System.Data.SqlDbType.VarChar, 50, "AuthorizationCode")
    AddParameter_TX("@datPaymentDate", System.Data.SqlDbType.DateTime, 8, "Fecha")
    AddParameter_TX("@intTreasuryDocumentsID", System.Data.SqlDbType.Int, 4, "TreasuryDocumentId")

    Return objParametersRegistriesDetails
  End Function

  Private Function UpDatePaymentDetails(ByVal strDocumentNumber As String, ByVal intTreasuryDocumentID As Integer)
    Dim intIndex As Integer
        Dim objTreasuryDataset As New clsCreateTreassuryDatasets
        Dim objRow As DataRow

    mdsPaymentDetail1 = objTreasuryDataset.CreatePaymentMethodsTransfer

    For intIndex = 0 To mdsPaymentDetail.Tables(0).Rows.Count - 1
      objRow = mdsPaymentDetail1.Tables(0).NewRow

      objRow("DocumentNumber") = strDocumentNumber                'DocumentNumber
      objRow("PaymentMethodID") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("PaymentMethodID")
      objRow("AccountingDocumentID") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("AccountingDocumentID")
      objRow("AgencyBranchID") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("AgencyBranchID")
      objRow("Detail") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Detail")
      objRow("Amount") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Amount")
      objRow("CustomerCardsID") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("CustomerCardsID")
      objRow("AuthorizationCode") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("AuthorizationCode")
      objRow("PaymentMethodName") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("PaymentMethodName")
      objRow("Number") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Number")
      objRow("Fecha") = Me.TransferDate
      objRow("TreasuryDocumentID") = intTreasuryDocumentID

      mdsPaymentDetail1.Tables(0).Rows.Add(objRow)
    Next
  End Function

  '' Adicionado por Ing. Elkin Ramirez 
  Public Function List(ByVal InitialDate As Date, ByVal EndDate As Date) As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection
    AddParameter("@InitialDate", DbType.Date, InitialDate, ParameterDirection.Input)
    AddParameter("@FinalyDate", DbType.Date, EndDate, ParameterDirection.Input)
    AddParameter("@TransferNumber", DbType.String, "", ParameterDirection.Input)
    AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
    AddParameter("@QueryType", DbType.Int32, 2, ParameterDirection.Input)
    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_LIST_TRANSFERS"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If

  End Function

  Public Function List(ByVal bTop10 As Boolean) As DataSet '' Lista las ultimas 10 transferencias
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection
    If bTop10 = True Then '' Top 10

      AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
      AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
      AddParameter("@TransferNumber", DbType.String, "", ParameterDirection.Input)
      AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
      AddParameter("@QueryType", DbType.Int32, 3, ParameterDirection.Input)

    Else '' Numero de Transferencia

      AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
      AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
      AddParameter("@TransferNumber", DbType.String, Me.TransferNumber, ParameterDirection.Input)
      AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
      AddParameter("@QueryType", DbType.Int32, 1, ParameterDirection.Input)

    End If
    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_LIST_TRANSFERS"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

    Public Function LoadTransferDetail() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objParameters = New Collection

        AddParameter("@Id", DbType.Int32, Me.TransferID, ParameterDirection.Input)

        objDatabase.SPName = "sp_Load_DetailsTransfer"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
#End Region

End Class
