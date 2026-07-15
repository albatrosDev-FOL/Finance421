Imports DB_Component_V2

Public Class clsSalesBudget

#Region "Variables"
  Private oparams As Collection
  Private mstrDBError As String
  Private mIntDBErrorId As String
  Private mstrUdlFileName As String
  Private mIntMonth As Date
  Private mIntProductTypeId As Integer
  Private mIntEmployeeId As Integer
  Private mdecValue As Decimal
  Private mstrEmployeeName As String
  Private mstrProductTypeName As String
#End Region

#Region "Properties"
  Public Property ProductTypeId() As Integer
    Get
      Return mIntProductTypeId
    End Get
    Set(ByVal Value As Integer)
      mIntProductTypeId = Value
    End Set
  End Property

  Public Property ProductTypeName() As String
    Get
      Return mstrProductTypeName
    End Get
    Set(ByVal Value As String)
      mstrProductTypeName = Value
    End Set
  End Property

  Public Property Month() As Date
    Get
      Return mIntMonth
    End Get
    Set(ByVal Value As Date)
      mIntMonth = Value
    End Set
  End Property

  Public Property EmployeeId() As Integer
    Get
      Return mIntEmployeeId
    End Get
    Set(ByVal Value As Integer)
      mIntEmployeeId = Value
    End Set
  End Property

  Public Property BudgetValue() As Decimal
    Get
      Return mdecValue
    End Get
    Set(ByVal Value As Decimal)
      mdecValue = Value
    End Set
  End Property

  Public Property DBError() As String
    Get
      Return mstrDBError
    End Get
    Set(ByVal Value As String)
      mstrDBError = Value

    End Set
  End Property

  Public Property DBErrorId() As Integer
    Get
      Return mIntDBErrorId
    End Get
    Set(ByVal Value As Integer)
      mIntDBErrorId = Value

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

  Public Property EmployeeName() As String
    Get
      Return mstrEmployeeName
    End Get
    Set(ByVal Value As String)
      mstrEmployeeName = Value
    End Set
  End Property

#End Region

#Region "Methodos"
  Public Function ListSalesProductTypes() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
    objDatabase.SPName = "SP_LIST_SALESPRODUCTSTYPES"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP() Then
      Return objDatabase.Dataset
    Else
      objDatabase = Nothing
      Return Nothing
    End If

  End Function

  Public Function List(ByVal TravelAgyBranchId As Integer) As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
    oparams = New Collection

    AddTxParameter("@TRAVELAGENCYBRANCHID", SqlDbType.Int, TravelAgyBranchId, 4)
    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
    objDatabase.SPName = "SP_LIST_SALES_BUDGET"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(oparams) Then
      Return objDatabase.Dataset
    Else
      objDatabase = Nothing
      Return Nothing
    End If
  End Function

  Public Function Load(ByVal intMont As Integer, _
                       ByVal intYear As Integer) As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim dsSalesBudget As DataSet
    Dim objRow As DataRow

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    oparams = New Collection

    AddTxParameter("@intEmployeeID", SqlDbType.Int, mIntEmployeeId, 4)
    AddTxParameter("@intProductTypeID", SqlDbType.Int, mIntProductTypeId, 4)
    AddTxParameter("@intMonth", SqlDbType.Int, intMont, 4)
    AddTxParameter("@intYear", SqlDbType.Int, intYear, 4)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
    objDatabase.SPName = "sp_Load_Sales_Budget"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(oparams) Then
      dsSalesBudget = objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False
    End If

    If Not IsNothing(dsSalesBudget) Then
      If dsSalesBudget.Tables(0).Rows.Count <> 0 Then
        objRow = dsSalesBudget.Tables(0).Rows.Item(0)
        Me.EmployeeId = objRow.Item("EmployeeId")
        Me.ProductTypeId = objRow.Item("ProductTypeId")
        Me.Month = objRow.Item("Month")
        Me.BudgetValue = objRow.Item("BudgetValue")
        Return True
      Else
        Throw New System.Exception("No existe ese aeropuerto")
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
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    oparams = New Collection

    AddTxParameter("@EMPLOYEEID", SqlDbType.Int, Me.EmployeeId, 4)
    AddTxParameter("@PRODUCTTYPEID", SqlDbType.Int, Me.ProductTypeId, 4)
    AddTxParameter("@MONTH", SqlDbType.DateTime, Me.Month, 9)
    AddTxParameterDec("@BUDGETVALUE", SqlDbType.Decimal, Me.BudgetValue, 9, CType(20, Byte), CType(4, Byte))
    AddParameter("@Transaction", SqlDbType.Int, 0, ParameterDirection.Output)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
    objDatabase.SPName = "SP_INS_SALESBUDGET"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(oparams) Then
      objAuditoria = New LogAuditoria.clsLog

      objParameter = oparams.Item(oparams.Count)

      If objParameter.Value = 1 Then
        objAuditoria.TypeCode = 193
      Else
        objAuditoria.TypeCode = 167
      End If

      objAuditoria.DocumentValue = Me.EmployeeName + " Prod: " + Me.ProductTypeName + " Mes:" + Me.Month.Month.ToString + " Pres: " + Me.BudgetValue.ToString
      objAuditoria.User = strUsuario
      objAuditoria.UdlFileName = Me.UdlFileName
      objAuditoria.Save()
      objAuditoria = Nothing
      Return True
    Else
        objDatabase = Nothing
        Return False
      End If
  End Function
#End Region

#Region "DATABASE"
  Private Function AddOParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
    Dim oParam As New SqlClient.SqlParameter(Name, Value)
    oParam.DbType = Type
    oparams.Add(oParam)
  End Function
  Private Function AddTxParameter(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As Object, ByVal size As Integer)
    Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
    oParam.Value = Value
    oparams.Add(oParam)
  End Function

  Private Function AddTxParameterDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal value As Decimal, ByVal size As Integer, ByVal Pres As Byte, ByVal Scale As Byte)
    Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
    oParam.Precision = Pres
    oParam.Scale = Scale
    oParam.Value = value
    oparams.Add(oParam)
  End Function

  Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
    Dim oParam = New SqlClient.SqlParameter

    oParam.ParameterName = Name

    oParam.DbType = Type

    oParam.Value = Value

    oParam.Direction = Direction

    oparams.Add(oParam)
  End Function

#End Region
End Class
