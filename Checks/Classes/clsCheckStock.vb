Imports DB_Component_V2

'Author:           ELKIN RODRIGUEZ M
'Creation Date:    11/02/2004
'Purpose:          Travel Agencies table
'Modified By:      Daniel Torres
'Update Date:      23/03/2003

Public Class clsCheckStock

#Region "Variables"
    Private mintID As Integer
    Private mstrAccountNumber As String
  Private mintBankID As Integer
    Private mintInitial As Integer
    Private mintFinal As Integer
    Private mintRemaining As Integer
    Private mstrCreationDate As String
  Private mintAgencyBranchID As Integer

  Private mintCheckNumber As Integer
  Private mintStateID As Integer


    Private mstrUdlFileName As String
    Private objParameters As Collection
#End Region

#Region "Properties"

    Public Property ID()
        Get
            Return mintID
        End Get
        Set(ByVal Value)
            mintID = Value
        End Set
  End Property

  Public Property StateID() As Integer
    Get
      Return mintStateID
    End Get
    Set(ByVal Value As Integer)
      mintStateID = Value
    End Set
  End Property

  Public Property CheckNumber() As Integer
    Get
      Return mintCheckNumber
    End Get
    Set(ByVal Value As Integer)
      mintCheckNumber = Value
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

  Public Property Initial() As Integer
    Get
      Return mintInitial
    End Get
    Set(ByVal Value As Integer)
      mintInitial = Value
    End Set
  End Property

  Public Property Final() As Integer
    Get
      Return mintFinal
    End Get
    Set(ByVal Value As Integer)
      mintFinal = Value
    End Set
  End Property

  Public Property Remaining() As Integer
    Get
      Return mintRemaining
    End Get
    Set(ByVal Value As Integer)
      mintRemaining = Value
    End Set
  End Property

  Public Property CreationDate() As String
    Get
      Return mstrCreationDate
    End Get
    Set(ByVal Value As String)
      mstrCreationDate = Value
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

    AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListCheckStock"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function ListChecksToIssue() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_ListChecksToIssue"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function ListIssuedChecks() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_ListChecksIssued"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function Load() As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim dsDataSet As DataSet
    Dim objRow As DataRow

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_LoadCheckStock"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      dsDataSet = objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False
    End If

    If Not IsNothing(dsDataSet) Then
      If dsDataSet.Tables(0).Rows.Count <> 0 Then
        objRow = dsDataSet.Tables(0).Rows.Item(0)

        Me.ID = objRow.Item("ID")
        Me.AccountNumber = objRow.Item("AccountNumber")
        Me.BankID = objRow.Item("BankID")
        Me.Initial = objRow.Item("Initial")
        Me.Final = objRow.Item("Final")
        Me.Remaining = objRow.Item("Remaining")
        Me.CreationDate = objRow.Item("CreationDate")

        Return True
      Else
        Throw New System.Exception("No Existe esa Cuenta")
        Return False
      End If
    Else
      Return False
    End If
  End Function

  Public Function VerifyIfCheckStockExists() As DataSet

    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
    AddParameter("@intInitial", DbType.Int32, mintInitial, ParameterDirection.Input)
    AddParameter("@intFinal", DbType.Int32, mintFinal, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_VerifyIfCheckStockExists"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function UpDateCheckState() As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog
    Dim objParameter As SqlClient.SqlParameter

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection
    AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
    AddParameter("@intStateID", DbType.Int32, mintStateID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "Sp_UpDateCheckState"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False
    Else
      objParameter = objParameters.Item(objParameters.Count)
      Return True
    End If

    objDatabase = Nothing
  End Function

  Public Function Save(ByVal strUsuario As String) As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog
    Dim objParameter As SqlClient.SqlParameter

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
    AddParameter("@intInitial", DbType.Int32, mintInitial, ParameterDirection.Input)
    AddParameter("@intFinal", DbType.Int32, mintFinal, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_InsertCheckStock"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
      objAuditoria = New LogAuditoria.clsLog

      objParameter = objParameters.Item(objParameters.Count)

      If objParameter.Value = 1 Then
        objAuditoria.DocumentValue = Me.AccountNumber + "Cantidad:" + CStr(Me.Final - Me.Initial + 1)
        objAuditoria.TypeCode = 98
        objAuditoria.User = strUsuario

      Else
        objAuditoria.DocumentValue = Me.AccountNumber + "Cantidad:" + CStr(Me.Final - Me.Initial + 1)
        objAuditoria.TypeCode = 97
        objAuditoria.User = strUsuario

      End If

      objAuditoria.UdlFileName = Me.UdlFileName
      objAuditoria.Save()

      Return True
    End If

    objDatabase = Nothing
  End Function

  Public Function VerifyIfCheckStockUse() As Boolean
    Dim objParameter As SqlClient.SqlParameter

    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
    AddParameter("@blnUsed", DbType.Boolean, 0, ParameterDirection.Output)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_VerifyIfCheckStockUsed"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      objParameter = objParameters.Item(objParameters.Count)

      Return objParameter.Value
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function Delete(ByVal strUsuario As String) As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
    
    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_DeleteCheckStock"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
      objAuditoria = New LogAuditoria.clsLog
      objAuditoria.DocumentValue = Now.ToShortDateString & Space(1) & Me.AccountNumber
      objAuditoria.TypeCode = 99
      objAuditoria.User = strUsuario

      objAuditoria.UdlFileName = Me.UdlFileName
      objAuditoria.Save()

      Return True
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
