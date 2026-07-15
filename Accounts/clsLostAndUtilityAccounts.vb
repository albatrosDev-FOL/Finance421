Imports DB_Component_V2
'Autor:             Sandra Rincon
'Fecha Creacion:    22/07/2005
'Proposito:         Objeto de manejo de la tabla de LostAndUtilityAccounts
'Modificado por:    
'Fecha Modificado:  

Public Class clsLostAndUtilityAccounts

#Region "Variables"
  Private mintTravelAgencyID As Integer

  Private mintLostAccountID As Integer
  Private mstrLostAccountClass As String
  Private mstrLostAccountGroup As String
  Private mstrLostAccountGreater As String
  Private mstrLostSubAccount As String
  Private mstrLostAuxiliarAccount As String
  Private mstrLostName As String

  Private mintUtilityAccountID As Integer
  Private mstrUtilityAccountClass As String
  Private mstrUtilityAccountGroup As String
  Private mstrUtilityAccountGreater As String
  Private mstrUtilitySubAccount As String
  Private mstrUtilityAuxiliarAccount As String
  Private mstrUtilityName As String

  Private mUdlFileName As String
  Private objParameters As Collection
  Private objAuditoria As LogAuditoria.clsLog

#End Region

#Region "Properties"

  Public Property TravelAgencyID() As Integer
    Get
      Return mintTravelAgencyID
    End Get
    Set(ByVal Value As Integer)
      mintTravelAgencyID = Value
    End Set
  End Property

  Public Property LostAccountID() As Integer
    Get
      Return mintLostAccountID
    End Get
    Set(ByVal value As Integer)
      mintLostAccountID = value
    End Set
  End Property

  Public Property LostAccountClass() As String
    Get
      Return mstrLostAccountClass
    End Get
    Set(ByVal Value As String)
      mstrLostAccountClass = Value
    End Set
  End Property

  Public Property LostAccountGroup() As String
    Get
      Return mstrLostAccountGroup
    End Get
    Set(ByVal Value As String)
      mstrLostAccountGroup = Value
    End Set
  End Property

  Public Property LostAccountGreater() As String
    Get
      Return mstrLostAccountGreater
    End Get
    Set(ByVal Value As String)
      mstrLostAccountGreater = Value
    End Set
  End Property

  Public Property LostSubAccount() As String
    Get
      Return mstrLostSubAccount
    End Get
    Set(ByVal Value As String)
      mstrLostSubAccount = Value
    End Set
  End Property

  Public Property LostAuxiliarAccount() As String
    Get
      Return mstrLostAuxiliarAccount
    End Get
    Set(ByVal Value As String)
      mstrLostAuxiliarAccount = Value
    End Set
  End Property

  Public Property LostName() As String
    Get
      Return mstrLostName
    End Get
    Set(ByVal Value As String)
      mstrLostName = Value
    End Set
  End Property

  Public Property UtilityAccountID() As Integer
    Get
      Return mintUtilityAccountID
    End Get
    Set(ByVal value As Integer)
      mintUtilityAccountID = value
    End Set
  End Property

  Public Property UtilityAccountClass() As String
    Get
      Return mstrUtilityAccountClass
    End Get
    Set(ByVal Value As String)
      mstrUtilityAccountClass = Value
    End Set
  End Property

  Public Property UtilityAccountGroup() As String
    Get
      Return mstrUtilityAccountGroup
    End Get
    Set(ByVal Value As String)
      mstrUtilityAccountGroup = Value
    End Set
  End Property

  Public Property UtilityAccountGreater() As String
    Get
      Return mstrUtilityAccountGreater
    End Get
    Set(ByVal Value As String)
      mstrUtilityAccountGreater = Value
    End Set
  End Property

  Public Property UtilitySubAccount() As String
    Get
      Return mstrUtilitySubAccount
    End Get
    Set(ByVal Value As String)
      mstrUtilitySubAccount = Value
    End Set
  End Property

  Public Property UtilityAuxiliarAccount() As String
    Get
      Return mstrUtilityAuxiliarAccount
    End Get
    Set(ByVal Value As String)
      mstrUtilityAuxiliarAccount = Value
    End Set
  End Property

  Public Property UtilityName() As String
    Get
      Return mstrUtilityName
    End Get
    Set(ByVal Value As String)
      mstrUtilityName = Value
    End Set
  End Property

  Public Property UdlFileName() As String
    Get
      Return mUdlFileName
    End Get
    Set(ByVal Value As String)
      mUdlFileName = Value
    End Set
  End Property

