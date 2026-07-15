'Author:             ELKIN RODRIGUEZ M
'Creation Date:    11/02/2004
'Purpose:        Travel Agencies table
'Modified By:    
'Update Date:  

Imports LogAuditoria
Imports DB_Component_V2
Imports System.Data
Imports System.Data.SqlClient

Public Class clsTreasuryConciliation
    Private objAuditoria As LogAuditoria.clsLog


#Region "Variables"
    Private mintTravelagencyBranchID As Integer
    Private mintBankID As Integer
    Private mstrAccountNumber As String
    Private mstrBankingConciliationDate As DateTime
    Private mdecBalance As Decimal
    Private mdsItems As DataSet
    Private oParams As Collection
    Private decLastBalance As Decimal

    Private objParameters As Collection
    Private mstrUdlFileName As String
#End Region

#Region "Properties"
    Public Property TravelAgencyBranchID() As Integer
        Get
            Return mintTravelagencyBranchID
        End Get
        Set(ByVal Value As Integer)
            mintTravelagencyBranchID = Value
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

    Public Property AccountNumber() As String
        Get
            Return mstrAccountNumber
        End Get
        Set(ByVal Value As String)
            mstrAccountNumber = Value
        End Set
    End Property

    Public Property BankingConciliationDate() As DateTime
        Get
            Return mstrBankingConciliationDate
        End Get
        Set(ByVal Value As DateTime)
            mstrBankingConciliationDate = Value
        End Set
    End Property

    Public Property Balance() As Decimal
        Get
            Return mdecBalance
        End Get
        Set(ByVal Value As Decimal)
            mdecBalance = Value
        End Set
    End Property

    Public Property Items() As DataSet
        Get
            Return mdsItems
        End Get
        Set(ByVal Value As DataSet)
            mdsItems = Value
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
    Public Property LastBalance() As Decimal
        Get
            Return decLastBalance
        End Get
        Set(ByVal Value As Decimal)
            decLastBalance = Value
        End Set
    End Property
#End Region

