Imports DB_Component_V2

'Autor:             Ing. Daniel Torres De Janón
'Fecha Creacion:    17/03/2004
'Proposito:         Objeto de manejo de la tabla de Sub-Productos Proveedores
'Modificado por:    
'Fecha Modificado:  

Public Class clsSubProductsBySupplier

#Region "Enumerations"
    Public Enum QueryTypes
        Original = 0
        CommissionManagement = 1
    End Enum
#End Region

#Region "Variables"
  Private mintSupplierID As Integer
  Private mdsSubProductsBySupplier As DataSet
  Private mintTravelAgencyBranchID As Integer
  Private mintQueryType As Integer
  Private mstrSupplierName As String

  Private mstrUdlFileName As String
  Private objParameters As Collection
  Private objParametersRegistriesDetails As Collection
#End Region

#Region "Properties"
  Public Property SupplierID() As Integer
    Get
      Return mintSupplierID
    End Get
    Set(ByVal Value As Integer)
      mintSupplierID = Value
    End Set
  End Property
  Public Property QueryType() As Integer
    Get
      Return mintQueryType
    End Get
    Set(ByVal Value As Integer)
      mintQueryType = Value
    End Set
  End Property
  Public Property SupplierName() As String
    Get
      Return mstrSupplierName
    End Get
    Set(ByVal Value As String)
      mstrSupplierName = Value
    End Set
  End Property

  Public Property SubProductsBySupplier() As DataSet
    Get
      Return mdsSubProductsBySupplier
    End Get
    Set(ByVal Value As DataSet)
      mdsSubProductsBySupplier = Value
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

  Public Overloads Function List() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection
    AddParameter("@intQueryType", DbType.Int32, mintQueryType, ParameterDirection.Input)
    AddParameter("@intSupplierID", DbType.String, mintSupplierID, ParameterDirection.Input)
    AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
    AddParameter("@strDistinctMultiSupplierID", DbType.String, " ", ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListSubProductsSupplier"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Overloads Function List(ByVal strDistinctMultiSupplierID As String) As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection
    AddParameter("@intQueryType", DbType.Int32, mintQueryType, ParameterDirection.Input)
    AddParameter("@intSupplierID", DbType.String, mintSupplierID, ParameterDirection.Input)
    AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
    AddParameter("@strDistinctMultiSupplierID", DbType.String, strDistinctMultiSupplierID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListSubProductsSupplier"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Overloads Function ListSubproductsBySupplier() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intSupplierID", DbType.String, mintSupplierID, ParameterDirection.Input)
    AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListSubProductsSupplier"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function Load() As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim dsProducts As DataSet
    Dim objRow As DataRow

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection
    Try
      AddParameter("@intSupplierID", DbType.Int32, mintSupplierID, ParameterDirection.Input)

      objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
      objDatabase.SPName = "sp_LoadSubProductBySupplier"
      objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

      If objDatabase.ExecuteSP(objParameters) Then
        dsProducts = objDatabase.Dataset

      Else
        Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        Return False
      End If

      If Not IsNothing(dsProducts) Then

        If dsProducts.Tables(0).Rows.Count > 0 Then
          objRow = dsProducts.Tables(0).Rows.Item(0)
          Me.SupplierID = objRow.Item("SupplierID")

          Me.SubProductsBySupplier = New DataSet
          Me.SubProductsBySupplier = dsProducts

          Return True
        Else
          Return False
        End If
      Else
        Return False
      End If
    Catch ex As Exception
      Throw New System.Exception("¡El proveedor no tiene sub productos asociados!" + ex.Message)
      Return False
    End Try

  End Function

  Public Function Save(ByVal strUsuario As String) As Boolean
    Dim objDatabase As DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog
    Dim objParameter As SqlClient.SqlParameter
    Dim ColParametersRegistryDetails As Collection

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

        AddParameter_PTX("@intSupplierID", System.Data.SqlDbType.Int, mintSupplierID, ParameterDirection.Input, 4)

        objDatabase.InsertParameters = objParameters
        objDatabase.SPName = "sp_DeleteSubProductsBySupplier"
        objDatabase.ExecuteSP_Tx(objParameters, False)

        ColParametersRegistryDetails = CreateRegistryDetailsParams()

        objDatabase.InsertParameters = ColParametersRegistryDetails
        objDatabase.InsertSpName_Tx = "sp_InsertUserTravelAgencyBranches"
        objDatabase.UpdateDs(mdsSubProductsBySupplier.Tables(0), False)

        objDatabase.CommmitTrans()

        objAuditoria = New LogAuditoria.clsLog

        objParameter = objParameters.Item(objParameters.Count)

        objAuditoria.DocumentValue = Me.SupplierName
        objAuditoria.TypeCode = 190
        objAuditoria.User = strUsuario
        objAuditoria.UdlFileName = Me.UdlFileName
        objAuditoria.Save()

      Catch ex As Exception
        objDatabase.RollBackTrans()

        Throw New System.Exception("No se pudo guardar el sub-Producto Proveedor " + ex.ToString)
        Return False

      Finally
        objDatabase.CloseCx_Tx()
        objDatabase = Nothing
      End Try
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

  Private Function CreateRegistryDetailsParams() As Collection

    objParametersRegistriesDetails = New Collection

    AddParameter_TX("@intSupplierID", System.Data.SqlDbType.Int, 4, "SupplierID")
    AddParameter_TX("@intSubProductID", System.Data.SqlDbType.Int, 4, "SubProductID")

    Return objParametersRegistriesDetails
  End Function

  Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

    Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

    objParametersRegistriesDetails.Add(oParam)

  End Function

  Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection, ByVal Size As Integer)

    Dim oParam As New SqlClient.SqlParameter(Name, Type, Size)

    oParam.Value = Value

    oParam.Direction = Direction

    objParameters.Add(oParam)
  End Function
#End Region
End Class
