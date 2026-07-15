'Author:         ELKIN RODRIGUEZ M
'Creation Date:  11/02/2004
'Purpose:        Customer Deposits
'Modified By:    ELKIN RODRIGUEZ M
'Update Date:    19/03/2004

Imports LogAuditoria
Imports DB_Component_V2

Public Class clsFormats

#Region "VARIABLES"
  Private objParameters As Collection
  Private mintFormatTypeId As Integer = 0
  Private mintReportID As Integer = 0
  Private mblnDefaultReport As Boolean = True

  Private mstrReportName As String
  Private mstrReportPath As String
  Private mstrFormatName As String

  Private mstrUdlFileName As String
#End Region

#Region "PROPERTIES"
  Public Property FormatTypeID() As Integer
    Get
      Return mintFormatTypeId
    End Get
    Set(ByVal Value As Integer)
      mintFormatTypeId = Value
    End Set
  End Property

  Public Property ReportID() As Integer
    Get
      Return mintReportID
    End Get
    Set(ByVal Value As Integer)
      mintReportID = Value
    End Set
  End Property

  Public Property DefaultReport() As Boolean
    Get
      Return mblnDefaultReport
    End Get
    Set(ByVal Value As Boolean)
      mblnDefaultReport = Value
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

  Public Property ReportName() As String
    Get
      Return mstrReportName
    End Get
    Set(ByVal Value As String)
      mstrReportName = Value
    End Set
  End Property

  Public Property ReportPath() As String
    Get
      Return mstrReportPath
    End Get
    Set(ByVal Value As String)
      mstrReportPath = Value
    End Set
  End Property

  Public Property FormatName() As String
    Get
      Return mstrFormatName
    End Get
    Set(ByVal Value As String)
      mstrFormatName = Value
    End Set
  End Property

#End Region

#Region "METHODS"

#End Region

  Public Function LoadReportFormats() As String
    Dim objDataBase As DataBaseCompV2.clsDbOperation
    Dim dsBasicTable As DataSet
    Dim objRow As DataRow
    Dim strCoin As String

    objDataBase = New DataBaseCompV2.clsDbOperation

    objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName

    objParameters = New Collection

    '@intFormatTypeId int 
    '@intReportID int

    AddParameter("@intFormatTypeId", DbType.Int32, mintFormatTypeId, ParameterDirection.Input)
    AddParameter("@intReportID", DbType.Int32, mintReportID, ParameterDirection.Input)
    AddParameter("@intDefault", DbType.Int32, CType(mblnDefaultReport, Integer), ParameterDirection.Input)

    objDataBase.SPName = "SP_LoadReportFormats"

    If objDataBase.ExecuteSP(objParameters) Then
      dsBasicTable = objDataBase.Dataset
    Else
      Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
      Return False
    End If

    If Not IsNothing(dsBasicTable) Then
      If dsBasicTable.Tables(0).Rows.Count <> 0 Then
        objRow = dsBasicTable.Tables(0).Rows.Item(0)

        Me.ReportName = objRow.Item("ReportName")
        Me.ReportPath = objRow.Item("ReportPath")
        Me.FormatName = objRow.Item("FormatName")
      End If
    End If

    Return strCoin

    objDataBase = Nothing
  End Function

  Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
    Dim oParam = New SqlClient.SqlParameter

    oParam.ParameterName = Name

    oParam.DbType = Type

    oParam.Value = Value

    oParam.Direction = Direction

    objParameters.Add(oParam)
  End Function
End Class