#Region "Methods"

    Public Function LoadTreasuryConciliation() As Decimal
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsTreasuryConciliation As DataSet
        Dim objRow As DataRow
        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "SP_LoadLastTreasuryConciliation"
        objParameters = New Collection

        AddParameter("@intTravelAgencyBrancheID", DbType.Int32, mintTravelagencyBranchID, ParameterDirection.Input)
        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            dsTreasuryConciliation = objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsTreasuryConciliation) Then
            If dsTreasuryConciliation.Tables(0).Rows.Count <> 0 Then
                objRow = dsTreasuryConciliation.Tables(0).Rows.Item(0)
                LoadTreasuryConciliation = CType(objRow.Item("Balance"), Decimal)
            Else

                LoadTreasuryConciliation = -1

            End If
        Else
            Return False
        End If

        objDataBase = Nothing

    End Function

    Public Function LoadInitialAmount() As Decimal
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsAmountTreasuryAccount As DataSet
        Dim objRow As DataRow

        objDataBase = New DataBaseCompV2.clsDbOperation

        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objDataBase.SPName = "SP_LoadInitialAmount"

        objParameters = New Collection

        AddParameter("@intTravelAgencyBrancheID", DbType.Int32, mintTravelagencyBranchID, ParameterDirection.Input)
        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            dsAmountTreasuryAccount = objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsAmountTreasuryAccount) Then
            If dsAmountTreasuryAccount.Tables(0).Rows.Count <> 0 Then
                objRow = dsAmountTreasuryAccount.Tables(0).Rows.Item(0)
                LoadInitialAmount = CType(objRow.Item("InitialAmount"), Decimal)
            Else
                LoadInitialAmount = 0
            End If

        Else
            Return False
        End If

        objDataBase = Nothing

    End Function

    Public Function ExistTreasuryConciliation() As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsTreasuryConciliation As DataSet
        Dim objRow As DataRow

        objDataBase = New DataBaseCompV2.clsDbOperation

        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objDataBase.SPName = "SP_ExistTreasuryConciliation"

        objParameters = New Collection

        AddParameter("@intTravelAgencyBrancheID", DbType.Int32, mintTravelagencyBranchID, ParameterDirection.Input)
        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
        AddParameter("@dtBankingConciliationDate", DbType.DateTime, mstrBankingConciliationDate, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            dsTreasuryConciliation = objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsTreasuryConciliation) Then
            If dsTreasuryConciliation.Tables(0).Rows.Count <> 0 Then
                objRow = dsTreasuryConciliation.Tables(0).Rows.Item(0)
                ExistTreasuryConciliation = True
            Else
                ExistTreasuryConciliation = False
            End If
        Else
            Return False
        End If
        objDataBase = Nothing
    End Function
    Public Function ExistLastBalance() As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsTreasuryConciliation As DataSet
        Dim objRow As DataRow

        objDataBase = New DataBaseCompV2.clsDbOperation

        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objDataBase.SPName = "SP_ExistLastBalance"

        objParameters = New Collection

        AddParameter("@intTravelAgencyBrancheID", DbType.Int32, mintTravelagencyBranchID, ParameterDirection.Input)
        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            dsTreasuryConciliation = objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsTreasuryConciliation) Then
            If dsTreasuryConciliation.Tables(0).Rows.Count <> 0 Then
                objRow = dsTreasuryConciliation.Tables(0).Rows.Item(0)
                ExistLastBalance = True
            Else
                ExistLastBalance = False
            End If
        Else
            Return False
        End If
        objDataBase = Nothing
    End Function

    Public Function ExecRptConciliacionBancaria() As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsTreasuryConciliation As DataSet
        Dim objRow As DataRow
        Dim Fecha As DateTime

        objDataBase = New DataBaseCompV2.clsDbOperation

        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objDataBase.SPName = "Sp_RptConciliacionBancaria"

        objParameters = New Collection

        Fecha = mstrBankingConciliationDate.ToShortDateString

        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
        AddParameter("@datDateClearing", DbType.DateTime, mstrBankingConciliationDate, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            dsTreasuryConciliation = objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsTreasuryConciliation) Then
            If dsTreasuryConciliation.Tables(0).Rows.Count <> 0 Then
                objRow = dsTreasuryConciliation.Tables(0).Rows.Item(0)
                ExecRptConciliacionBancaria = True
            Else
                ExecRptConciliacionBancaria = False
            End If
        Else
            Return False
        End If
        objDataBase = Nothing
    End Function

    Public Function ExecRptMovimientoConciliado() As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsTreasuryConciliation As DataSet
        Dim objRow As DataRow
        Dim Fecha As DateTime

        objDataBase = New DataBaseCompV2.clsDbOperation

        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objDataBase.SPName = "Sp_RptMovimientoConciliado"

        objParameters = New Collection

        Fecha = mstrBankingConciliationDate.ToShortDateString

        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
        AddParameter("@datDateClearing", DbType.DateTime, mstrBankingConciliationDate, ParameterDirection.Input)
        AddParameter("@intSaldoInicial", DbType.Decimal, mdecBalance, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            dsTreasuryConciliation = objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsTreasuryConciliation) Then
            If dsTreasuryConciliation.Tables(0).Rows.Count <> 0 Then
                objRow = dsTreasuryConciliation.Tables(0).Rows.Item(0)
                ExecRptMovimientoConciliado = True
            Else
                ExecRptMovimientoConciliado = False
            End If
        Else
            Return False
        End If
        objDataBase = Nothing
    End Function

    Public Function ExecRptMovimientoNoConciliado() As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsTreasuryConciliation As DataSet
        Dim objRow As DataRow


        objDataBase = New DataBaseCompV2.clsDbOperation

        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objDataBase.SPName = "Sp_RptMovimientoNoConciliado"

        objParameters = New Collection

        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
        AddParameter("@intSaldoInicial", DbType.Decimal, mdecBalance, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            dsTreasuryConciliation = objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsTreasuryConciliation) Then
            If dsTreasuryConciliation.Tables(0).Rows.Count <> 0 Then
                objRow = dsTreasuryConciliation.Tables(0).Rows.Item(0)
                ExecRptMovimientoNoConciliado = True
            Else
                ExecRptMovimientoNoConciliado = False
            End If
        Else
            Return False
        End If
        objDataBase = Nothing
    End Function
    Public Function ExecRptConciliacionBancariaPost() As Boolean
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dsTreasuryConciliation As DataSet
        Dim objRow As DataRow
        Dim Fecha As DateTime

        objDataBase = New DataBaseCompV2.clsDbOperation

        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

        objDataBase.SPName = "Sp_RptConciliacionBancariaPost"

        objParameters = New Collection

        Fecha = mstrBankingConciliationDate.ToShortDateString

        AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
        AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
        AddParameter("@datDateClearing", DbType.DateTime, Fecha, ParameterDirection.Input)

        If objDataBase.ExecuteSP(objParameters) Then
            dsTreasuryConciliation = objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsTreasuryConciliation) Then
            If dsTreasuryConciliation.Tables(0).Rows.Count <> 0 Then
                objRow = dsTreasuryConciliation.Tables(0).Rows.Item(0)
                ExecRptConciliacionBancariaPost = True
            Else
                ExecRptConciliacionBancariaPost = False
            End If
        Else
            Return False
        End If
        objDataBase = Nothing
  End Function

  Public Function ExecRptMovimientoConciliadoPost() As Boolean
    Dim objDataBase As DataBaseCompV2.clsDbOperation
    Dim dsTreasuryConciliation As DataSet
    Dim objRow As DataRow
    Dim Fecha As DateTime

    Try

      objDataBase = New DataBaseCompV2.clsDbOperation

    objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

    objDataBase.SPName = "Sp_RptMovimientoConciliadoPost"

    objParameters = New Collection

    Fecha = mstrBankingConciliationDate.ToShortDateString

    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    AddParameter("@datDateClearing", DbType.DateTime, mstrBankingConciliationDate, ParameterDirection.Input)
    AddParameter("@intSaldoInicial", DbType.Decimal, mdecBalance, ParameterDirection.Input)

    If objDataBase.ExecuteSP(objParameters) Then
      dsTreasuryConciliation = objDataBase.Dataset
    Else
      Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
      Return False
    End If

    If Not IsNothing(dsTreasuryConciliation) Then
      If dsTreasuryConciliation.Tables(0).Rows.Count <> 0 Then
        objRow = dsTreasuryConciliation.Tables(0).Rows.Item(0)
        Return True
        Else
          Throw New System.Exception("No se Encontro Movimiento Conciliado para esa cuenta en la fecha indicada")
          Return False
        End If
      Else
      Return False
      End If
    Catch ex As Exception
      Throw New System.Exception(ex.Message)
    Finally
      objDataBase = Nothing
    End Try
  End Function

  Public Function ExecRptMovimientoNoConciliadoPost() As Boolean
    Dim objDataBase As DataBaseCompV2.clsDbOperation
    Dim dsTreasuryConciliation As DataSet
    objDataBase = New DataBaseCompV2.clsDbOperation
    objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
    objDataBase.SPName = "Sp_RptMovimientoNoConciliadoPost"
    objParameters = New Collection

    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    AddParameter("@intSaldoInicial", DbType.Decimal, mdecBalance, ParameterDirection.Input)

    If objDataBase.ExecuteSP(objParameters) Then
      dsTreasuryConciliation = objDataBase.Dataset
    Else
      Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
      Return False
    End If

    If Not IsNothing(dsTreasuryConciliation) Then
      If dsTreasuryConciliation.Tables(0).Rows.Count <> 0 Then
        Return True
      Else
        Return False
      End If
    Else
      Return False
    End If
    objDataBase = Nothing
  End Function
  Public Function ListTreasuryConciliation() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    'AddParameter("@intTravelAgencyBrancheID", DbType.Int32, mintTravelagencyBranchID, ParameterDirection.Input)
    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    'AddParameter("@dtBankingConciliationDate", DbType.DateTime, mstrBankingConciliationDate, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListTreasuryConciliation"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If

    objDatabase = Nothing
  End Function

  Public Function SaveItems(ByVal strUsuario As String) As Boolean
    Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim oLog As LogAuditoria.clsLog
    Const BankingConciliation As Int16 = 172

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    If objDatabase.OpenCx_Tx() Then
      objDatabase.BeginTrans()
      Try

        'Insert en la tabla BankingConciliation
        oParams = New Collection
        AddTxParameterSptx("@intTravelAgencyBrancheID", SqlDbType.Int, mintTravelagencyBranchID, 4, ParameterDirection.Input)
        AddTxParameterSptx("@intBankID", SqlDbType.Int, mintBankID, 4, ParameterDirection.Input)
        AddTxParameterSptx("@strAccountNumber", SqlDbType.VarChar, mstrAccountNumber, 50, ParameterDirection.Input)
        AddTxParameterSptx("@dtBankingConciliationDate", SqlDbType.DateTime, mstrBankingConciliationDate, 8, ParameterDirection.Input)
        AddTxParameterSpDec("@decBalance", SqlDbType.Decimal, 9, mdecBalance, CType(15, Byte), CType(4, Byte))
        AddTxParameterSpDec("@decLastBalance", SqlDbType.Decimal, 9, LastBalance, CType(15, Byte), CType(4, Byte))

        objDatabase.SPName = "sp_SaveConciliation"
        objDatabase.ExecuteSP_Tx(oParams, False)

        'Actualiza los campos en la tabla treasuryAccountsMovements
        objDatabase.InsertParameters = CreateUpdateParams()
        objDatabase.InsertSpName_Tx = "sp_UpdateBankingConciliation"
        objDatabase.UpdateDs(mdsItems.Tables(0), False)

        'Guarda en el log de Auditoria
        oLog = New LogAuditoria.clsLog
        oLog.UdlFileName = mstrUdlFileName
        oLog.DocumentValue = mintBankID
        oLog.TypeCode = BankingConciliation
        oLog.User = strUsuario
        oLog.Save()

        objDatabase.CommmitTrans()

      Catch ex As Exception
        objDatabase.RollBackTrans()
        MsgBox(ex.Message)
        Return False

      Finally
        objDatabase.CloseCx_Tx()
        objDatabase = Nothing
      End Try
      Return True
    Else
      Return False
    End If

  End Function

  Public Function SaveSelectedItems(ByVal strUsuario As String) As Boolean
    Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim oLog As LogAuditoria.clsLog
    Const BankingConciliation As Int16 = 172

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    If objDatabase.OpenCx_Tx() Then
      objDatabase.BeginTrans()
      Try

        'Actualiza el campo Selected de la tabla treasuryAccountsMovements
        objDatabase.InsertParameters = CreateUpdateItemsParams()
        objDatabase.InsertSpName_Tx = "sp_UpdateSelectedItems"
        objDatabase.UpdateDs(mdsItems.Tables(0), False)

        'Guarda en el log de Auditoria
        oLog = New LogAuditoria.clsLog
        oLog.UdlFileName = mstrUdlFileName
        oLog.DocumentValue = mintBankID
        oLog.TypeCode = BankingConciliation
        oLog.User = strUsuario
        oLog.Save()

        objDatabase.CommmitTrans()

      Catch ex As Exception
        objDatabase.RollBackTrans()
        MsgBox(ex.Message)
        Return False

      Finally
        objDatabase.CloseCx_Tx()
        objDatabase = Nothing
      End Try
      Return True
    Else
      Return False
    End If

  End Function

  Public Function SaveNoSelectedItems(ByVal strUsuario As String) As Boolean
    Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim oLog As LogAuditoria.clsLog
    Const BankingConciliation As Int16 = 172

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    If objDatabase.OpenCx_Tx() Then
      objDatabase.BeginTrans()
      Try

        'Actualiza el campo Selected de la tabla treasuryAccountsMovements
        objDatabase.InsertParameters = CreateUpdateItemsParams()
        objDatabase.InsertSpName_Tx = "sp_Save"
        objDatabase.UpdateDs(mdsItems.Tables(0), False)

        'Guarda en el log de Auditoria
        oLog = New LogAuditoria.clsLog
        oLog.UdlFileName = mstrUdlFileName
        oLog.DocumentValue = mintBankID
        oLog.TypeCode = BankingConciliation
        oLog.User = strUsuario
        oLog.Save()

        objDatabase.CommmitTrans()

      Catch ex As Exception
        objDatabase.RollBackTrans()
        MsgBox(ex.Message)
        Return False

      Finally
        objDatabase.CloseCx_Tx()
        objDatabase = Nothing
      End Try
      Return True
    Else
      Return False
    End If

  End Function
  Public Function SaveLastBalance() As Boolean
    Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim oLog As LogAuditoria.clsLog
    Const BankingConciliation As Int16 = 172

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    If objDatabase.OpenCx_Tx() Then
      objDatabase.BeginTrans()
      Try

        'Insert en la tabla BankingConciliation
        oParams = New Collection
        AddTxParameterSptx("@intTravelAgencyBrancheID", SqlDbType.Int, mintTravelagencyBranchID, 4, ParameterDirection.Input)
        AddTxParameterSptx("@intBankID", SqlDbType.Int, mintBankID, 4, ParameterDirection.Input)
        AddTxParameterSptx("@strAccountNumber", SqlDbType.VarChar, mstrAccountNumber, 50, ParameterDirection.Input)
        AddTxParameterSpDec("@decLastBalance", SqlDbType.Decimal, 9, LastBalance, CType(15, Byte), CType(4, Byte))

        objDatabase.SPName = "sp_SaveLastBalance"
        objDatabase.ExecuteSP_Tx(oParams, False)


        objDatabase.CommmitTrans()

      Catch ex As Exception
        objDatabase.RollBackTrans()
        MsgBox(ex.Message)
        Return False

      Finally
        objDatabase.CloseCx_Tx()
        objDatabase = Nothing
      End Try
      Return True
    Else
      Return False
    End If

  End Function
  Public Function LoadTreasuryMovement() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    'AddParameter("@intTravelAgencyBrancheID", DbType.Int32, mintTravelagencyBranchID, ParameterDirection.Input)
    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    'AddParameter("@dtBankingConciliationDate", DbType.DateTime, mstrBankingConciliationDate, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_LoadTreasuryMovement"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If

    objDatabase = Nothing

  End Function

  Private Function CreateUpdateParams() As Collection
    oParams = New Collection

    AddTxParameter("@intBankID", SqlDbType.Int, 4, "BankID")
    AddTxParameter("@strAccountNumber", SqlDbType.VarChar, 50, "AccountNumber") 'Adición SR 29112005
    AddTxParameter("@strDocumentNumber", SqlDbType.VarChar, 50, "DocumentNumber")
    AddTxParameter("@strDocumentType", SqlDbType.VarChar, 50, "DocumentType")
    AddTxParameter("@intClearing", SqlDbType.Bit, 1, "Clearing")
    AddTxParameter("@datDate", SqlDbType.DateTime, 8, "DateClearing")
    AddTxParameter("@intSelected", SqlDbType.Bit, 1, "Selected")

    Return oParams
  End Function

  Private Function CreateUpdateItemsParams() As Collection
    oParams = New Collection

    AddTxParameter("@intBankID", SqlDbType.Int, 4, "BankID")
    AddTxParameter("@strAccountNumber", SqlDbType.VarChar, 50, "AccountNumber")
    AddTxParameter("@strDocumentNumber", SqlDbType.VarChar, 50, "DocumentNumber")
    AddTxParameter("@strDocumentType", SqlDbType.VarChar, 50, "DocumentType")
    AddTxParameter("@intSelected", SqlDbType.Bit, 1, "Selected")

    Return oParams
  End Function

  Private Function AddTxParameter(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

    Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
    oParams.Add(oParam)

  End Function

  Private Function AddTxParameterSptx(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As Object, ByVal size As Integer, ByVal Direction As Data.ParameterDirection)

    Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
    oParam.Value = Value
    oParam.Direction = Direction
    oParams.Add(oParam)

  End Function

  Private Function AddTxParameterSpDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, _
                         ByVal Value As Object, ByVal Pres As Byte, ByVal Scale As Byte)

    Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
    oParam.Precision = Pres
    oParam.Scale = Scale
    oParam.Value = Value
    oParams.Add(oParam)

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
