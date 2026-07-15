'Autor:             Ing. Sandra Rincón
'Fecha Creacion:    01/23/2004
'Proposito:         Objeto de manejo de Reportes
'Modificado por:    
'Fecha Modificado:

Public Class clsCountableReports

#Region "Variables"
  Private mintReportID As Integer 'Identificación del Reporte

  '1. Balance y PyG
  '2. Balance y PyG pr Rango de Cuentas

  Private mintGroupTravelAgenciesID As Integer 'Identificación del Grupo de Agencias
  Private mstrGroupTravelAgenciesName As String

  Private mintUserTravelAgencyID As Integer ' Identificación Agencia Ingreso Usuario
  Private mintTravelAgencyID As Integer 'Identificación de la Agencia
  Private mstrTravelAgencyName As String

  Private mintUserTravelAgencyBranchID 'Identificación Sucursal Ingreso de Usuario
  Private mintTravelAgencyBranchID As Integer ' Identificación de la Sucursal
  Private mstrTravelAgencyBranchName As String

  Private mdatInitialDate As Date
  Private mdatFinalDate As Date

  Private mintAccountLevel As Integer
  Private mintGrouplevel As Integer
  Private mintTypeReport As Integer
  Private mstrHeaderReport As String
  Private mstrReportTitle As String
  Private mintDetailReport As Integer

  Private mstrInitialAccountCode As String
  Private mstrFinalAccountCode As String

  Private mstrUdlFileName As String
  Private objParameters As Collection
#End Region

