Imports DB_Component_V2

'Author:             ELKIN RODRIGUEZ M
'Creation Date:    11/02/2004
'Purpose:        Travel Agencies table
'Modified By:    
'Update Date: 

Public Class clsChecksIssueing
#Region "Variables"
  Private mintID As Integer
  Private mintCheckStockID As Integer
  Private mstrAccountNumber As String
  Private mstrIssueDate As String
  Private mintThirdPartyID As Integer
  Private mstrObservation As String
  Private mintCheckNumber As Integer
  Private mdecAmount As Decimal
  Private mstrBeneficiary As String

  Private mintBankID As Integer
  Private mintEgresoNumber As Integer
  Private mintCheckStateID As Integer
  Private mintAgencyBranchID As Integer

  Private mstrUdlFileName As String
  Private objParameters As Collection
#End Region

#Region "Properties"
  Public Property AgencyBranchID() As Integer
    Get
      Return mintAgencyBranchID
    End Get
    Set(ByVal Value As Integer)
      mintAgencyBranchID = Value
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

  Public Property EgresoNumber() As Integer
    Get
      Return mintEgresoNumber
    End Get
    Set(ByVal Value As Integer)
      mintEgresoNumber = Value
    End Set
  End Property

  Public Property CheckStateID() As Integer
    Get
      Return mintCheckStateID
    End Get
    Set(ByVal Value As Integer)
      mintCheckStateID = Value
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

  'CheckStockID 
  Public Property CheckStockID() As Integer
    Get
      Return mintCheckStockID
    End Get
    Set(ByVal Value As Integer)
      mintCheckStockID = Value
    End Set
  End Property

  'AccountNumber 
  Public Property AccountNumber() As String
    Get
      Return mstrAccountNumber
    End Get
    Set(ByVal Value As String)
      mstrAccountNumber = Value
    End Set
  End Property

  'IssueDate   
  Public Property IssueDate() As String
    Get
      Return mstrIssueDate
    End Get
    Set(ByVal Value As String)
      mstrIssueDate = Value
    End Set
  End Property

  'ThirdPartyID 
  Public Property ThirdPartyID() As Integer
    Get
      Return mintThirdPartyID
    End Get
    Set(ByVal Value As Integer)
      mintThirdPartyID = Value
    End Set
  End Property

  'Observation  
  Public Property Observation() As String
    Get
      Return mstrObservation
    End Get
    Set(ByVal Value As String)
      mstrObservation = Value
    End Set
  End Property

  'CheckNumber 
  Public Property CheckNumber() As Integer
    Get
      Return mintCheckNumber
    End Get
    Set(ByVal Value As Integer)
      mintCheckNumber = Value
    End Set
  End Property

  'Amount 
  Public Property Amount() As Decimal
    Get
      Return mdecAmount
    End Get
    Set(ByVal Value As Decimal)
      mdecAmount = Value
    End Set
  End Property

  'Beneficiary  
  Public Property Beneficiary() As String
    Get
      Return mstrBeneficiary
    End Get
    Set(ByVal Value As String)
      mstrBeneficiary = Value
    End Set
  End Property

  'UdlFileName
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
    AddParameter("@intCheckStockID", DbType.Int32, mintCheckStockID, ParameterDirection.Input)
    AddParameter("@intThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListIssuedChecks"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function LoadCheck() As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim dsDataSet As DataSet
    Dim objRow As DataRow

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intAgencyBranchID", DbType.Int32, mintAgencyBranchID, ParameterDirection.Input)
    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    AddParameter("@intCheckNumber", DbType.Int32, mintCheckNumber, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_LoadIssuedCheck"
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


        CheckStockID = objRow.Item("CheckStockID")
        BankID = objRow.Item("BankID")
        AccountNumber = objRow.Item("AccountNumber")
        IssueDate = objRow.Item("IssueDate")
        ThirdPartyID = objRow.Item("ThirdPartyID")
        Observation = objRow.Item("Observation")
        CheckNumber = objRow.Item("CheckNumber")
        Amount = objRow.Item("Amount")
        Beneficiary = objRow.Item("Beneficiary")
        EgresoNumber = objRow.Item("EgresoNumber")
        CheckStateID = objRow.Item("CheckStateID")

        Return True
      Else
        Throw New System.Exception("No Existe esa Cuenta")
        Return False
      End If
    Else
      Return False
    End If
  End Function

  Public Function Save() As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    '@intCheckStockID
    AddParameter("@intID", DbType.Int32, mintCheckStockID, ParameterDirection.Input)
    '@strAccountNumber
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    '@strIssueDate
    AddParameter("@strIssueDate", DbType.Int32, mstrIssueDate, ParameterDirection.Input)
    '@intThirdPartyID 
    AddParameter("@intThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
    '@strObservation 
    AddParameter("@strObservation", DbType.String, mstrObservation, ParameterDirection.Input)
    '@decAmount 
    AddParameter("@decAmount", DbType.Decimal, mdecAmount, ParameterDirection.Input)
    '@strBeneficiary
    AddParameter("@strBeneficiary", DbType.String, mstrBeneficiary, ParameterDirection.Input)


    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_SaveCheckStock"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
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

