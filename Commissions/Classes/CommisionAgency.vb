Imports DB_Component_V2

'Autor:             Ing. Daniel Torres De Janón
'Fecha Creacion:    07/04/2004
'Proposito:         Objeto de manejo de la tabla de Comisiones Agencias por producto proveedor
'Modificado por:    
'Fecha Modificado: 

Public Class clsCommisionAgency

#Region "Variables"
  Private mintID As Integer
  Private mintProductID As Integer
  Private mintSupplierID As Integer
  Private mdecAgencyPercentage As Decimal
  Private mintTravelAgencyID As Integer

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

  Public Property ProductID() As Integer
    Get
      Return mintProductID
    End Get
    Set(ByVal Value As Integer)
      mintProductID = Value
    End Set
  End Property

  Public Property SupplierID() As Integer
    Get
      Return mintSupplierID
    End Get
    Set(ByVal Value As Integer)
      mintSupplierID = Value
    End Set
  End Property

  Public Property AgencyPercentage() As Decimal
    Get
      Return mdecAgencyPercentage
    End Get
    Set(ByVal Value As Decimal)
      mdecAgencyPercentage = Value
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

  Public Property UdlFileName() As String
    Get
      Return mstrUdlFileName
    End Get
    Set(ByVal Value As String)
      mstrUdlFileName = Value
    End Set
  End Property
#End Region

#Region "Methodos"
  Public Function List() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intProductID", DbType.Int32, mintProductID, ParameterDirection.Input)
    AddParameter("@intSupplierID", DbType.Int32, mintSupplierID, ParameterDirection.Input)
    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListCommisionAgency"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function Load() As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim dsCommisionAgency As DataSet
    Dim objRow As DataRow

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_LoadCommisionAgency"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      dsCommisionAgency = objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False
    End If

    If Not IsNothing(dsCommisionAgency) Then
      If dsCommisionAgency.Tables(0).Rows.Count <> 0 Then
        objRow = dsCommisionAgency.Tables(0).Rows.Item(0)
        Me.ID = objRow.Item("ID")
        Me.ProductID = objRow.Item("ProductID")
        Me.SupplierID = objRow.Item("SupplierID")
        Me.TravelAgencyID = objRow.Item("TravelAgencyID")
        Me.AgencyPercentage = objRow.Item("AgencyPercentage")

        Return True
      Else
        Throw New System.Exception("No existe esta Comisión")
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
    AddParameter("@intProductID", DbType.Int32, mintProductID, ParameterDirection.Input)
    AddTxParameterDec("@decComissionPercentage", System.Data.SqlDbType.Decimal, mdecAgencyPercentage, ParameterDirection.Input, 9, CType(10, Byte), CType(2, Byte))
    AddParameter("@intSupplierID", DbType.Int32, mintSupplierID, ParameterDirection.Input)
    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
    AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.Output)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_SaveCommisionAgency"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
      objAuditoria = New LogAuditoria.clsLog

      objParameter = objParameters.Item(objParameters.Count)

      If objParameter.Value = 1 Then
        objAuditoria.DocumentValue = CType(Me.mintProductID, String) & Space(2) & CType(Me.mintSupplierID, String) & Space(2) & CType(Me.TravelAgencyID, String)
        objAuditoria.TypeCode = 122
        objAuditoria.User = strUsuario

      Else
        objAuditoria.DocumentValue = CType(Me.mintProductID, String) & Space(2) & CType(Me.mintSupplierID, String) & Space(2) & CType(Me.TravelAgencyID, String)
        objAuditoria.TypeCode = 121
        objAuditoria.User = strUsuario
      End If

      objAuditoria.UdlFileName = Me.UdlFileName
      objAuditoria.Save()
      Return True

      objAuditoria = Nothing
    End If

    objDatabase = Nothing
  End Function

  Public Function Delete(ByVal strUsuario As String) As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog
    
    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_DeleteCommisionAgency"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      objAuditoria = New LogAuditoria.clsLog
      objAuditoria.DocumentValue = CType(Me.mintProductID, String) & Space(2) & CType(Me.mintSupplierID, String) & Space(2) & CType(Me.TravelAgencyID, String)
      objAuditoria.TypeCode = 123
      objAuditoria.User = strUsuario
      objAuditoria.UdlFileName = Me.UdlFileName
      objAuditoria.Save()
      Return True

      objAuditoria = Nothing

      objDatabase = Nothing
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

  Private Function AddTxParameterDec(ByVal Name As String, _
                                     ByVal Type As System.Data.SqlDbType, _
                                     ByVal Value As String, _
                                     ByVal Direction As Data.ParameterDirection, _
                                     ByVal size As Integer, _
                                     ByVal Pres As Byte, _
                                     ByVal Scale As Byte)

    Dim oParam As New SqlClient.SqlParameter(Name, Type, size)

    oParam.Value = Value

    oParam.Direction = Direction

    oParam.Precision = Pres

    oParam.Scale = Scale

    objParameters.Add(oParam)

  End Function

#End Region
End Class