#Region "Properties"
  Public Property ReportID() As Integer
    Get
      Return mintReportID
    End Get
    Set(ByVal Value As Integer)
      mintReportID = Value
    End Set
  End Property

  Public Property GroupTravelAgenciesID() As Integer
    Get
      Return mintGroupTravelAgenciesID
    End Get
    Set(ByVal Value As Integer)
      mintGroupTravelAgenciesID = Value
    End Set
  End Property

  Public Property GrouptravelAgenciesName() As String
    Get
      Return mstrGroupTravelAgenciesName
    End Get
    Set(ByVal Value As String)
      mstrGroupTravelAgenciesName = Value
    End Set
  End Property

  Public Property UserTravelAgencyID() As Integer
    Get
      Return mintUserTravelAgencyID
    End Get
    Set(ByVal Value As Integer)
      mintUserTravelAgencyID = Value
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

  Public Property UserTravelAgencyBranchID() As Integer
    Get
      Return mintUserTravelAgencyBranchID
    End Get
    Set(ByVal Value As Integer)
      mintUserTravelAgencyBranchID = Value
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

  Public Property InitialDate() As Date
    Get
      Return mdatInitialDate
    End Get
    Set(ByVal Value As Date)
      mdatInitialDate = Value
    End Set
  End Property

  Public Property FinalDate() As Date
    Get
      Return mdatFinalDate
    End Get
    Set(ByVal Value As Date)
      mdatFinalDate = Value
    End Set
  End Property

  Public Property AccountLevel() As Integer
    Get
      Return mintAccountLevel
    End Get
    Set(ByVal Value As Integer)
      mintAccountLevel = Value
    End Set
  End Property

  Public Property GroupLevel() As Integer
    Get
      Return mintGrouplevel
    End Get
    Set(ByVal Value As Integer)
      mintGrouplevel = Value
    End Set
  End Property

  Public Property TypeReport() As Integer
    Get
      Return mintTypeReport
    End Get
    Set(ByVal Value As Integer)
      mintTypeReport = Value
    End Set
  End Property

  Public Property DetailReport() As Integer
    Get
      Return mintDetailReport
    End Get
    Set(ByVal Value As Integer)
      mintDetailReport = Value
    End Set
  End Property

  Public Property HeaderReport() As String
    Get
      Return mstrHeaderReport
    End Get
    Set(ByVal Value As String)
      mstrHeaderReport = Value
    End Set
  End Property

  Public Property ReportTitle() As String
    Get
      Return mstrReportTitle
    End Get
    Set(ByVal Value As String)
      mstrReportTitle = Value
    End Set
  End Property

  Public Property IntialAccountCode() As String
    Get
      Return mstrInitialAccountCode
    End Get
    Set(ByVal Value As String)
      mstrInitialAccountCode = Value
    End Set
  End Property

  Public Property FinalAccountCode() As String
    Get
      Return mstrFinalAccountCode
    End Get
    Set(ByVal Value As String)
      mstrFinalAccountCode = Value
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

    Public Function BalanceAndPYG() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If mintReportID = 1 Then
            If mintTypeReport = 1 Or mintTypeReport = 2 Then ' Balance y/o PyG de Comprobación
                If mintDetailReport = 1 Then
                    AddParameter("@intGroupTravelAgenciesID", DbType.Int32, mintGroupTravelAgenciesID, ParameterDirection.Input)
                    AddParameter("@strGroupTravelAgenciesName", DbType.String, mstrGroupTravelAgenciesName, ParameterDirection.Input)
                    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
                    AddParameter("@strTravelAgencyName", DbType.String, mstrTravelAgencyName, ParameterDirection.Input)
                    AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
                    AddParameter("@strTravelAgencyBranchName", DbType.String, mstrTravelAgencyBranchName, ParameterDirection.Input)
                    AddParameter("@strReportTitle", DbType.String, mstrReportTitle, ParameterDirection.Input)
                    AddParameter("@strHeaderReport", DbType.String, mstrHeaderReport, ParameterDirection.Input)
                    AddParameter("@intAccountLevel", DbType.Int32, mintAccountLevel, ParameterDirection.Input)
                    AddParameter("@intGroupLevel", DbType.Int32, mintGrouplevel, ParameterDirection.Input)
                    AddParameter("@datInitialDate", DbType.Date, mdatInitialDate, ParameterDirection.Input)
                    AddParameter("@datFinalDate", DbType.Date, mdatFinalDate, ParameterDirection.Input)
                    AddParameter("@intDetailReport", DbType.Int32, mintDetailReport, ParameterDirection.Input)
                    AddParameter("@intUserTravelAgencyID", DbType.Int32, mintUserTravelAgencyID, ParameterDirection.Input)
                    AddParameter("@intUserTravelAgencyBranchID", DbType.Int32, mintUserTravelAgencyBranchID, ParameterDirection.Input)

                    'Adición Rango de Cuentas
                    AddParameter("@strInitialAccountCode", DbType.String, mstrInitialAccountCode, ParameterDirection.Input)
                    AddParameter("@strFinalAccountCode", DbType.String, mstrFinalAccountCode, ParameterDirection.Input)


                    objDatabase.SPName = "sp_VerificationBalance"

                ElseIf mintDetailReport = 2 Then
                    AddParameter("@intGroupTravelAgenciesID", DbType.Int32, mintGroupTravelAgenciesID, ParameterDirection.Input)
                    AddParameter("@strGroupTravelAgenciesName", DbType.String, mstrGroupTravelAgenciesName, ParameterDirection.Input)
                    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
                    AddParameter("@strTravelAgencyName", DbType.String, mstrTravelAgencyName, ParameterDirection.Input)
                    AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
                    AddParameter("@strTravelAgencyBranchName", DbType.String, mstrTravelAgencyBranchName, ParameterDirection.Input)
                    AddParameter("@strReportTitle", DbType.String, mstrReportTitle, ParameterDirection.Input)
                    AddParameter("@strHeaderReport", DbType.String, mstrHeaderReport, ParameterDirection.Input)
                    AddParameter("@intAccountLevel", DbType.Int32, mintAccountLevel, ParameterDirection.Input)
                    AddParameter("@intGroupLevel", DbType.Int32, mintGrouplevel, ParameterDirection.Input)
                    AddParameter("@datInitialDate", DbType.Date, mdatInitialDate, ParameterDirection.Input)
                    AddParameter("@datFinalDate", DbType.Date, mdatFinalDate, ParameterDirection.Input)
                    AddParameter("@intDetailReport", DbType.Int32, mintDetailReport, ParameterDirection.Input)
                    AddParameter("@intUserTravelAgencyID", DbType.Int32, mintUserTravelAgencyID, ParameterDirection.Input)
                    AddParameter("@intUserTravelAgencyBranchID", DbType.Int32, mintUserTravelAgencyBranchID, ParameterDirection.Input)

                    'Adición Rango de Cuentas
                    AddParameter("@strInitialAccountCode", DbType.String, mstrInitialAccountCode, ParameterDirection.Input)
                    AddParameter("@strFinalAccountCode", DbType.String, mstrFinalAccountCode, ParameterDirection.Input)

                    objDatabase.SPName = "sp_VerificationPyG"
                End If

            ElseIf mintTypeReport = 3 Then 'Inventario
                AddParameter("@intGroupTravelAgenciesID", DbType.Int32, mintGroupTravelAgenciesID, ParameterDirection.Input)
                AddParameter("@strGroupTravelAgenciesName", DbType.String, mstrGroupTravelAgenciesName, ParameterDirection.Input)
                AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@strTravelAgencyName", DbType.String, mstrTravelAgencyName, ParameterDirection.Input)
                AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strTravelAgencyBranchName", DbType.String, mstrTravelAgencyBranchName, ParameterDirection.Input)
                AddParameter("@strReportTitle", DbType.String, mstrReportTitle, ParameterDirection.Input)
                AddParameter("@strHeaderReport", DbType.String, mstrHeaderReport, ParameterDirection.Input)
                AddParameter("@intAccountLevel", DbType.Int32, mintAccountLevel, ParameterDirection.Input)
                AddParameter("@intGroupLevel", DbType.Int32, mintGrouplevel, ParameterDirection.Input)
                AddParameter("@datInitialDate", DbType.Date, mdatInitialDate, ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.Date, mdatFinalDate, ParameterDirection.Input)
                AddParameter("@intDetailReport", DbType.Int32, mintDetailReport, ParameterDirection.Input)
                AddParameter("@intUserTravelAgencyID", DbType.Int32, mintUserTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intUserTravelAgencyBranchID", DbType.Int32, mintUserTravelAgencyBranchID, ParameterDirection.Input)

                'Adición Rango de Cuentas
                AddParameter("@strInitialAccountCode", DbType.String, mstrInitialAccountCode, ParameterDirection.Input)
                AddParameter("@strFinalAccountCode", DbType.String, mstrFinalAccountCode, ParameterDirection.Input)

                objDatabase.SPName = "sp_BalanceAndInventory"
            End If

        ElseIf ReportID = 2 Then
            If mintTypeReport = 1 Or mintTypeReport = 2 Then ' Balance y/o PyG de Comprobación
                If mintDetailReport = 1 Then
                    AddParameter("@intGroupTravelAgenciesID", DbType.Int32, mintGroupTravelAgenciesID, ParameterDirection.Input)
                    AddParameter("@strGroupTravelAgenciesName", DbType.String, mstrGroupTravelAgenciesName, ParameterDirection.Input)
                    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
                    AddParameter("@strTravelAgencyName", DbType.String, mstrTravelAgencyName, ParameterDirection.Input)
                    AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
                    AddParameter("@strTravelAgencyBranchName", DbType.String, mstrTravelAgencyBranchName, ParameterDirection.Input)
                    AddParameter("@strReportTitle", DbType.String, mstrReportTitle, ParameterDirection.Input)
                    AddParameter("@strHeaderReport", DbType.String, mstrHeaderReport, ParameterDirection.Input)
                    AddParameter("@intAccountLevel", DbType.Int32, mintAccountLevel, ParameterDirection.Input)
                    AddParameter("@intGroupLevel", DbType.Int32, mintGrouplevel, ParameterDirection.Input)
                    AddParameter("@datInitialDate", DbType.Date, mdatInitialDate, ParameterDirection.Input)
                    AddParameter("@datFinalDate", DbType.Date, mdatFinalDate, ParameterDirection.Input)
                    AddParameter("@intDetailReport", DbType.Int32, mintDetailReport, ParameterDirection.Input)
                    AddParameter("@strInitialAccountCode", DbType.String, mstrInitialAccountCode, ParameterDirection.Input)
                    AddParameter("@strFinalAccountCode", DbType.String, mstrFinalAccountCode, ParameterDirection.Input)
                    AddParameter("@intUserTravelAgencyID", DbType.Int32, mintUserTravelAgencyID, ParameterDirection.Input)
                    AddParameter("@intUserTravelAgencyBranchID", DbType.Int32, mintUserTravelAgencyBranchID, ParameterDirection.Input)
                    objDatabase.SPName = "sp_VerificationBalanceByAccount"

                ElseIf mintDetailReport = 2 Then
                    AddParameter("@intGroupTravelAgenciesID", DbType.Int32, mintGroupTravelAgenciesID, ParameterDirection.Input)
                    AddParameter("@strGroupTravelAgenciesName", DbType.String, mstrGroupTravelAgenciesName, ParameterDirection.Input)
                    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
                    AddParameter("@strTravelAgencyName", DbType.String, mstrTravelAgencyName, ParameterDirection.Input)
                    AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
                    AddParameter("@strTravelAgencyBranchName", DbType.String, mstrTravelAgencyBranchName, ParameterDirection.Input)
                    AddParameter("@strReportTitle", DbType.String, mstrReportTitle, ParameterDirection.Input)
                    AddParameter("@strHeaderReport", DbType.String, mstrHeaderReport, ParameterDirection.Input)
                    AddParameter("@intAccountLevel", DbType.Int32, mintAccountLevel, ParameterDirection.Input)
                    AddParameter("@intGroupLevel", DbType.Int32, mintGrouplevel, ParameterDirection.Input)
                    AddParameter("@datInitialDate", DbType.Date, mdatInitialDate, ParameterDirection.Input)
                    AddParameter("@datFinalDate", DbType.Date, mdatFinalDate, ParameterDirection.Input)
                    AddParameter("@intDetailReport", DbType.Int32, mintDetailReport, ParameterDirection.Input)
                    AddParameter("@strInitialAccountCode", DbType.String, mstrInitialAccountCode, ParameterDirection.Input)
                    AddParameter("@strFinalAccountCode", DbType.String, mstrFinalAccountCode, ParameterDirection.Input)
                    AddParameter("@intUserTravelAgencyID", DbType.Int32, mintUserTravelAgencyID, ParameterDirection.Input)
                    AddParameter("@intUserTravelAgencyBranchID", DbType.Int32, mintUserTravelAgencyBranchID, ParameterDirection.Input)

                    objDatabase.SPName = "sp_VerificationPyGByAccount"
                End If
            End If
        End If

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function PYGByNit() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If mintReportID = 1 Then
            AddParameter("@intGroupTravelAgenciesID", DbType.Int32, mintGroupTravelAgenciesID, ParameterDirection.Input)
            AddParameter("@strGroupTravelAgenciesName", DbType.String, mstrGroupTravelAgenciesName, ParameterDirection.Input)
            AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@strTravelAgencyName", DbType.String, mstrTravelAgencyName, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@strTravelAgencyBranchName", DbType.String, mstrTravelAgencyBranchName, ParameterDirection.Input)
            AddParameter("@strReportTitle", DbType.String, mstrReportTitle, ParameterDirection.Input)
            AddParameter("@strHeaderReport", DbType.String, mstrHeaderReport, ParameterDirection.Input)
            AddParameter("@intAccountLevel", DbType.Int32, mintAccountLevel, ParameterDirection.Input)
            AddParameter("@intGroupLevel", DbType.Int32, mintGrouplevel, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.Date, mdatInitialDate, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.Date, mdatFinalDate, ParameterDirection.Input)
            AddParameter("@intDetailReport", DbType.Int32, mintDetailReport, ParameterDirection.Input)
            AddParameter("@intUserTravelAgencyID", DbType.Int32, mintUserTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intUserTravelAgencyBranchID", DbType.Int32, mintUserTravelAgencyBranchID, ParameterDirection.Input)

            'Adición Rango de Cuentas
            AddParameter("@strInitialAccountCode", DbType.String, mstrInitialAccountCode, ParameterDirection.Input)
            AddParameter("@strFinalAccountCode", DbType.String, mstrFinalAccountCode, ParameterDirection.Input)

            objDatabase.SPName = "sp_VerificationPyGByNit"
        ElseIf ReportID = 2 Then
            If mintDetailReport = 2 Then
                AddParameter("@intGroupTravelAgenciesID", DbType.Int32, mintGroupTravelAgenciesID, ParameterDirection.Input)
                AddParameter("@strGroupTravelAgenciesName", DbType.String, mstrGroupTravelAgenciesName, ParameterDirection.Input)
                AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@strTravelAgencyName", DbType.String, mstrTravelAgencyName, ParameterDirection.Input)
                AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strTravelAgencyBranchName", DbType.String, mstrTravelAgencyBranchName, ParameterDirection.Input)
                AddParameter("@strReportTitle", DbType.String, mstrReportTitle, ParameterDirection.Input)
                AddParameter("@strHeaderReport", DbType.String, mstrHeaderReport, ParameterDirection.Input)
                AddParameter("@intAccountLevel", DbType.Int32, mintAccountLevel, ParameterDirection.Input)
                AddParameter("@intGroupLevel", DbType.Int32, mintGrouplevel, ParameterDirection.Input)
                AddParameter("@datInitialDate", DbType.Date, mdatInitialDate, ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.Date, mdatFinalDate, ParameterDirection.Input)
                AddParameter("@intDetailReport", DbType.Int32, mintDetailReport, ParameterDirection.Input)
                AddParameter("@strInitialAccountCode", DbType.String, mstrInitialAccountCode, ParameterDirection.Input)
                AddParameter("@strFinalAccountCode", DbType.String, mstrFinalAccountCode, ParameterDirection.Input)
                AddParameter("@intUserTravelAgencyID", DbType.Int32, mintUserTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intUserTravelAgencyBranchID", DbType.Int32, mintUserTravelAgencyBranchID, ParameterDirection.Input)

                objDatabase.SPName = "sp_VerificationPyGByAccount"
            End If
        End If

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function BalanceByNit() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If mintReportID = 1 Then
            AddParameter("@intGroupTravelAgenciesID", DbType.Int32, mintGroupTravelAgenciesID, ParameterDirection.Input)
            AddParameter("@strGroupTravelAgenciesName", DbType.String, mstrGroupTravelAgenciesName, ParameterDirection.Input)
            AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
            AddParameter("@strTravelAgencyName", DbType.String, mstrTravelAgencyName, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@strTravelAgencyBranchName", DbType.String, mstrTravelAgencyBranchName, ParameterDirection.Input)
            AddParameter("@strReportTitle", DbType.String, mstrReportTitle, ParameterDirection.Input)
            AddParameter("@strHeaderReport", DbType.String, mstrHeaderReport, ParameterDirection.Input)
            AddParameter("@intAccountLevel", DbType.Int32, mintAccountLevel, ParameterDirection.Input)
            AddParameter("@intGroupLevel", DbType.Int32, mintGrouplevel, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.Date, mdatInitialDate, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.Date, mdatFinalDate, ParameterDirection.Input)
            AddParameter("@intDetailReport", DbType.Int32, mintDetailReport, ParameterDirection.Input)
            AddParameter("@intUserTravelAgencyID", DbType.Int32, mintUserTravelAgencyID, ParameterDirection.Input)
            AddParameter("@intUserTravelAgencyBranchID", DbType.Int32, mintUserTravelAgencyBranchID, ParameterDirection.Input)

            'Adición Rango de Cuentas
            AddParameter("@strInitialAccountCode", DbType.String, mstrInitialAccountCode, ParameterDirection.Input)
            AddParameter("@strFinalAccountCode", DbType.String, mstrFinalAccountCode, ParameterDirection.Input)

            objDatabase.SPName = "sp_VerificationBalanceByNit"
        ElseIf ReportID = 2 Then
            If mintDetailReport = 2 Then
                AddParameter("@intGroupTravelAgenciesID", DbType.Int32, mintGroupTravelAgenciesID, ParameterDirection.Input)
                AddParameter("@strGroupTravelAgenciesName", DbType.String, mstrGroupTravelAgenciesName, ParameterDirection.Input)
                AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
                AddParameter("@strTravelAgencyName", DbType.String, mstrTravelAgencyName, ParameterDirection.Input)
                AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strTravelAgencyBranchName", DbType.String, mstrTravelAgencyBranchName, ParameterDirection.Input)
                AddParameter("@strReportTitle", DbType.String, mstrReportTitle, ParameterDirection.Input)
                AddParameter("@strHeaderReport", DbType.String, mstrHeaderReport, ParameterDirection.Input)
                AddParameter("@intAccountLevel", DbType.Int32, mintAccountLevel, ParameterDirection.Input)
                AddParameter("@intGroupLevel", DbType.Int32, mintGrouplevel, ParameterDirection.Input)
                AddParameter("@datInitialDate", DbType.Date, mdatInitialDate, ParameterDirection.Input)
                AddParameter("@datFinalDate", DbType.Date, mdatFinalDate, ParameterDirection.Input)
                AddParameter("@intDetailReport", DbType.Int32, mintDetailReport, ParameterDirection.Input)
                AddParameter("@strInitialAccountCode", DbType.String, mstrInitialAccountCode, ParameterDirection.Input)
                AddParameter("@strFinalAccountCode", DbType.String, mstrFinalAccountCode, ParameterDirection.Input)
                AddParameter("@intUserTravelAgencyID", DbType.Int32, mintUserTravelAgencyID, ParameterDirection.Input)
                AddParameter("@intUserTravelAgencyBranchID", DbType.Int32, mintUserTravelAgencyBranchID, ParameterDirection.Input)

                objDatabase.SPName = "sp_VerificationBalanceByAccount"
            End If
        End If

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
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
