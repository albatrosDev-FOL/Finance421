Imports DB_Component_V2

'Autor:             Sandra Rincón 
'Fecha Creacion:    22/03/2005
'Proposito:         Clase que maneja la tabla de saldos iniciales por centro de costo
'Modificado por:    Sandra Rincón 
'Fecha Modificado:  22/03/2005

Public Class clsInitialBalanceByCostCenter

#Region "Variables"
  Private mintDatesOfAccountantsID As Integer

  Private mintTravelAgencyID As Integer

  Private mintCostCenterID As Integer
  Private mstrCostCenterName As String

  Private mintAccountID As Integer
  Private mstrAccountName As String
  Private mstrAccountCode As String

  Private mdecInitialBalance As Decimal
  Private mdecDebits As Decimal
  Private mdecCredits As Decimal

  Private mblnEdit As Boolean

  Private mstrUdlFileName As String
  Private objParameters As Collection
  Private objAuditoria As LogAuditoria.clsLog
#End Region

#Region "Properties"
  Public Property DatesOfAccountantsID() As Integer
    Get
      Return mintDatesOfAccountantsID
    End Get
    Set(ByVal value As Integer)
      mintDatesOfAccountantsID = value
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

  Public Property CostCenterID() As Integer
    Get
      Return mintCostCenterID
    End Get
    Set(ByVal value As Integer)
      mintCostCenterID = value
    End Set
  End Property

  Public Property CostCenterName() As String
    Get
      Return mstrCostCenterName
    End Get
    Set(ByVal Value As String)
      mstrCostCenterName = Value
    End Set
  End Property

  Public Property AccountID() As Integer
    Get
      Return mintAccountID
    End Get
    Set(ByVal Value As Integer)
      mintAccountID = Value
    End Set
  End Property

  Public Property AccountName() As String
    Get
      Return mstrAccountName
    End Get
    Set(ByVal Value As String)
      mstrAccountName = Value
    End Set
  End Property

  Public Property AccountCode() As String
    Get
      Return mstrAccountCode
    End Get
    Set(ByVal Value As String)
      mstrAccountCode = Value
    End Set
  End Property

  Public Property InitialBalance() As Decimal
    Get
      Return mdecInitialBalance
    End Get
    Set(ByVal Value As Decimal)
      mdecInitialBalance = Value
    End Set
  End Property

  Public Property Credits() As Decimal
    Get
      Return mdecCredits
    End Get
    Set(ByVal Value As Decimal)
      mdecCredits = Value
    End Set
  End Property

  Public Property Debits() As Decimal
    Get
      Return mdecDebits
    End Get
    Set(ByVal Value As Decimal)
      mdecDebits = Value
    End Set
  End Property

  Public Property Edit() As Boolean
    Get
      Return mblnEdit
    End Get
    Set(ByVal Value As Boolean)
      mblnEdit = Value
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

  Public Function Save(ByVal strUser As String) As Boolean
    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim objParameter As SqlClient.SqlParameter

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_InsertInitialCountableBalanceByCostCenter"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@intDatesOfAccountantsID", DbType.Int32, mintDatesOfAccountantsID, ParameterDirection.Input)
    AddParameter("@intCostCenterID", DbType.Int32, mintCostCenterID, ParameterDirection.Input)
    AddParameter("@decInitialBalance", DbType.Decimal, mdecInitialBalance, ParameterDirection.Input)
    AddParameter("@decDebits", DbType.Decimal, mdecDebits, ParameterDirection.Input)
    AddParameter("@decCredits", DbType.Decimal, mdecCredits, ParameterDirection.Input)
    AddParameter("@blnEdit", DbType.Boolean, mblnEdit, ParameterDirection.Input)
    AddParameter("@intTransaction", DbType.Int32, 0, ParameterDirection.Output)

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
      objAuditoria = New LogAuditoria.clsLog

      objParameter = objParameters.Item(objParameters.Count)

      If objParameter.Value = 2 Then
        objAuditoria.DocumentValue = Me.DatesOfAccountantsID & Me.CostCenterID
        objAuditoria.TypeCode = 170
        objAuditoria.User = strUser
      End If

      objAuditoria.UdlFileName = Me.mstrUdlFileName
      objAuditoria.Save()
      objAuditoria = Nothing
      Return True
    End If

    objDatabase = Nothing

  End Function

  Public Function ValidateExistCostCenterBalance() As Boolean
    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim dsBalance As DataSet

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_VerifyCostCenterBalance"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intDatesOfAccountantsID", DbType.Int32, mintDatesOfAccountantsID, ParameterDirection.Input)
    AddParameter("@intCostCenterID", DbType.Int32, mintCostCenterID, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then
      dsBalance = objDatabase.Dataset

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

    If Not IsNothing(dsBalance) Then
      If dsBalance.Tables(0).Rows.Count > 0 Then
        Return True

      Else
        Return False
      End If

    Else
      Return False
    End If

    objDatabase = Nothing
  End Function

  Public Function ListInitialBalanceByCostCenter() As DataSet
    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListInitialBalanceByCostCenter"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
    AddParameter("@intDatesOfAccountantsID", DbType.Int32, mintDatesOfAccountantsID, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then
      If Not IsNothing(objDatabase.Dataset) Then
        Return objDatabase.Dataset
      End If
    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If
    objDatabase = Nothing
  End Function

  Public Function Load() As Boolean
    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim dsInitialBalance As DataSet
    Dim objRow As DataRow

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_LoadInitialBalanceByCostCenter"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intDatesOfAccountantsID", DbType.Int32, mintDatesOfAccountantsID, ParameterDirection.Input)
    AddParameter("@intCostCenterID", DbType.Int32, mintCostCenterID, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then
      If Not IsNothing(objDatabase.Dataset) Then
        dsInitialBalance = objDatabase.Dataset
      End If
    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If


    If Not IsNothing(dsInitialBalance) Then
      If dsInitialBalance.Tables(0).Rows.Count <> 0 Then
        objRow = dsInitialBalance.Tables(0).Rows.Item(0)

        Me.DatesOfAccountantsID = objRow.Item("DatesOfAccountantsID")

        If Not IsDBNull(objRow.Item("AccountID")) Then
          Me.AccountID = objRow.Item("AccountID")
        End If

        If Not IsDBNull(objRow.Item("AccountCode")) Then
          Me.AccountCode = objRow.Item("AccountCode")
        End If

        If Not IsDBNull(objRow.Item("AccountName")) Then
          Me.AccountName = objRow.Item("AccountName")
        End If

        If Not IsDBNull(objRow.Item("DatesOfAccountantsID")) Then
          Me.DatesOfAccountantsID = objRow.Item("DatesOfAccountantsID")
        End If

        If Not IsDBNull(objRow.Item("CostCenterID")) Then
          Me.CostCenterID = objRow.Item("CostCenterID")
        End If

        If Not IsDBNull(objRow.Item("CostCenterName")) Then
          Me.CostCenterName = objRow.Item("CostCenterName")
        End If

        If Not IsDBNull(objRow.Item("InitialBalance")) Then
          Me.InitialBalance = objRow.Item("InitialBalance")
        End If

        If Not IsDBNull(objRow.Item("Debits")) Then
          Me.Debits = objRow.Item("Debits")
        End If

        If Not IsDBNull(objRow.Item("Credits")) Then
          Me.Credits = objRow.Item("Credits")
        End If

        Return True
      End If

    Else

      Return False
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
