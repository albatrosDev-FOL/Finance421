'Author:         JUAN PABLO DIAZ SALAMANCA
'Creation Date:  12/27/2013
'Purpose:        AppParameterByTravelAgencyBranch Table
'Modified By:    
'Update Date:

Public Class clsResolucionTAB
#Region "Variables"
  Private mintTABID As Integer
  Private mintParameterID As Integer
  Private mintNumericValue As Integer
  Private mstrStringValue As String
  Private mdtDateValue As DateTime
  Private mblnBooleanValue As Boolean

  Private mstrNameTAB As String
  Private mintTraza As Integer
  Private mblnIsNew As Boolean

  Private mstrUdlFileName As String
  Private mstrudlFileNameAut As String

  Private objParameters As Collection

#End Region

#Region "Properties"

  Public Property ActivarTraza() As Integer
    Get
      Return mintTraza
    End Get
    Set(ByVal Value As Integer)
      mintTraza = Value
    End Set
  End Property

  Public Property TravelAgencyBranchID() As Integer
    Get
      Return mintTABID
    End Get
    Set(ByVal Value As Integer)
      mintTABID = Value
    End Set
  End Property

  Public Property ParameterID() As Integer
    Get
      Return mintParameterID
    End Get
    Set(ByVal Value As Integer)
      mintParameterID = Value
    End Set
  End Property

  Public Property StringValue() As String
    Get
      Return mstrStringValue
    End Get
    Set(ByVal Value As String)
      mstrStringValue = Value
    End Set
  End Property

  Public Property DateValue() As DateTime
    Get
      Return mdtDateValue
    End Get
    Set(ByVal Value As DateTime)
      mdtDateValue = Value
    End Set
  End Property

  Public Property BooleanValue() As Boolean
    Get
      Return mblnBooleanValue
    End Get
    Set(ByVal Value As Boolean)
      mblnBooleanValue = Value
    End Set
  End Property

  Public Property NameTAB As String
    Get
      Return mstrNameTAB
    End Get
    Set(value As String)
      mstrNameTAB = value
    End Set
  End Property

  Public Property IsNew() As Boolean
    Get
      Return mblnIsNew
    End Get
    Set(ByVal Value As Boolean)
      mblnIsNew = Value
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
  Public Property UdlFileNameAut() As String
    Get
      Return mstrudlFileNameAut
    End Get
    Set(ByVal Value As String)
      mstrudlFileNameAut = Value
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

    AddParameter("@TravelAgyBranchId", DbType.Int32, mintTABID, ParameterDirection.Input)
    AddParameter("@ParameterId", DbType.Int32, mintParameterID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_AppParameterByTAB_Load"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    If objDatabase.ExecuteSP(objParameters) Then

            If mintTABID > 0 And mintParameterID > 0 Then
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0)("NumericValue")) Then
                    Me.mintNumericValue = objDatabase.Dataset.Tables(0).Rows(0)("NumericValue")
                End If

                Me.StringValue = objDatabase.Dataset.Tables(0).Rows(0)("StringValue")
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0)("DateValue")) Then
                    Me.DateValue = objDatabase.Dataset.Tables(0).Rows(0)("DateValue")
                End If
                If Not IsDBNull(objDatabase.Dataset.Tables(0).Rows(0)("BooleanValue")) Then
                    Me.BooleanValue = objDatabase.Dataset.Tables(0).Rows(0)("BooleanValue")
                End If
            End If

      Return objDatabase.Dataset
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function Save() As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objParameter As SqlClient.SqlParameter
    Dim blnBackOffice As Boolean

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

    If objDatabase.OpenCx_Tx() Then
      objDatabase.BeginTrans()
      Try
        objParameters = New Collection

        AddParameter("@TravelAgyBranchId", DbType.Int32, mintTABID, ParameterDirection.Input)
        AddParameter("@ParameterId", DbType.Int32, mintParameterID, ParameterDirection.Input)
        AddParameter("@NumericValue", DbType.Int32, mintNumericValue, ParameterDirection.Input)
        AddParameter("@StringValue", DbType.String, mstrStringValue, ParameterDirection.Input)
        AddParameter("@DateValue", DbType.DateTime, mdtDateValue, ParameterDirection.Input)
        AddParameter("@BooleanValue", DbType.Boolean, mblnBooleanValue, ParameterDirection.Input)
        AddParameter("@New", DbType.Boolean, mblnIsNew, ParameterDirection.Input)


        objDatabase.SPName = "SP_AppParameterByTAB_SaveUpdate"
        blnBackOffice = objDatabase.ExecuteSP_Tx(objParameters, True)
        objParameter = objParameters.Item(objParameters.Count)

        If blnBackOffice = True Then
          objDatabase.CommmitTrans()
        Else
          objDatabase.RollBackTrans()
          objDatabase.CloseCx_Tx()
          objDatabase = Nothing
        End If
      Catch ex As Exception
        objDatabase.RollBackTrans()

        Throw New System.Exception("No se pudo guardar la Resolución " + ex.ToString)
        Return False
      Finally
        objDatabase.CloseCx_Tx()
        objDatabase = Nothing
      End Try
    End If
  End Function

  Public Function Delete(ByVal strUsuario As String) As Integer  'Borrar Empleado
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog
    Dim objParameter As SqlClient.SqlParameter

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    Try
      objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
      objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

      objParameters = New Collection

      AddParameter("@TravelAgyBranchId", DbType.Int32, mintTABID, ParameterDirection.Input)
      AddParameter("@ParameterId", DbType.String, mintParameterID, ParameterDirection.Input)

      objDatabase.InsertParameters = objParameters
      objDatabase.SPName = "SP_AppParameterByTAB_Delete"

      If objDatabase.ExecuteSP(objParameters) Then
        objParameter = objParameters.Item(objParameters.Count)

        If objParameter.Value = 0 Then
          objAuditoria = New LogAuditoria.clsLog
          objAuditoria.DocumentValue = mintTABID.ToString & " - " & mintParameterID
          objAuditoria.TypeCode = 89
          objAuditoria.User = strUsuario
          objAuditoria.UdlFileName = Me.UdlFileName
          objAuditoria.Save()
          objAuditoria = Nothing

          Return objParameter.Value
        Else
          Return objParameter.Value
        End If
      Else
        Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        Return objDatabase.ErrorNumber
      End If

      objDatabase = Nothing
    Catch ex As Exception
      Throw New System.Exception("No se puede eliminar la resolución de esta sucursal")
      Return 50
    End Try
  End Function

  Private Sub AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
    Dim oParam = New SqlClient.SqlParameter

    oParam.ParameterName = Name

    oParam.DbType = Type

    oParam.Value = Value

    oParam.Direction = Direction

    objParameters.Add(oParam)

  End Sub

#End Region
End Class
