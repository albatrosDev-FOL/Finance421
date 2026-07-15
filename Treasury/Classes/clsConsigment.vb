Imports LogAuditoria
Imports DB_Component_V2

Public Class clsConsigment

#Region "Variables"
  Private mdtConsigmentDate As DateTime
  Private mstrAccountNumber As String
  Private mstrObservation As String
  Private mintBankID As Integer
  Private mdecAmount As Decimal
  Private mintTravelAgencyBranchID As Integer
  Private mintTravelAgencyID As Integer
  Private mintCompanyID As Integer
  Private mdsSettlements As DataSet
  Private mintConceptID As Integer
  Private mintThirdPartyID As Integer

  Private dtDateF As DateTime
  Private mdecTRM As Decimal
  Private mintId As Integer
  Private mintConsigmentId As Integer
  Private mstrUdlFileName As String
  Private objParameters As Collection
  Private objParametersRegistriesDetails As Collection
  Private mintDocumentnumber As Integer
  Private mstrDocumentNumber As String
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
  Public Property ConsigmentID() As Integer
    Get
      Return mintConsigmentId
    End Get
    Set(ByVal Value As Integer)
      mintConsigmentId = Value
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

  Public Property ConsigmentDate() As DateTime
    Get
      Return mdtConsigmentDate
    End Get
    Set(ByVal Value As DateTime)
      mdtConsigmentDate = Value
    End Set
  End Property

  Public Property AccountNumber() As String
    Get
      Return mstrAccountNumber
    End Get
    Set(ByVal Value As String)
      mstrAccountNumber = Value
    End Set
  End Property

  Public Property BankID() As Integer
    Get
      Return mintBankID
    End Get
    Set(ByVal Value As Integer)
      mintBankID = Value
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

  Public Property Amount() As Decimal
    Get
      Return mdecAmount
    End Get
    Set(ByVal Value As Decimal)
      mdecAmount = Value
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
    Dim ColParametersRegistryDetails As Collection
    Dim strDocExist As String
    Dim strDocumentNumber As String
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

        '*****INSERTA EL MOVIMIENTO DE LA CUENTA DE DESTINO ***************
        AddParameter_PTX("@strObservation", System.Data.SqlDbType.VarChar, mstrObservation, ParameterDirection.Input, 50)
        AddParameter_PTX("@strAccount", System.Data.SqlDbType.VarChar, mstrAccountNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@intBankID", System.Data.SqlDbType.Int, mintBankID, ParameterDirection.Input, 4)
        AddParameter_PTX("@decAmount", System.Data.SqlDbType.Decimal, mdecAmount, ParameterDirection.Input, 9)
        AddParameter_PTX("@intAgencyBranchID ", System.Data.SqlDbType.Int, mintTravelAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@strDocumentNumber", System.Data.SqlDbType.VarChar, mstrDocumentNumber, ParameterDirection.Input, 50)
        AddParameter_PTX("@decTRM", System.Data.SqlDbType.Decimal, mdecTRM, ParameterDirection.Input, 9)
        AddParameter_PTX("@dtConsigmentDate", System.Data.SqlDbType.DateTime, mdtConsigmentDate, ParameterDirection.Input, 8)
        AddParameter_PTX("@strExist", System.Data.SqlDbType.VarChar, "0", ParameterDirection.InputOutput, 50)
        AddParameter_PTX("@intTreasuryDocumentID", System.Data.SqlDbType.Int, 0, ParameterDirection.InputOutput, 4)


        objDatabase.InsertParameters = objParameters
        objDatabase.SPName = "sp_SaveConsigment"
        objDatabase.ExecuteSP_Tx(objParameters, False)


        objParameter = objParameters.Item(objParameters.Count - 1)
        strDocExist = objParameter.Value

        objParameter = objParameters.Item(objParameters.Count)
        intTreasuryDocumentID = objParameter.Value

        If IsNumeric(strDocExist) Then
          If strDocExist = -1 Or strDocExist = 0 Then
            Throw New System.Exception("¡El número de la consignación ya existe, verifique el número!")
            Return False
          End If
        End If

        objDatabase.CommmitTrans()

        Return True

      Catch ex As Exception
        objDatabase.RollBackTrans()
        Throw New System.Exception("No se pudo guardar la consignación " + ex.Message)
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
    Dim ColParametersRegistryDetails As Collection
    Dim intDocExist As Integer
    Dim intDocumentNumber As Integer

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

        AddParameter_PTX("@intAgencyBranchID", System.Data.SqlDbType.Int, Me.mintTravelAgencyBranchID, ParameterDirection.Input, 4)
        AddParameter_PTX("@intConsigmentID", System.Data.SqlDbType.Int, Me.mintId, ParameterDirection.Input, 4)

        objDatabase.InsertParameters = objParameters
        objDatabase.SPName = "SP_SaveConsigmentAnulation"
        objDatabase.ExecuteSP_Tx(objParameters, False)

        objDatabase.CommmitTrans()

        Return True

      Catch ex As Exception
        objDatabase.RollBackTrans()
        Throw New System.Exception("No se puede realizar la anulación de la consignación " + ex.Message)
        Return False
      Finally
        objParameters = Nothing
        objDatabase.CloseCx_Tx()
        objDatabase = Nothing
      End Try
    End If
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

  'Private Function UpDatePaymentDetails(ByVal strDocumentNumber As String, ByVal intTreasuryDocumentID As Integer)
  '    Dim intIndex As Integer
  '    Dim objTreasuryDataset As New Treasury.clsCreateTreassuryDatasets
  '    Dim dtDataTable As DataTable
  '    Dim dcDataColumn As DataColumn
  '    Dim objRow As DataRow

  '    mdsPaymentDetail1 = objTreasuryDataset.CreatePaymentMethodsTransfer

  '    For intIndex = 0 To mdsPaymentDetail.Tables(0).Rows.Count - 1
  '        objRow = mdsPaymentDetail1.Tables(0).NewRow

  '        objRow("DocumentNumber") = strDocumentNumber                'DocumentNumber
  '        objRow("PaymentMethodID") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("PaymentMethodID")
  '        objRow("AccountingDocumentID") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("AccountingDocumentID")
  '        objRow("AgencyBranchID") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("AgencyBranchID")
  '        objRow("Detail") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Detail")
  '        objRow("Amount") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Amount")
  '        objRow("CustomerCardsID") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("CustomerCardsID")
  '        objRow("AuthorizationCode") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("AuthorizationCode")
  '        objRow("PaymentMethodName") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("PaymentMethodName")
  '        objRow("Number") = mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Number")
  '        objRow("Fecha") = Me.TransferDate
  '        objRow("TreasuryDocumentID") = intTreasuryDocumentID

  '        mdsPaymentDetail1.Tables(0).Rows.Add(objRow)
  '    Next
  'End Function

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
    AddParameter("@ConsigmentNumber", DbType.String, "", ParameterDirection.Input)
    AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
    AddParameter("@QueryType", DbType.Int32, 2, ParameterDirection.Input)
    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_LIST_CONSIGMENT"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If

  End Function

  Public Function List(ByVal bTop10 As Boolean) As DataSet '' Lista las ultimas 10 transferencias
    Dim NumberTransfer As String
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection
    If bTop10 = True Then '' Top 10

      AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
      AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
      AddParameter("@ConsigmentNumber", DbType.String, "", ParameterDirection.Input)
      AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
      AddParameter("@QueryType", DbType.Int32, 3, ParameterDirection.Input)

    Else '' Numero de Consignacion

      AddParameter("@InitialDate", DbType.Date, Now, ParameterDirection.Input)
      AddParameter("@FinalyDate", DbType.Date, Now, ParameterDirection.Input)
      AddParameter("@ConsigmentNumber", DbType.String, Me.DocumentNumber, ParameterDirection.Input)
      AddParameter("@TravelAgyBranchId", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
      AddParameter("@QueryType", DbType.Int32, 1, ParameterDirection.Input)

    End If
    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_LIST_CONSIGMENT"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function LoadConsigmentDetail() As DataSet

    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If
    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objParameters = New Collection

    AddParameter("@Id", DbType.Int16, Me.ConsigmentID, ParameterDirection.Input)

    objDatabase.SPName = "SP_LOAD_DETAILSCONSIGMENT"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function
#End Region

End Class
