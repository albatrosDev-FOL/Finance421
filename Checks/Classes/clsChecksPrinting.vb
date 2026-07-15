Public Class clsChecksPrinting
#Region "Variables"
  Private mintID As Integer
  Private mintReportTypeID As Integer
  Private mintBankID As Integer
  Private mstrBankName As String
  Private mstrAccountNumber As String
  Private mstrDescription As String
  Private mstrReportName As String
  Private mintAgencyBranchID As Integer
  Private mintAgencyID As Integer
  Private datCreationDate As DateTime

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

  Public Property AgencyID() As Integer
    Get
      Return mintAgencyID
    End Get
    Set(ByVal Value As Integer)
      mintAgencyID = Value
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

  Public Property ReportTypeID() As Integer
    Get
      Return mintReportTypeID
    End Get
    Set(ByVal Value As Integer)
      mintReportTypeID = Value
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

  Public Property AccountNumber() As String
    Get
      Return mstrAccountNumber
    End Get
    Set(ByVal Value As String)
      mstrAccountNumber = Value
    End Set
  End Property

  Public Property Description() As String
    Get
      Return mstrDescription
    End Get
    Set(ByVal Value As String)
      mstrDescription = Value
    End Set
  End Property

  Public Property ReportName() As String
    Get
      Return mstrReportName
    End Get
    Set(ByVal Value As String)
      mstrReportName = Value
    End Set
  End Property

  Public Property BankName() As String
    Get
      Return mstrBankName
    End Get
    Set(ByVal Value As String)
      mstrBankName = Value
    End Set
  End Property

  Public Property CreationDate() As DateTime
    Get
      Return datCreationDate
    End Get
    Set(ByVal Value As DateTime)
      datCreationDate = Value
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

    AddParameter("@intAgencyID", DbType.Int32, mintAgencyID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_ListChecksFormats"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function VeryfyIfReportExists() As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim dsDataSet As DataSet
    Dim objRow As DataRow
    Dim intCount As Integer

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intAgencyID", DbType.Int32, mintAgencyID, ParameterDirection.Input)
    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    AddParameter("@intReportTypeID", DbType.Int32, mintReportTypeID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_VerifyIFReportExists"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      dsDataSet = objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False
    End If

    If Not IsNothing(dsDataSet) Then
      If dsDataSet.Tables(0).Rows.Count > 0 Then
        objRow = dsDataSet.Tables(0).Rows.Item(0)
        intCount = objRow.Item("ReportCount")
        If intCount = 0 Then
          Return True
        End If
        If intCount = 1 Then
          Return False
        End If
      End If
    Else
      Return False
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
    objDatabase.SPName = "SP_LoadChecksFormats"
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
        Me.BankName = objRow.Item("BankName")
        Me.BankID = objRow.Item("BankID")
        Me.Description = objRow.Item("Description")
        Me.AccountNumber = objRow.Item("AccountNumber")
        Me.ReportTypeID = objRow.Item("ReportTypeID")
        Me.ReportName = objRow.Item("ReportName")
        Me.Description = objRow.Item("Description")
        Me.CreationDate = objRow.Item("Date")

        Return True
      Else
        Throw New System.Exception("No Existe esa Cuenta")
        Return False
      End If
    Else
      Return False
    End If
  End Function

  Public Function LoadReportToPrint()
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim dsDataSet As DataSet
    Dim objRow As DataRow

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
    objParameters = New Collection

    AddParameter("@intAgencyID", DbType.Int32, mintAgencyID, ParameterDirection.Input)
    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    AddParameter("@intReportTypeID", DbType.Int32, mintReportTypeID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_LoadReportName"

    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      dsDataSet = objDatabase.Dataset
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False
    End If

        Try
            If dsDataSet.Tables(0).Rows.Count > 0 Then
                If dsDataSet.Tables(0).Rows.Count <> 0 Then
                    objRow = dsDataSet.Tables(0).Rows.Item(0)
                    Me.ReportName = objRow.Item("ReportName")
                End If
            Else
                Select Case mintReportTypeID
                    Case 1
                        Me.ReportName = "\Reports\Treasury\rptEgreso.rpt"
                    Case 2
                        Me.ReportName = "\Reports\Treasury\Check.rpt"
                End Select
            End If

        Catch ex As Exception
            Throw New System.Exception("No Se puede cargar el nombre del reporte" + ex.Message)
        End Try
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
    objDatabase.SPName = "SP_DeleteOutcomeReport"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
      objAuditoria = New LogAuditoria.clsLog
      objParameter = objParameters.Item(objParameters.Count)

      objAuditoria.DocumentValue = Me.AccountNumber + "Reporte:" + Me.ReportName
      objAuditoria.TypeCode = 189
      objAuditoria.User = strUsuario
      objAuditoria.UdlFileName = Me.UdlFileName
      objAuditoria.Save()

      Return True
    End If

    objDatabase = Nothing
  End Function

  Public Function UpDate(ByVal strUsuario As String) As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog
    Dim objParameter As SqlClient.SqlParameter

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intAgencyID", DbType.Int32, mintAgencyID, ParameterDirection.Input)
    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    AddParameter("@intReportTypeID", DbType.Int32, mintReportTypeID, ParameterDirection.Input)
    AddParameter("@strReportName", DbType.String, mstrReportName, ParameterDirection.Input)
    AddParameter("@strDescription", DbType.String, mstrDescription, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_UpdateCheckFormat"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
      objAuditoria = New LogAuditoria.clsLog
      objParameter = objParameters.Item(objParameters.Count)

      objAuditoria.DocumentValue = Me.AccountNumber + "Reporte:" + Me.ReportName
      objAuditoria.TypeCode = 188
      objAuditoria.User = strUsuario
      objAuditoria.UdlFileName = Me.UdlFileName
      objAuditoria.Save()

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

    AddParameter("@intAgencyID", DbType.Int32, mintAgencyID, ParameterDirection.Input)
    AddParameter("@intBankID", DbType.Int32, mintBankID, ParameterDirection.Input)
    AddParameter("@strAccountNumber", DbType.String, mstrAccountNumber, ParameterDirection.Input)
    AddParameter("@intReportTypeID", DbType.Int32, mintReportTypeID, ParameterDirection.Input)
    AddParameter("@strReportName", DbType.String, mstrReportName, ParameterDirection.Input)
    AddParameter("@strDescription", DbType.String, mstrDescription, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_InsertCheckFormat"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False
    Else
      objAuditoria = New LogAuditoria.clsLog
      objParameter = objParameters.Item(objParameters.Count)

      objAuditoria.DocumentValue = Me.AccountNumber + "Reporte:" + Me.ReportName
      objAuditoria.TypeCode = 187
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
