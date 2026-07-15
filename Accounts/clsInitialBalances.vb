Imports DB_Component_V2

'Autor:             Manuel Borroto
'Fecha Creacion:    08/03/2004
'Proposito:         Objeto de manejo de la tabla características de grupos de cuentas (puc)
'Modificado por:    Sandra Rincón 
'Fecha Modificado:  12/04/2004

Public Class clsInitialBalances

#Region "Variables"
  Private mintID As Integer

  Private mintTravelAgencyBranchID As Integer
  Private mstrTravelAgencyBranchName As String

  Private mintTravelAgencyID As Integer
  Private mstrTravelAgencyName As String

  Private mdatDate As DateTime

  Private mintAccountID As Integer
  Private mstrAccountCode As String
  Private mstrAccountName As String

  Private mintThirdPartyID As Integer
  Private mstrThirdPartyName As String

  Private mblnCostCenter As Boolean

  Private mdecInitialBalance As Decimal
  Private mdecDebits As Decimal
  Private mdecCredits As Decimal

  Private mdsCostCenterInitialBalance As DataSet
  Private objParametersCostCenterInitialBalance As Collection
  Private objParametersCostCenterInitialBalance1 As Collection
  Private objParametersCostCenterInitialBalance2 As Collection

  Private mstrUdlFileName As String
  Private objParameters As Collection
  Private objAuditoria As LogAuditoria.clsLog

#End Region

