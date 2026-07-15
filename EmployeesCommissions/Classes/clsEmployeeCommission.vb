Imports DB_Component_V2

'Autor:             Sandra Rincón
'Fecha Creacion:    17/05/2004
'Proposito:         Objeto de calculo de comisiones
'Modificado por:    
'Fecha Modificado:  

Public Class clsEmployeeCommission

#Region "Variables"

  Private mintID As Integer

  Private mintTravelAgencyID As Integer
  Private mstrTravelAgencyName As String

  Private mintTravelAgencyBranchID As Integer
  Private mstrTravelAgencyBranchName As String

  Private mDatCommissionDate As Date

  Private mintEmployeeID As Integer
  Private mstrEmployeeName As String

  Private mdecCommissionCausada As Decimal
  Private mdecBase As Decimal

  Private mintInvoiceID As Integer
  Private mintInvoiceNumber As Integer

  Private mstrUdlFileName As String
  Private objParameters As Collection
  Private objAuditoria As LogAuditoria.clsLog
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
    Set(ByVal value As Integer)
      mintTravelAgencyID = value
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

  Public Property TravelAgencyBranchID() As Integer
    Get
      Return mintTravelAgencyBranchID
    End Get
    Set(ByVal Value As Integer)
      mintTravelAgencyBranchID = Value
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

  Public Property CommissionDate() As Date
    Get
      Return mDatCommissionDate
    End Get
    Set(ByVal Value As Date)
      mDatCommissionDate = Value
    End Set
  End Property

  Public Property EmployeeID() As Integer
    Get
      Return mintEmployeeID
    End Get
    Set(ByVal Value As Integer)
      mintEmployeeID = Value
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

  Public Property Base() As Decimal
    Get
      Return mdecBase
    End Get
    Set(ByVal Value As Decimal)
      mdecBase = Value
    End Set
  End Property

  Public Property CommissionCausada() As Decimal
    Get
      Return mdecCommissionCausada
    End Get
    Set(ByVal Value As Decimal)
      mdecCommissionCausada = Value
    End Set
  End Property

  Public Property InvoiceId() As Integer
    Get
      Return mintInvoiceID
    End Get
    Set(ByVal Value As Integer)
      mintInvoiceID = Value
    End Set
  End Property

  Public Property InvoiceNumber() As Integer
    Get
      Return mintInvoiceNumber
    End Get
    Set(ByVal Value As Integer)
      mintInvoiceNumber = Value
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


  Public Function ListEmployeeCommission() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListCommissionEmployeesValues"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function CalculateEmployeeCommissions(ByVal strUsuario As String) As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    Select Case Me.EmployeeID
      Case 0
        objParameters = New Collection

                '        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
                '       AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)

                AddParameter("@strDate", DbType.Date, mDatCommissionDate, ParameterDirection.Input)
                AddParameter("@intTypeEmployee", DbType.Int32, 1, ParameterDirection.Input)

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
                objDatabase.SPName = "sp_CalculateEmployeeCommissions"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                If objDatabase.ExecuteSP(objParameters) Then
                    Return True

                Else
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                    Return False
                End If
      Case 1
                objParameters = New Collection

                'AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
                'AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strDate", DbType.Date, mDatCommissionDate, ParameterDirection.Input)
                AddParameter("@intTypeEmployee", DbType.Int32, 2, ParameterDirection.Input)

                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
                'objDatabase.SPName = "sp_CalculateEmployeeCommissionsTiqueteador"
                objDatabase.SPName = "sp_CalculateEmployeeCommissions"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

                If objDatabase.ExecuteSP(objParameters) Then
                    Return True

                Else
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                    Return False
                End If
      Case 2
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
                If objDatabase.OpenCx_Tx() Then
                    objDatabase.BeginTrans()
                    Try
                        objParameters = New Collection

                        'AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
                        'AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
                        AddParameter("@strDate", DbType.Date, mDatCommissionDate, ParameterDirection.Input)
                        AddParameter("@intTypeEmployee", DbType.Int32, 1, ParameterDirection.Input)

                        objDatabase.SPName = "sp_CalculateEmployeeCommissions"

                        objDatabase.ExecuteSP_Tx(objParameters, False)

                        objParameters = Nothing
                        objParameters = New Collection

                        'AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
                        'AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
                        AddParameter("@strDate", DbType.Date, mDatCommissionDate, ParameterDirection.Input)
                        AddParameter("@intTypeEmployee", DbType.Int32, 2, ParameterDirection.Input)

                        objDatabase.SPName = "sp_CalculateEmployeeCommissions"
                        'objDatabase.SPName = "sp_CalculateEmployeeCommissionsTiqueteador"
                        objDatabase.ExecuteSP_Tx(objParameters, False)

                        objDatabase.CommmitTrans()

                        objAuditoria = New LogAuditoria.clsLog

                        objAuditoria.DocumentValue = ""
                        objAuditoria.TypeCode = 129
                        objAuditoria.User = strUsuario
                        objAuditoria.UdlFileName = Me.UdlFileName

                        objAuditoria.Save()

                        objAuditoria = Nothing

                        Return True
                    Catch ex As Exception
                        objDatabase.RollBackTrans()

                        Throw New System.Exception("No se pudo guardar la liquidación de comisiones " + ex.ToString)
                        Return False

                    Finally
                        objDatabase.CloseCx_Tx()
                        objDatabase = Nothing
                    End Try
                End If
    End Select
  End Function

  Public Function ContabEmployeeCommissions(ByVal strUsuario As String) As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intAgencyBranchID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ContabCommissionEmployees"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return True
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False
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
#End Region

End Class
