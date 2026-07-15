'Author:         Daniel Torres De Janón
'Creation Date:  13/04/2004
'Purpose:        Realiza la inserción del pago a proveedores
'Modified By:    
'Update Date:    

Imports LogAuditoria
Imports DB_Component_V2

Public Class clsPaymentForSupplier

#Region "Variables"
  Private mintThirdPartyID As Integer
  Private mstrThirdPartyName As String
  Private mstrTreasuryAccount As String
  Private mintBankID As Integer
  Private mintStockChekID As Integer
  Private mdecTotalAmount As Decimal
  Private mintTravelAgencyBranchID As Integer
  Private mintTravelAgencyID As Integer
  Private mintCompanyID As Integer
  Private mstrCoinIATACode As String
  Private mdsSupplierPayment As DataSet
  Private mdsSettlements As DataSet

  Private mstrUdlFileName As String
  Private objParameters As Collection
  Private objParametersRegistriesDetails As Collection
#End Region

#Region "Properties"

  Public Property ThirdPartyID() As Integer
    Get
      Return mintThirdPartyID
    End Get
    Set(ByVal Value As Integer)
      mintThirdPartyID = Value
    End Set
  End Property

  Public Property ThirdPartyName() As String
    Get
      Return mstrThirdPartyName
    End Get
    Set(ByVal Value As String)
      mstrThirdPartyName = Value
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

  Public Property TotalAmount() As Decimal
    Get
      Return mdecTotalAmount
    End Get
    Set(ByVal Value As Decimal)
      mdecTotalAmount = Value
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

  Public Property SupplierPayment() As DataSet
    Get
      Return mdsSupplierPayment
    End Get
    Set(ByVal Value As DataSet)
      mdsSupplierPayment = Value
    End Set
  End Property

  Public Property TreasuryAccount() As String
    Get
      Return mstrTreasuryAccount
    End Get
    Set(ByVal Value As String)
      mstrTreasuryAccount = Value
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

  Public Property StockChekID() As Integer
    Get
      Return mintStockChekID
    End Get
    Set(ByVal Value As Integer)
      mintStockChekID = Value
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
  Public Function ListBalanceSupplier() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
    AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListBalanceSupplier"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If

    objDatabase = Nothing
  End Function

  Public Function Save(ByVal strUsuario As String) As Boolean
    Dim objDatabase As DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog
    Dim objParameter As SqlClient.SqlParameter
    Dim ColParametersRegistryDetails As Collection
    Dim strDateOfClosing As String
    Dim intDocumentNumber As Integer

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DataBaseCompV2.clsDbOperation
    objParameters = New Collection

    AddParameter("@intTravelAgenciesID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

    With objDatabase
      .UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
      .SPName = "sp_LoadDateOfClosing"
      .ExecuteSP(objParameters)

      strDateOfClosing = CType(.Dataset.Tables(0).Rows(0).Item("Day"), String) & "/" & CType(.Dataset.Tables(0).Rows(0).Item("Month"), String) & "/" & CType(.Dataset.Tables(0).Rows(0).Item("Year"), String)
    End With

    If Now <= CType(strDateOfClosing, DateTime) Then
      Throw New System.Exception("Fecha de Cierre Contable Igual o Menor a la fehca de la transacción")

      Return False
    End If

    Call mCreateDataSet()


    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

    If objDatabase.OpenCx_Tx() Then
      objDatabase.BeginTrans()
      Try
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, 0, ParameterDirection.Input)
        AddParameter("@intTransactionTypeID", DbType.Int32, 1, ParameterDirection.Input)
        AddParameter("@strIssueDate", DbType.DateTime, CType(Now, DateTime), ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrTreasuryAccount, ParameterDirection.Input)
        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@decTotalAmount", DbType.Decimal, mdecTotalAmount, ParameterDirection.Input)
        AddParameter("@intConceptID", DbType.Int32, 19, ParameterDirection.Input)
        AddParameter("@intStockChekID", DbType.Int32, mintStockChekID, ParameterDirection.Input)
        AddParameter("@intThridPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@strObservation", DbType.String, "Pago de Facturas Proveedor", ParameterDirection.Input)
        AddParameter("@strBeneficiary", DbType.String, mstrThirdPartyName, ParameterDirection.Input)
        AddParameter("@strSign", DbType.String, "-", ParameterDirection.Input)
        AddParameter("@intDocumentNumber", DbType.Int32, "0", ParameterDirection.InputOutput)
        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.Output)

        objDatabase.InsertParameters = objParameters
        objDatabase.SPName = "sp_SaveTreasuryAccountMovements"

        objDatabase.ExecuteSP_Tx(objParameters, False)

        ColParametersRegistryDetails = CreateRegistryDetailsParams()

        objDatabase.InsertParameters = ColParametersRegistryDetails
        objDatabase.InsertSpName_Tx = "sp_InsertCountableMovement"

        objParameter = objParameters.Item(objParameters.Count - 1)
        intDocumentNumber = objParameter.Value

        ' Call mUpdateDataSetCountableMovement(intDocumentNumber)

        objDatabase.UpdateDs(mdsSettlements.Tables(0), False)

        objDatabase.InsertParameters = ColParametersRegistryDetailsMovement
        objDatabase.InsertSpName_Tx = "sp_InsertMovement"

        Call mUpdateDataSetBalance(intDocumentNumber)

        objDatabase.UpdateDs(mdsSupplierPayment.Tables(0), False)

        objDatabase.CommmitTrans()
        objAuditoria = New LogAuditoria.clsLog

        objParameter = objParameters.Item(objParameters.Count)


        If objParameter.Value = 1 Then
          objAuditoria.DocumentValue = intDocumentNumber
          objAuditoria.TypeCode = 107
          objAuditoria.User = strUsuario

        Else
          objAuditoria.DocumentValue = intDocumentNumber
          objAuditoria.TypeCode = 106
          objAuditoria.User = strUsuario

        End If

        objAuditoria.UdlFileName = Me.UdlFileName

        objAuditoria.Save()

        objAuditoria = Nothing

        Return True


      Catch ex As Exception
        objDatabase.RollBackTrans()

        Throw New System.Exception("No se pudo guardar la factura del proveedor " + ex.ToString)
        Return False

      Finally
        objDatabase.CloseCx_Tx()
        objDatabase = Nothing
      End Try
    End If

    objDatabase = Nothing
  End Function

  Public Function LoadPaymentCharacteristics() As DataSet
    Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim ds As DataSet

    objDatabase.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
    objDatabase.SPName = "sp_listThirdPartyPaymentMethods"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection
    AddParameter("@ThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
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

  Private Function CreateRegistryDetailsParams() As Collection

    objParametersRegistriesDetails = New Collection

    AddParameter_TX("@intCompanyID", System.Data.SqlDbType.Int, 4, "CompanyID")
    AddParameter_TX("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
    AddParameter_TX("@intDocumentID", System.Data.SqlDbType.Int, 4, "DocumentID")
    AddParameter_TX("@strDocumentNumber", System.Data.SqlDbType.VarChar, 10, "DocumentNumber")
    AddParameter_TX("@datDate", System.Data.SqlDbType.DateTime, 8, "[Date]")
    AddParameter_TX("@intMonth", System.Data.SqlDbType.Int, 4, "[Month]")
    AddParameter_TX("@intYear", System.Data.SqlDbType.Int, 4, "[Year]")
    AddParameter_TX("@intAccountID", System.Data.SqlDbType.Int, 4, "AccountID")
    AddParameter_TX("@strAccountClass", System.Data.SqlDbType.Char, 1, "AccountClass")
    AddParameter_TX("@strAccountGroup", System.Data.SqlDbType.Char, 1, "AccountGroup")
    AddParameter_TX("@strAccountGreater", System.Data.SqlDbType.Char, 2, "AccountGreater")
    AddParameter_TX("@strSubAccount", System.Data.SqlDbType.Char, 2, "SubAccount")
    AddParameter_TX("@strAuxiliarAccount", System.Data.SqlDbType.Char, 44, "AuxiliarAccount")
    AddParameter_TX("@intThirdPartyID", System.Data.SqlDbType.Int, 4, "ThirdPartyID")
    AddParameter_TX("@intCenterCostID", System.Data.SqlDbType.Int, 4, "CenterCostID")
    AddParameter_TX("@strMovementType", System.Data.SqlDbType.Char, 1, "MovementType")
    AddParameter_TX("@decValue", System.Data.SqlDbType.Decimal, 9, "[Value]")
    AddParameter_TX("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")
    AddParameter_TX("@strDetail", System.Data.SqlDbType.VarChar, 100, "Observation")
    AddParameter_TX("@blnClosed", System.Data.SqlDbType.Bit, 100, "Closed")
    AddParameter_TX("@intTransactionID", System.Data.SqlDbType.Int, 4, "TransactionID")

    Return objParametersRegistriesDetails
  End Function

  Private Sub mUpdateDataSetBalance(ByVal intDocumentNumber As Integer)
    Dim intIndex As Integer

    Try
      For intIndex = 0 To mdsSupplierPayment.Tables(0).Rows.Count - 1
        mdsSupplierPayment.Tables(0).Rows(intIndex).Item("DocumentNumber") = CType(intDocumentNumber, String)
      Next

    Catch ex As Exception
      Throw New System.Exception(ex.ToString & " " & ex.Message)
    End Try
  End Sub

  Private Sub mCreateDataSet()
    Dim dtDataTable As DataTable
    Dim dcDataColumn As DataColumn

    mdsSettlements = New DataSet

    dtDataTable = New DataTable("Settlements")

    dcDataColumn = New DataColumn("ID", System.Type.GetType("System.Int32"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("CompanyID", System.Type.GetType("System.Int32"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("AgencyBranchID", System.Type.GetType("System.Int32"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("DocumentID", System.Type.GetType("System.Int32"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("DocumentNumber", System.Type.GetType("System.String"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("[Date]", System.Type.GetType("System.DateTime"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("[Month]", System.Type.GetType("System.Int32"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("[Year]", System.Type.GetType("System.Int32"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("AccountID", System.Type.GetType("System.Int32"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("AccountClass", System.Type.GetType("System.String"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("AccountGroup", System.Type.GetType("System.String"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("AccountGreater", System.Type.GetType("System.String"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("SubAccount", System.Type.GetType("System.String"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("AuxiliarAccount", System.Type.GetType("System.String"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("ThirdPartyID", System.Type.GetType("System.Int32"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("CenterCostID", System.Type.GetType("System.Int32"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("MovementType", System.Type.GetType("System.String"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("[Value]", System.Type.GetType("System.Decimal"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("Base", System.Type.GetType("System.Decimal"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("Observation", System.Type.GetType("System.String"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("Closed", System.Type.GetType("System.Boolean"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    dcDataColumn = New DataColumn("TransactionID", System.Type.GetType("System.Int32"))
    dcDataColumn.ReadOnly = False
    dtDataTable.Columns.Add(dcDataColumn)

    mdsSettlements.Tables.Add(dtDataTable)
    dtDataTable = Nothing
    dcDataColumn = Nothing
  End Sub

  Private Function ColParametersRegistryDetailsMovement() As Collection
    objParametersRegistriesDetails = New Collection

    AddParameter_TX("@strInvoiceNumber", System.Data.SqlDbType.VarChar, 10, "InvoiceNumber")
    AddParameter_TX("@intAccountingDocumentId", System.Data.SqlDbType.Int, 4, "AccountingDocumentId")
    AddParameter_TX("@datDate", System.Data.SqlDbType.DateTime, 8, "DateMovement")
    AddParameter_TX("@decValue", System.Data.SqlDbType.Decimal, 9, "[Value]")
    AddParameter_TX("@strDocumentNumber", System.Data.SqlDbType.VarChar, 10, "DocumentNumber")
    AddParameter_TX("@strCoinIATACode", System.Data.SqlDbType.VarChar, 3, "CoinIATACode")
    AddParameter_TX("@intTravelAgyBranchId", System.Data.SqlDbType.Int, 4, "TravelAgyBranchId")
    AddParameter_TX("@intInvoiceId", System.Data.SqlDbType.Int, 4, "InvoiceId")
    AddParameter_TX("@strOperator", System.Data.SqlDbType.VarChar, 1, "Operator")


    Return objParametersRegistriesDetails
  End Function

  Private Function AddTxParameterDec(ByVal Name As String, _
                                     ByVal Type As System.Data.SqlDbType, _
                                     ByVal Value As String, _
                                     ByVal Direction As Data.ParameterDirection, _
                                     ByVal size As Integer, _
                                     ByVal Pres As Byte, _
                                     ByVal Scale As Byte)

    Dim oParam As New SqlClient.SqlParameter(Name, Type, size)

    oParam.Value = Value

    oParam.Direction = Direction

    oParam.Precision = Pres

    oParam.Scale = Scale

    objParameters.Add(oParam)
  End Function
#End Region

End Class