#End Region

#Region "Methods"

  Public Function Save(ByVal strUser As String) As Boolean
    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim objParameter As SqlClient.SqlParameter

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mUdlFileName
    objDatabase.SPName = "sp_SaveLostAndUtilityAccounts"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
    objParameters = New Collection

    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
    AddParameter("@intLostAccountID", DbType.Int32, mintLostAccountID, ParameterDirection.Input)
    AddParameter("@intUtilityAccountID", DbType.Int32, mintUtilityAccountID, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
      objAuditoria = New LogAuditoria.clsLog

      objParameter = objParameters.Item(objParameters.Count)

      If objParameter.Value = 1 Then
        objAuditoria.DocumentValue = "CP: " & mstrLostAccountClass & mstrLostAccountGroup & mstrLostAccountGreater & mstrLostSubAccount & mstrLostAuxiliarAccount & " CU: " & mstrUtilityAccountClass & mstrUtilityAccountGroup & mstrUtilityAccountGreater & mstrUtilitySubAccount & mstrUtilityAuxiliarAccount
        objAuditoria.TypeCode = 173
        objAuditoria.User = strUser

      Else
        objAuditoria.DocumentValue = "CP: " & mstrLostAccountClass & mstrLostAccountGroup & mstrLostAccountGreater & mstrLostSubAccount & mstrLostAuxiliarAccount & " CU: " & mstrUtilityAccountClass & mstrUtilityAccountGroup & mstrUtilityAccountGreater & mstrUtilitySubAccount & mstrUtilityAuxiliarAccount
        objAuditoria.TypeCode = 173
        objAuditoria.User = strUser

      End If

      objAuditoria.UdlFileName = Me.mUdlFileName
      objAuditoria.Save()
      objAuditoria = Nothing
      Return True
    End If

    objDatabase = Nothing

  End Function

  Public Function Load() As Boolean
    Dim objDatabase As New DataBaseCompV2.clsDbOperation
    Dim dsAccounts As DataSet
    Dim objRow As DataRow

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mUdlFileName
    objDatabase.SPName = "sp_LoadLostAndUtilityAccounts"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    objParameters = New Collection

    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

    If objDatabase.ExecuteSP(objParameters) Then

      dsAccounts = objDatabase.Dataset

    Else

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
          " " + objDatabase.ErrorDescription)

    End If


    If Not IsNothing(dsAccounts) Then
      If dsAccounts.Tables(0).Rows.Count <> 0 Then
        objRow = dsAccounts.Tables(0).Rows.Item(0)

        Me.LostAccountID = objRow.Item("LostAccountID")
        Me.LostAccountClass = objRow.Item("LostAccountClass")
        Me.LostAccountGroup = objRow.Item("LostAccountGroup")
        Me.LostAccountGreater = objRow.Item("LostAccountGreater")
        Me.LostSubAccount = objRow.Item("LostSubAccount")
        Me.LostAuxiliarAccount = objRow.Item("LostAuxiliarAccount")
        Me.LostName = objRow.Item("LostName")

        Me.UtilityAccountID = objRow.Item("UtilityAccountID")
        Me.UtilityAccountClass = objRow.Item("UtilityAccountClass")
        Me.UtilityAccountGroup = objRow.Item("UtilityAccountGroup")
        Me.UtilityAccountGreater = objRow.Item("UtilityAccountGreater")
        Me.UtilitySubAccount = objRow.Item("UtilitySubAccount")
        Me.UtilityAuxiliarAccount = objRow.Item("UtilityAuxiliarAccount")
        Me.UtilityName = objRow.Item("UtilityName")

        Return True

      Else

        ' Throw New System.Exception("No existe ese SubGrupo de Cuenta en el sistema")
        Return False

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
