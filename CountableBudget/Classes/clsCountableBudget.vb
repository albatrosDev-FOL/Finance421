'Autor:             Ing. Sandra Rincón
'Fecha Creacion:    01/03/2004
'Proposito:         Objeto de manejo de la tabla de Presupuesto (Budget)
'Modificado por:    
'Fecha Modificado:

Public Class clsCountableBudget

#Region "Variables"
    Private mintID As Integer 'Identificación del item de Presupuesto

    Private mintTravelAgencyID As Integer 'Identificación de la Agencia
    Private mstrTravelAgencyName As String 'Nombre de la Agencia

    Private mintCostCenterID As Integer 'Identificación del Centro de Costo
    Private mstrCostCenterCode As String
    Private mstrCostCenterName As String 'Nombre del Centro de Costo

    Private mintAccountID As Integer   'Identificación de la Cuenta a la cuál esta asociada el presupuesto
    Private mstrAccountCode As String ' Código de la cuenta
    Private mstrAccountName As String  'Nombre de la cuenta

    Private mintMonth As String 'Mes del presupuesto
    Private mintYear As Integer 'Año del Presupuesto
    Private mdecValue As Decimal  'Valor del Presupuesto

    Private mstrUdlFileName As String
    Private objParameters As Collection
#End Region

#Region "Properties"
    Public Property ID() As Integer
        Get
            Return mintID
        End Get
        Set(ByVal Value As Integer)
            mintID = Value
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

    Public Property CostCenterID() As Integer
        Get
            Return mintCostCenterID
        End Get
        Set(ByVal Value As Integer)
            mintCostCenterID = Value
        End Set
    End Property

    Public Property CostCenterCode() As String
        Get
            Return mstrCostCenterCode
        End Get
        Set(ByVal Value As String)
            mstrCostCenterCode = Value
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

    Public Property Month() As Integer
        Get
            Return mintMonth
        End Get
        Set(ByVal Value As Integer)
            mintMonth = Value
        End Set
    End Property

    Public Property Year() As Integer
        Get
            Return mintYear
        End Get
        Set(ByVal Value As Integer)
            mintYear = Value
        End Set
    End Property

    Public Property Value() As Decimal
        Get
            Return mdecValue
        End Get
        Set(ByVal Value As Decimal)
            mdecValue = Value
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

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@intAccountID", DbType.Int32, mintAccountID, ParameterDirection.Input)
        AddParameter("@intCostCenterID", DbType.Int32, mintCostCenterID, ParameterDirection.Input)
        AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)
        AddParameter("@intMonth", DbType.Int32, mintMonth, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCountableBudget"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListYearBudget() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)
        
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCountableBudgetByYear"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

  Public Function ListDetailBudgetByYear() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
    objParameters = New Collection

    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
    AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListCountableBudgetTotalByAccout"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function LoadDetailBudgetByAccountAndCostCenter() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
    objParameters = New Collection

    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
    AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)
    AddParameter("@intAccountID", DbType.Int32, mintAccountID, ParameterDirection.Input)
    AddParameter("@intCostCenterID", DbType.Int32, mintCostCenterID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_LoadDetailBudgetByAccountAndCostCenter"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function Load() As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim dsCountableBudget As DataSet
    Dim objRow As DataRow

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_LoadCountableBudget"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      dsCountableBudget = objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False
    End If

    If Not IsNothing(dsCountableBudget) Then
      If dsCountableBudget.Tables(0).Rows.Count <> 0 Then
        objRow = dsCountableBudget.Tables(0).Rows.Item(0)

        Me.ID = objRow.Item("ID")
        Me.TravelAgencyID = objRow.Item("TravelAgencyID")
        Me.TravelAgencyName = objRow.Item("TravelAgencyName")
        Me.AccountID = objRow.Item("AccountID")
        Me.AccountCode = objRow.Item("AccountCode")
        Me.AccountName = objRow.Item("AccountName")
        Me.CostCenterID = objRow.Item("CostCenterID")
        Me.CostCenterCode = objRow.Item("CostCenterCode")
        Me.CostCenterName = objRow.Item("CostCenterName")
        Me.Month = objRow.Item("Month")
        Me.Year = objRow.Item("Year")
        Me.Value = objRow.Item("Value")

        Return True
      Else
        Throw New System.Exception("No existe presupuesto en el sistema")
        Return False

      End If
    Else
      Return False
    End If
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

    AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
    AddParameter("@intAccountID", DbType.Int32, mintAccountID, ParameterDirection.Input)
    AddParameter("@intCostCenterID", DbType.Int32, mintCostCenterID, ParameterDirection.Input)
    AddParameter("@intMonth", DbType.Int32, mintMonth, ParameterDirection.Input)
    AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)
    AddParameter("@decValue", DbType.Decimal, mdecValue, ParameterDirection.Input)
    AddParameter("@intTransactionType", DbType.Int32, "0", ParameterDirection.Output)


    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_SaveCountableBudget"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
      objAuditoria = New LogAuditoria.clsLog

      objParameter = objParameters.Item(objParameters.Count - 1)

      If objParameter.Value = 1 Then
        objAuditoria.DocumentValue = Trim(mstrAccountCode) & "-" & CStr(mintYear) & "-" & CStr(mintMonth) & "-" & CStr(mdecValue)
        objAuditoria.TypeCode = 27
        objAuditoria.User = strUsuario

      Else
        objAuditoria.DocumentValue = Trim(mstrAccountCode) & "-" & CStr(mintYear) & "-" & CStr(mintMonth) & "-" & CStr(mdecValue)
        objAuditoria.TypeCode = 28
        objAuditoria.User = strUsuario

      End If

      objAuditoria.UdlFileName = mstrUdlFileName
      objAuditoria.Save()
      Return True
    End If

    objDatabase = Nothing
    objAuditoria = Nothing
  End Function

  Public Function Delete(ByVal strUsuario As String) As Boolean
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

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_DeleteCountableBudget"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
      objAuditoria = New LogAuditoria.clsLog

      objParameter = objParameters.Item(objParameters.Count - 1)


      objAuditoria.DocumentValue = Me.ID
      objAuditoria.TypeCode = 29
      objAuditoria.User = strUsuario

      objAuditoria.Save()
      Return True
    End If

    objDatabase = Nothing
    objAuditoria = Nothing
  End Function

  Public Function DeleteBugdetByYear() As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objParameter As SqlClient.SqlParameter

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
    AddParameter("@intAccountID", DbType.Int32, mintAccountID, ParameterDirection.Input)
    AddParameter("@intCostCenterID", DbType.Int32, mintCostCenterID, ParameterDirection.Input)
    AddParameter("@intYear", DbType.Int32, mintYear, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_DeleteBudgetByAccountAndCostCenter"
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
