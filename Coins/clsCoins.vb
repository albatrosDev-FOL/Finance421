Imports DB_Component_V2

'Autor:             Ing. Sandra Patricia Rincón 
'Fecha Creacion:    13/09/2004
'Proposito:         Objeto de manejo de la tabla de Moneda
'Modificado por:    
'Fecha Modificado:  

Public Class ClsCoins

#Region "Variables"
  Private mstrIataCode As String
  Private mstrName As String
  Private mstrCountryIATACode As String
  Private mblnIsLocal As Boolean
  Private mstrDecimalDescription As String

  Private mstrMessageError As String
  Private mstrUdlFileName As String
  Private objParameters As Collection
#End Region

#Region "Properties"
  Public Property IataCode() As String
    Get
      Return mstrIataCode
    End Get
    Set(ByVal Value As String)
      mstrIataCode = Value
    End Set
  End Property 'Código Iata de la Moneda

  Public Property Name() As String
    Get
      Return mstrName
    End Get
    Set(ByVal Value As String)
      mstrName = Value
    End Set
  End Property 'Nombre de la Moneda

  Public Property CountryIATACode() As String
    Get
      Return mstrCountryIATACode
    End Get
    Set(ByVal Value As String)
      mstrCountryIATACode = Value
    End Set
  End Property

  Public Property IsLocal() As Boolean
    Get
      Return mblnIsLocal
    End Get
    Set(ByVal Value As Boolean)
      mblnIsLocal = Value
    End Set
  End Property

  Public Property DecimalDescription() As String
    Get
      Return mstrDecimalDescription
    End Get
    Set(ByVal Value As String)
      mstrDecimalDescription = Value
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
    Dim objDatabase As DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DataBaseCompV2.clsDbOperation

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "SP_LIST_COINS"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP() Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function 'Lista las Monedas

  Public Function Load() As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim dsCoins As DataSet
    Dim objRow As DataRow

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@strIataCode", DbType.String, mstrIataCode, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_LoadCoins"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      dsCoins = objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False
    End If

    If Not IsNothing(dsCoins) Then
      If dsCoins.Tables(0).Rows.Count <> 0 Then
        objRow = dsCoins.Tables(0).Rows.Item(0)
        Me.IataCode = objRow.Item("IataCode")
        Me.Name = objRow.Item("Name")
        Me.CountryIATACode = objRow.Item("CountryIATACode")
        Me.IsLocal = objRow.Item("IsLocal")
        If Not IsDBNull(objRow.Item("DecimalDescription")) Then Me.DecimalDescription = objRow.Item("DecimalDescription")

        Return True
      Else
        Throw New System.Exception("No existe esa Moneda")
        Return False

      End If
    Else
      Return False
    End If
  End Function 'Carga una Moneda

  Public Function Save(ByVal strUsuario As String) As Boolean
    Dim objDatabase As DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog
    Dim objParameter As SqlClient.SqlParameter

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@strIataCode", DbType.String, mstrIataCode, ParameterDirection.Input)
    AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
    AddParameter("@strCountryIATACode", DbType.String, mstrCountryIATACode, ParameterDirection.Input)
    AddParameter("@blnIsLocal", DbType.Boolean, mblnIsLocal, ParameterDirection.Input)
    AddParameter("@strDecimalDescription", DbType.String, mstrDecimalDescription, ParameterDirection.Input)
    AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.InputOutput)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_SaveCoins"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
      objAuditoria = New LogAuditoria.clsLog

      objParameter = objParameters.Item(objParameters.Count)

      If objParameter.Value = 1 Then
        objAuditoria.DocumentValue = Me.IataCode
        objAuditoria.TypeCode = 166
        objAuditoria.User = strUsuario

      Else
        objAuditoria.DocumentValue = Me.IataCode
        objAuditoria.TypeCode = 167
        objAuditoria.User = strUsuario
      End If

      objAuditoria.UdlFileName = Me.UdlFileName
      objAuditoria.Save()

      objAuditoria = Nothing
      Return True
    End If

    objDatabase = Nothing
  End Function 'Graba una Moneda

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

