'Author:         ELKIN RODRIGUEZ M
'Creation Date:  11/02/2004
'Purpose:        Customer Deposits
'Modified By:    ELKIN RODRIGUEZ M
'Update Date:    19/03/2004

Imports LogAuditoria
Imports DB_Component_V2

Public Class clsTreasuryReports

#Region "VARIABLES"


  Private mdatInitialDate As Date
  Private mdatFinalDate As Date
  Private mintBankID As Integer
  Private mstrAccountNumber As String
  Private mintAgencyBranchID As Integer
  Private mintThirdPartyID As Integer
  Private mintTransactionTypeID As Integer = 7
  Private mstrDocumentNumber As String
  Private mstrInvoiceNumber As String
  Private mintOutcomeNumber As Integer

  'TransactionID 
  Private objParametersRegistriesDetails As Collection
  Private mintTreasuryTransactionTypeID As Integer
  Private mstrMessageError As String
  Private mstrUdlFileName As String
  Private objParameters As Collection
#End Region

#Region "Properties"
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

  Public Property OutcomeNumber() As Integer
    Get
      Return mintOutcomeNumber
    End Get
    Set(ByVal Value As Integer)
      mintOutcomeNumber = Value
    End Set
  End Property

  Public Property AgencyBranchID() As Integer
    Get
      Return mintAgencyBranchID
    End Get
    Set(ByVal Value As Integer)
      mintAgencyBranchID = Value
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

  Public Property DocumentNumber() As String
    Get
      Return mstrDocumentNumber
    End Get
    Set(ByVal Value As String)
      mstrDocumentNumber = Value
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

  Public Function ListBanksBook() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
    objParameters = New Collection


    AddParameter("@datInitialDate", DbType.DateTime, mdatInitialDate, ParameterDirection.Input)
    AddParameter("@datFinalDate", DbType.DateTime, mdatFinalDate, ParameterDirection.Input)
    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
    AddParameter("@strAccountnumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListBanksBookReport"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function
#End Region

  Public Function ListTreasuryAccounts() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@strTreasuryAccountsNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    AddParameter("@intAccountTypeID", DbType.Int32, 0, ParameterDirection.Input)
    AddParameter("@intBanksID", DbType.Int32, mintBankID, ParameterDirection.Input)
    AddParameter("@intBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListTreasuryAccounts"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function ListChashMovements() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection
    AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, "", ParameterDirection.Input)
    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
    AddParameter("@intTransactionTypeID", DbType.Int32, 0, ParameterDirection.Input)
    AddParameter("@strInitialDate", DbType.String, mdatInitialDate, ParameterDirection.Input)
    AddParameter("@strFinalDate", DbType.String, mdatFinalDate, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_ListCashMovement"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function LibroDebancos() As DataSet
    Dim intIndex As Integer
    Dim strAccount As String
    Dim intBankID As Integer
    Dim dsLibrodeBancos As New DataSet
    Dim dsTreasuryAccounts As New DataSet
    Dim decSaldo As Decimal
    Dim intX As Integer
    Dim decInitialAmount As Decimal = 0

    dsLibrodeBancos = ListBanksBook()
    dsTreasuryAccounts = ListTreasuryAccounts()

    '********Rows 0 AccountNumber y 8 BankID
    For intIndex = 0 To dsTreasuryAccounts.Tables(0).Rows.Count - 1
      strAccount = dsTreasuryAccounts.Tables(0).Rows(intIndex).Item("Number")
      intBankID = dsTreasuryAccounts.Tables(0).Rows(intIndex).Item("BankID")
      decInitialAmount = dsTreasuryAccounts.Tables(0).Rows(intIndex).Item("InitialAmount")

      For intX = 0 To dsLibrodeBancos.Tables(0).Rows.Count - 1
        If dsLibrodeBancos.Tables(0).Rows(intX).Item("AccountNumber") = strAccount And dsLibrodeBancos.Tables(0).Rows(intX).Item("BankID") = intBankID Then
          If IsDBNull(dsLibrodeBancos.Tables(0).Rows(intX).Item("Credit")) = False And IsDBNull(dsLibrodeBancos.Tables(0).Rows(intX).Item("Debit")) = False Then
            decInitialAmount = decInitialAmount - CType(dsLibrodeBancos.Tables(0).Rows(intX).Item("Credit"), Decimal)
            decInitialAmount = decInitialAmount + CType(dsLibrodeBancos.Tables(0).Rows(intX).Item("Debit"), Decimal)
            dsLibrodeBancos.Tables(0).Rows(intX).Item("Balance") = decInitialAmount
            dsLibrodeBancos.Tables(0).Rows(intX).Item("InitialDate") = Me.InitialDate
            dsLibrodeBancos.Tables(0).Rows(intX).Item("FinalDate") = Me.FinalDate
          End If
        End If
      Next
    Next

    Return dsLibrodeBancos
  End Function

  Public Function CashMovement() As DataSet
    Dim intIndex As Integer
    Dim strAccount As String
    Dim intBankID As Integer
    Dim dsLibrodeBancos As New DataSet
    Dim dsTreasuryAccounts As New DataSet
    Dim decSaldo As Decimal
    Dim intX As Integer
    Dim decInitialAmount As Decimal

    dsLibrodeBancos = ListBanksBook()
    dsTreasuryAccounts = ListTreasuryAccounts()

    '********Rows 0 AccountNumber y 8 BankID
    For intIndex = 0 To dsTreasuryAccounts.Tables(0).Rows.Count - 1
      strAccount = dsTreasuryAccounts.Tables(0).Rows(intIndex).Item("Number")
      intBankID = dsTreasuryAccounts.Tables(0).Rows(intIndex).Item("BankID")
      decInitialAmount = dsTreasuryAccounts.Tables(0).Rows(intIndex).Item("InitialAmount")

      For intX = 0 To dsLibrodeBancos.Tables(0).Rows.Count - 1
        If dsLibrodeBancos.Tables(0).Rows(intX).Item("AccountNumber") = strAccount And dsLibrodeBancos.Tables(0).Rows(intX).Item("BankID") = intBankID Then

          decInitialAmount = decInitialAmount - dsLibrodeBancos.Tables(0).Rows(intX).Item("Credit") + dsLibrodeBancos.Tables(0).Rows(intX).Item("Debit")
          dsLibrodeBancos.Tables(0).Rows(intX).Item("Saldo") = decInitialAmount
        End If
      Next
    Next

    Return dsLibrodeBancos
  End Function

  Public Function ListCustomerPayedRC() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
    AddParameter("@intThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
    AddParameter("@strDocumentNumber", DbType.String, mstrDocumentNumber, ParameterDirection.Input)
    AddParameter("@strInvoicenumber", DbType.String, mstrInvoiceNumber, ParameterDirection.Input)
    AddParameter("@strInitialDate", DbType.String, mdatInitialDate, ParameterDirection.Input)
    AddParameter("@strFinalDate", DbType.String, mdatFinalDate, ParameterDirection.Input)


    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListCustomerPayedRC"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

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

    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        objParametersRegistriesDetails.Add(oParam)
    End Function
End Class