#Region "Properties"

  Public Property ID() As Integer
    Get
      Return mintID
    End Get
    Set(ByVal value As Integer)
      mintID = value
    End Set
  End Property

  Public Property TravelAgencyBranchID() As Integer
    Get
      Return mintTravelAgencyBranchID
    End Get
    Set(ByVal value As Integer)
      mintTravelAgencyBranchID = value
    End Set
  End Property

  Public Property TravelAgencyBranchName() As String
    Get
      Return mstrTravelAgencyBranchName
    End Get
    Set(ByVal Value As String)
      mstrTravelAgencyBranchName = Value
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

  Public Property TravelAgencyName() As String
    Get
      Return mstrTravelAgencyName
    End Get
    Set(ByVal Value As String)
      mstrTravelAgencyName = Value
    End Set
  End Property

  Public Property [Date]() As DateTime
    Get
      Return mdatDate
    End Get
    Set(ByVal value As DateTime)
      mdatDate = value
    End Set
  End Property

  Public Property InitialBalanceCostCenter() As DataSet
    Get
      Return mdsCostCenterInitialBalance
    End Get
    Set(ByVal Value As DataSet)
      mdsCostCenterInitialBalance = Value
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

  Public Property AccountCode() As String
    Get
      Return mstrAccountCode
    End Get
    Set(ByVal Value As String)
      mstrAccountCode = Value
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

  Public Property ThirdPartyID() As Integer
    Get
      Return mintThirdPartyID
    End Get
    Set(ByVal Value As Integer)
      mintThirdPartyID = Value
    End Set
  End Property

  Public Property CostCenter() As Boolean
    Get
      Return mblnCostCenter
    End Get
    Set(ByVal Value As Boolean)
      mblnCostCenter = Value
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

  Public Property CostCenterInitialBalance() As DataSet
    Get
      Return mdsCostCenterInitialBalance
    End Get
    Set(ByVal Value As DataSet)
      mdsCostCenterInitialBalance = Value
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
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objParameter As SqlClient.SqlParameter
    Dim ColParametersCostCenterInitialBalance As Collection
    Dim ColParametersCostCenterInitialBalance2 As Collection
    Dim intDatesOfAccountantReportID As Integer
    Dim colDeletePaymParams As Collection

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    Else

      objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

      objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

      If objDatabase.OpenCx_Tx() Then
        objDatabase.BeginTrans()
        Try
          objDatabase.SPName = "sp_SaveInitialCountableBalance"
          objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
          objParameters = New Collection

          AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Output)
          AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
          AddParameter("@datDate", DbType.DateTime, mdatDate, ParameterDirection.Input)
          AddParameter("@intAccountID", DbType.Int32, mintAccountID, ParameterDirection.Input)
          AddParameter("@intThirdPartyID", DbType.Int32, mintThirdPartyID, ParameterDirection.Input)
          AddParameter("@decInitialBalance", DbType.Decimal, mdecInitialBalance, ParameterDirection.Input)
          AddParameter("@decDebits", DbType.Decimal, mdecDebits, ParameterDirection.Input)
          AddParameter("@decCredits", DbType.Decimal, mdecCredits, ParameterDirection.Input)
          AddParameter("@intTransaction", DbType.Int32, 0, ParameterDirection.Output)

          objDatabase.ExecuteSP_Tx(objParameters, False)

          ColParametersCostCenterInitialBalance = CreateRegistryCostCenterParams()
          ColParametersCostCenterInitialBalance2 = CreateRegistryCostCenterParams2()
          colDeletePaymParams = CreateDeletePaymParams()

          objParameter = objParameters.Item(objParameters.Count - 8)
          intDatesOfAccountantReportID = objParameter.Value

          Call mUpdateDataSetInitialBalanceByCostCenter(intDatesOfAccountantReportID)

          '16/08/2006 Daniel Torres Se agrego la posibilidad de eliminar los centros de costo de la BD de saldos Iniciales
          objDatabase.UpdateParameters = Nothing
          objDatabase.InsertParameters = Nothing
          objDatabase.UpdateSpName_Tx = ""
          objDatabase.InsertParameters = ColParametersCostCenterInitialBalance
          objDatabase.InsertSpName_Tx = "sp_InsertInitialCountableBalanceByCostCenter"

          objDatabase.UpdateDs(mdsCostCenterInitialBalance.Tables(0), False)
          objDatabase.UseDeleteCommand = False

          ColParametersCostCenterInitialBalance = Nothing

          objDatabase.CommmitTrans()

            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)

            If objParameter.Value = 2 Then
              objAuditoria.DocumentValue = Me.AccountCode
              objAuditoria.TypeCode = 146
              objAuditoria.User = strUser
            End If

            objAuditoria.UdlFileName = Me.mstrUdlFileName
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
    End If
  End Function

  Private Function CreateDeletePaymParams() As Collection
    objParametersCostCenterInitialBalance1 = New Collection
    AddParameter_TX1("@DatesOfAccountantsID", System.Data.SqlDbType.Int, 4, "DatesOfAccountantsID")
    AddParameter_TX1("@CostCenterID", System.Data.SqlDbType.Int, 4, "CostCenterID")
    Return objParametersCostCenterInitialBalance1
  End Function

  Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection, ByVal Size As Integer)

    Dim oParam As New SqlClient.SqlParameter(Name, Type, Size)

    oParam.Value = Value

    oParam.Direction = Direction

    objParameters.Add(oParam)
  End Function

  Public Function ValidateExistAccountBalance() As Integer
    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim dsBalance As DataSet

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_VerifyAccountBalance"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
    AddParameter("@intAccountID", DbType.Int32, mintAccountID, ParameterDirection.Input)
    AddParameter("@intThirdPartyID", DbType.String, mintThirdPartyID, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then
      dsBalance = objDatabase.Dataset

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

    If Not IsNothing(dsBalance) Then
      If dsBalance.Tables(0).Rows.Count > 0 Then
        Return dsBalance.Tables(0).Rows(0).Item(0)

      Else
        Return 0
      End If

    Else
      Return False
    End If

    objDatabase = Nothing
  End Function

  Public Function MaxDateAccountBalance() As DateTime
    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim dsBalance As DataSet

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_MaxDateOfAccountantBalance"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    If objDatabase.ExecuteSP(objParameters) Then
      dsBalance = objDatabase.Dataset

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If

    If Not IsNothing(dsBalance) Then
      If dsBalance.Tables(0).Rows.Count > 0 Then
        If Not IsDBNull(dsBalance.Tables(0).Rows(0).Item(0)) Then
          Return dsBalance.Tables(0).Rows(0).Item(0)
        Else
          Return Now
        End If
      Else
        Return Now
      End If

    Else
      Return Now
    End If

    objDatabase = Nothing
  End Function

  Public Function ListInitialBalanceByTravelAgency() As DataSet
    Dim objDatabase As New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListInitialBalanceByTravelAgency"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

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
    objDatabase.SPName = "sp_LoadInitialBalance"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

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

        Me.ID = objRow.Item("ID")

        If Not IsDBNull(objRow.Item("AccountID")) Then
          Me.AccountID = objRow.Item("AccountID")
        End If

        If Not IsDBNull(objRow.Item("AccountCode")) Then
          Me.AccountCode = objRow.Item("AccountCode")
        End If

        If Not IsDBNull(objRow.Item("Name")) Then
          Me.AccountName = objRow.Item("Name")
        End If

        If Not IsDBNull(objRow.Item("CostCenter")) Then
          Me.CostCenter = objRow.Item("CostCenter")
        End If

        If Not IsDBNull(objRow.Item("CostCenter")) Then
          Me.CostCenter = objRow.Item("CostCenter")
        End If

        If Not IsDBNull(objRow.Item("ThirdPartyID")) Then
          Me.ThirdPartyID = objRow.Item("ThirdPartyID")
        End If

        If Not IsDBNull(objRow.Item("ThirdPartyName")) Then
          Me.ThirdPartyName = objRow.Item("ThirdPartyName")
        End If

        If Not IsDBNull(objRow.Item("DateBalance")) Then
          Me.Date = objRow.Item("DateBalance")
        End If

        If Not IsDBNull(objRow.Item("InitialBalance")) Then
          Me.InitialBalance = objRow.Item("InitialBalance")
        End If

        Return True
      End If

    Else

      Return False

    End If

    objDatabase = Nothing

  End Function

  Public Function LoadBalance() As Decimal
    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim dsInitialBalance As DataSet
    Dim objRow As DataRow

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_LoadDatesOfAccountantBalance"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    objParameters = Nothing
    objParameters = New Collection

    AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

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

        If Not IsDBNull(objRow.Item("Saldo")) Then
          LoadBalance = objRow.Item("Saldo")
        Else
          LoadBalance = 0
        End If

      Else
        LoadBalance = 0
      End If
    Else
      LoadBalance = 0
    End If

    objDatabase = Nothing
  End Function

  Public Function LoadInitialBalanceByCostCenter() As DataSet
    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim dsInitialBalance As DataSet
    Dim objRow As DataRow

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_LoadInitialBalanceByCostCenter"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intDatesOfAccountantsID", DbType.Int32, mintID, ParameterDirection.Input)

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


  Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
    Dim oParam = New SqlClient.SqlParameter

    oParam.ParameterName = Name
    oParam.DbType = Type
    oParam.Value = Value
    oParam.Direction = Direction
    objParameters.Add(oParam)
  End Function

  Private Function CreateRegistryCostCenterParams() As Collection
    objParametersCostCenterInitialBalance = New Collection

    AddParameter_TX("@DatesOfAccountantsID", System.Data.SqlDbType.Int, 4, "DatesOfAccountantsID")
    AddParameter_TX("@CostCenterID", System.Data.SqlDbType.Int, 4, "CostCenterID")
    AddParameter_TX("@InitialBalance", System.Data.SqlDbType.Decimal, 9, "InitialBalance")

    Return objParametersCostCenterInitialBalance
  End Function

  Private Function CreateRegistryCostCenterParams2() As Collection
    objParametersCostCenterInitialBalance2 = New Collection

    AddParameter_TX2("@DatesOfAccountantsID1", System.Data.SqlDbType.Int, 4, "DatesOfAccountantsID")
    AddParameter_TX2("@CostCenterID1", System.Data.SqlDbType.Int, 4, "CostCenterID")
    AddParameter_TX2("@InitialBalance1", System.Data.SqlDbType.Decimal, 9, "InitialBalance")

    Return objParametersCostCenterInitialBalance2
  End Function

  Private Sub mUpdateDataSetInitialBalanceByCostCenter(ByVal intDatesOfAccountantReportID As Integer)
    Dim intindex As Integer

    For intindex = 0 To mdsCostCenterInitialBalance.Tables(0).Rows.Count - 1
      mdsCostCenterInitialBalance.Tables(0).Rows(intindex).Item("DatesOfAccountantsID") = intDatesOfAccountantReportID
    Next
  End Sub

  Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

    Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

    objParametersCostCenterInitialBalance.Add(oParam)

  End Function

  Private Function AddParameter_TX1(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

    Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

    objParametersCostCenterInitialBalance1.Add(oParam)

  End Function

  Private Function AddParameter_TX2(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

    Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

    objParametersCostCenterInitialBalance2.Add(oParam)

  End Function
#End Region

End Class
