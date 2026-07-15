Imports DB_Component_V2

'Autor:             Ing. Daniel Torres De Janón
'Fecha Creacion:    17/03/2004
'Proposito:         Objeto de manejo de la tabla de stock de tiquetes
'Modificado por:    
'Fecha Modificado:  

Public Class clsStockTicket
#Region "Variables"
  Private mintID As Integer
  Private mintSupplierId As Integer
  Private mstrAcronymSupplier As String
  Private mstrSerieNumber As String
  Private mstrTicketNumber As String
  Private mintUseSupplierId As Integer
  Private mdtUseDate As DateTime
  Private mintProductStateId As Integer
  Private mintAgencyBranchId As Integer
  Private mintTravelAgencyID As Integer
  Private mstrIataCode As String

  Private mintTicketTypeID As Integer
  Private mintTicketPromotion As Integer
  Private mintStockTypeID As Integer
  Private mdsStockTicket As DataSet
    Private mintSubProductID As Integer '27/03/2006 DT
    Private strProductStateIdRange As String

  Private mstrUdlFileName As String
  Private objParameters As Collection
  Private objParametersRegistriesDetails As Collection
#End Region

#Region "Properties"

  ' 1 nacional   2 internacionl  3 Voucher
  Public Property TicketTypeID() As Integer
    Get
      Return mintTicketTypeID
    End Get
    Set(ByVal Value As Integer)
      mintTicketTypeID = Value
    End Set
  End Property

  Public Property TicketPromotion() As Integer
    Get
      Return mintTicketPromotion
    End Get
    Set(ByVal Value As Integer)
      mintTicketPromotion = Value
    End Set
  End Property

  ' necesitamos oficina por el iata
  Public Property AgencyBranchId() As Integer
    Get
      Return mintAgencyBranchId
    End Get
    Set(ByVal Value As Integer)
      mintAgencyBranchId = Value
    End Set
  End Property

  Public Property ID() As Integer
    Get
      Return mintID
    End Get
    Set(ByVal Value As Integer)
      mintID = Value
    End Set
  End Property 'Identificación

  Public Property SupplierId() As Integer
    Get
      Return mintSupplierId
    End Get
    Set(ByVal Value As Integer)
      mintSupplierId = Value
    End Set
  End Property 'Proveedor

  Public Property AcronymSupplier() As String
    Get
      Return mstrAcronymSupplier
    End Get
    Set(ByVal Value As String)
      mstrAcronymSupplier = Value
    End Set
  End Property

  Public Property SerieNumber() As String
    Get
      Return mstrSerieNumber
    End Get
    Set(ByVal Value As String)
      mstrSerieNumber = Value
    End Set
  End Property 'Serie

  Public Property TicketNumber() As String
    Get
      Return mstrTicketNumber
    End Get
    Set(ByVal Value As String)
      mstrTicketNumber = Value
    End Set
  End Property 'Tiquete

  Public Property UseSupplierId() As Integer
    Get
      Return mintUseSupplierId
    End Get
    Set(ByVal Value As Integer)
      mintUseSupplierId = Value
    End Set
  End Property 'Proveedor que utilizoeltiquete

  Public Property UseDate() As DateTime
    Get
      Return mdtUseDate
    End Get
    Set(ByVal Value As DateTime)
      mdtUseDate = Value
    End Set
  End Property 'Vigencia del producto

  Public Property ProductStateId() As Integer
    Get
      Return mintProductStateId
    End Get
    Set(ByVal Value As Integer)
      mintProductStateId = Value
    End Set
    End Property 'Tipo de producto
    Public Property ProductStateIdRange() As String
        Get
            Return strProductStateIdRange
        End Get
        Set(ByVal Value As String)
            strProductStateIdRange = Value
        End Set
    End Property 'Es el rango de tipo de producto en el que se debe encontrar para cambiarlo a  Property ProductStateId



    Public Property TravelAgencyID() As Integer
        Get
            Return mintTravelAgencyID
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyID = Value
        End Set
    End Property 'Agencia

    Public Property StockTypeID() As Integer
        Get
            Return mintStockTypeID
        End Get
        Set(ByVal Value As Integer)
            mintStockTypeID = Value
        End Set
    End Property 'Tipo de tiquete Internacional,Nacional,Vaucher, BSP

    Public Property IataCode() As String
        Get
            Return mstrIataCode
        End Get
        Set(ByVal Value As String)
            mstrIataCode = Value
        End Set
    End Property

    Public Property StockTicket() As DataSet
        Get
            Return mdsStockTicket
        End Get
        Set(ByVal Value As DataSet)
            mdsStockTicket = Value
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

    Public Property SubProductID() As Integer
        Get
            Return mintSubProductID
        End Get
        Set(ByVal Value As Integer)
            mintSubProductID = Value
        End Set
    End Property '27/03/2006 DT campo para saber el voucher de que sub producto es para el reporte de planes 
#End Region

#Region "Methods"
  Public Function List() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intSupplierId", DbType.Int32, mintSupplierId, ParameterDirection.Input)
    AddParameter("@intTypeTicketID", DbType.Int32, StockTypeID, ParameterDirection.Input)
    AddParameter("@strSerieNumber", DbType.String, mstrSerieNumber, ParameterDirection.Input)
    AddParameter("@strTicketNumber", DbType.String, mstrTicketNumber, ParameterDirection.Input)
    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
    AddParameter("@strAcronymSupplier", DbType.String, mstrAcronymSupplier, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListStock"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function ListSerie() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
    AddParameter("@strAcronymSupplier", DbType.String, mstrAcronymSupplier, ParameterDirection.Input)
    AddParameter("@strIataCode", DbType.String, mstrIataCode, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListSerieStock"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      Return objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If
  End Function

  Public Function ListTicketNumber() As DataSet
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
    AddParameter("@strAcronymSupplier", DbType.String, mstrAcronymSupplier, ParameterDirection.Input)
    AddParameter("@strSerie", DbType.String, mstrSerieNumber, ParameterDirection.Input)
    AddParameter("@strIataCode", DbType.String, mstrIataCode, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_ListTicketNumberStock"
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

    AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_LoadStock"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      dsProducts = objDatabase.Dataset

    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False
    End If

    If Not IsNothing(dsProducts) Then
      If dsProducts.Tables(0).Rows.Count <> 0 Then
        objRow = dsProducts.Tables(0).Rows.Item(0)
        Me.ID = objRow.Item("Id")
        Me.SupplierId = objRow.Item("SupplierId")
        Me.SerieNumber = objRow.Item("SerieNumber")
        Me.TicketNumber = objRow.Item("TicketNumber")
        Me.TravelAgencyID = objRow.Item("TravelAgencyID")
        Me.StockTypeID = objRow.Item("StockTypeID")
        Me.ProductStateId = objRow.Item("ProductStateId")
        If Not IsDBNull(objRow.Item("UseDate")) Then
          Me.UseDate = objRow.Item("UseDate")
        End If
        If Not IsDBNull(objRow.Item("UseSupplierId")) Then
          Me.UseSupplierId = objRow.Item("UseSupplierId")
        End If

        Return True
      Else
        Throw New System.Exception("No Hay existe ese Producto")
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
    AddParameter("@intSupplierId", DbType.Int32, mintSupplierId, ParameterDirection.Input)
    AddParameter("@strSerieNumber", DbType.String, mstrSerieNumber, ParameterDirection.Input)
    AddParameter("@strTicketNumber", DbType.String, mstrTicketNumber, ParameterDirection.Input)
    AddParameter("@intProductStateId", DbType.Int32, mintProductStateId, ParameterDirection.Input)
    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
    AddParameter("@intAgencyBranchId", DbType.Int32, mintAgencyBranchId, ParameterDirection.Input)
    AddParameter("@intTypeTicketID", DbType.Int32, StockTypeID, ParameterDirection.Input)
    AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.InputOutput)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_SaveStock"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
      objAuditoria = New LogAuditoria.clsLog

      objParameter = objParameters.Item(objParameters.Count)

      If objParameter.Value = 1 Then
        objAuditoria.DocumentValue = Me.SupplierId.ToString & Me.SerieNumber & Me.TicketNumber
        objAuditoria.TypeCode = 134
        objAuditoria.User = strUsuario

      Else
        objAuditoria.DocumentValue = Me.SupplierId.ToString & Me.SerieNumber & Me.TicketNumber
        objAuditoria.TypeCode = 133
        objAuditoria.User = strUsuario
      End If

      objAuditoria.UdlFileName = Me.UdlFileName
      objAuditoria.Save()
      Return True

      objAuditoria = Nothing
    End If

    objDatabase = Nothing
  End Function

  Public Function InsertDataSetStock(ByVal strUsuario As String) As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog
    Dim ColParametersRegistryDetails As Collection

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    ColParametersRegistryDetails = CreateRegistryDetailsParams()

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

    If objDatabase.OpenCx_Tx() Then
      objDatabase.BeginTrans()
      Try
        objDatabase.InsertParameters = ColParametersRegistryDetails
        objDatabase.InsertSpName_Tx = "sp_InsertStock"

        objDatabase.UpdateDs(mdsStockTicket.Tables(0), False)

        objDatabase.CommmitTrans()

        objAuditoria = New LogAuditoria.clsLog

        objAuditoria.DocumentValue = Me.SupplierId.ToString & Me.SerieNumber
        objAuditoria.TypeCode = 133
        objAuditoria.User = strUsuario

        objAuditoria.UdlFileName = Me.UdlFileName
        objAuditoria.Save()
        objAuditoria = Nothing
        Return True

      Catch ex As Exception
        objDatabase.RollBackTrans()

        Throw New System.Exception("No se pudo guardar el Concepto " + ex.ToString)
        Return False
      Finally
        objDatabase.CloseCx_Tx()

        objAuditoria = Nothing
        objDatabase = Nothing
      End Try
    End If
  End Function

  Public Function DeleteTickect(ByVal strUsuario As String) As Integer
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog
    Dim objparameter As SqlClient.SqlParameter
    Dim strSalida As String

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intSupplierId", DbType.Int32, mintSupplierId, ParameterDirection.Input)
    AddParameter("@strSerieNumber", DbType.String, mstrSerieNumber, ParameterDirection.Input)
    AddParameter("@strTicketNumber", DbType.String, mstrTicketNumber, ParameterDirection.Input)
    AddParameter("@strSalida", DbType.String, "x", ParameterDirection.InputOutput)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_DeleteTicket"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      objparameter = objParameters.Item(objParameters.Count)
      strSalida = objparameter.Value

      If strSalida = "1" Then
        Throw New System.Exception("No se posible eliminar tiquetes que tengan movimientos contables asociados")
        Return 1
      End If

      objAuditoria = New LogAuditoria.clsLog

      objAuditoria.DocumentValue = Me.SupplierId.ToString & Me.SerieNumber
            objAuditoria.TypeCode = 135
      objAuditoria.User = strUsuario

      objAuditoria.UdlFileName = Me.UdlFileName
      objAuditoria.Save()
      objAuditoria = Nothing

      Return 0
    Else
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return objDatabase.ErrorNumber
    End If

    objDatabase = Nothing
  End Function

  Public Function DeleteDataSetStock(ByVal strUsuario As String, _
                                     ByVal intFromSupplierID As Integer, _
                                     ByVal strFromSerie As String, _
                                     ByVal strFromNumber As String, _
                                     ByVal intEvenSupplierID As Integer, _
                                     ByVal strEvenSerie As String, _
                                     ByVal strEvenNumber As String) As Integer
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objparameter As SqlClient.SqlParameter
    Dim strSalida As String

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intFromSupplierID", DbType.Int32, intFromSupplierID, ParameterDirection.Input)
    AddParameter("@strFromSerie", DbType.String, strFromSerie, ParameterDirection.Input)
    AddParameter("@strFromNumber", DbType.String, strFromNumber, ParameterDirection.Input)
    AddParameter("@intEvenSupplierID", DbType.Int32, intEvenSupplierID, ParameterDirection.Input)
    AddParameter("@strEvenSerie", DbType.String, strEvenSerie, ParameterDirection.Input)
    AddParameter("@strEvenNumber", DbType.String, strEvenNumber, ParameterDirection.Input)
    AddParameter("@strSalida", DbType.String, "x", ParameterDirection.InputOutput)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_DeleteStock"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then

      objparameter = objParameters.Item(objParameters.Count)
      strSalida = objparameter.Value

      If strSalida = "1" Then
        MsgBox("No se posible eliminar tiquetes que tengan movimientos contables asociados", MsgBoxStyle.Exclamation, "Borrar Tiquetes")
      End If

            Return 0
            Dim objAuditoria As LogAuditoria.clsLog
      objAuditoria = New LogAuditoria.clsLog

      objAuditoria.DocumentValue = intFromSupplierID & strFromSerie & "-" & intEvenSupplierID & strEvenSerie
            objAuditoria.TypeCode = 135
      objAuditoria.User = strUsuario

      objAuditoria.UdlFileName = Me.UdlFileName
      objAuditoria.Save()
      objAuditoria = Nothing

    Else
      Return objDatabase.ErrorNumber
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
    End If

    objDatabase = Nothing
  End Function

    Public Function TicketCancellation(ByVal intAgentID As Integer, _
                                       ByVal strUsuario As String) As Integer

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection
        AddParameter("@intSupplierID", DbType.Int32, mintSupplierId, ParameterDirection.Input)
        AddParameter("@strSerie", DbType.String, mstrSerieNumber, ParameterDirection.Input)
        AddParameter("@strTicketNumber", DbType.String, mstrTicketNumber, ParameterDirection.Input)
        AddParameter("@strUseDate", DbType.String, Format(mdtUseDate, "yyyy-MM-dd"), ParameterDirection.Input)
        AddParameter("@intUseSupplierId", DbType.Int32, mintUseSupplierId, ParameterDirection.Input)
        AddParameter("@intProductStateId", DbType.Int32, mintProductStateId, ParameterDirection.Input)
        AddParameter("@intAgentID", DbType.Int32, intAgentID, ParameterDirection.Input)
        AddParameter("@intAgencyBranchId", DbType.Int32, mintAgencyBranchId, ParameterDirection.Input)
        AddParameter("@intTicketTypeID", DbType.Int32, mintTicketTypeID, ParameterDirection.Input)
        AddParameter("@intTicketPromotion", DbType.Int32, mintTicketPromotion, ParameterDirection.Input)
        AddParameter("@intSubProductID", DbType.Int32, mintSubProductID, ParameterDirection.Input)
        AddParameter("@bitIsInSale", DbType.Int32, 0, ParameterDirection.InputOutput)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_TicketCancellation"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then


            If objParameters.Item(12).value = 1 Then

                objAuditoria = New LogAuditoria.clsLog

                objAuditoria.DocumentValue = mintSupplierId.ToString & mstrSerieNumber & mstrTicketNumber
                objAuditoria.TypeCode = 161
                objAuditoria.User = strUsuario

                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.Save()
                objAuditoria = Nothing
                Return 1

            ElseIf objParameters.Item(12).value = 2 Then
                'el tkt no se pudo actualizar
                Return 2
            Else
                ' el tkt estaba en ventas
                Return 0
            End If

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        objDatabase = Nothing
    End Function

    Public Function TicketAnullRev(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        Try
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
                Return False
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            objParameters = New Collection

            AddParameter("@intSupplierID", DbType.Int32, mintSupplierId, ParameterDirection.Input)
            AddParameter("@strSerie", DbType.String, mstrSerieNumber, ParameterDirection.Input)
            AddParameter("@strTicketNumber", DbType.String, mstrTicketNumber, ParameterDirection.Input)
            AddParameter("@strProductStateIdRange", DbType.String, strProductStateIdRange, ParameterDirection.Input)
            AddParameter("@intProductStateId", DbType.Int32, mintProductStateId, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "UPDATESTOCKPRODUCTSTATE"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(objParameters) Then

                objAuditoria = New LogAuditoria.clsLog

                objAuditoria.DocumentValue = mintSupplierId.ToString & mstrSerieNumber & mstrTicketNumber
                objAuditoria.TypeCode = 195
                objAuditoria.User = strUsuario

                objAuditoria.UdlFileName = Me.UdlFileName
                objAuditoria.Save()
                objAuditoria = Nothing
                Return True

            Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
            End If

        Catch ex As Exception
            Throw New Exception(ex.Message)
        Finally
            objDatabase = Nothing
            objAuditoria = Nothing
        End Try
    End Function

    Private Function CreateRegistryDetailsParams() As Collection

        objParametersRegistriesDetails = New Collection

        AddParameter_TX("@intSupplierId", System.Data.SqlDbType.Int, 4, "SupplierId")
        AddParameter_TX("@strSerieNumber", System.Data.SqlDbType.VarChar, 4, "SerieNumber")
        AddParameter_TX("@strTicketNumber", System.Data.SqlDbType.VarChar, 10, "TicketNumber")
        AddParameter_TX("@intProductStateId", System.Data.SqlDbType.Int, 4, "ProductStateId")
        AddParameter_TX("@intTravelAgencyID", System.Data.SqlDbType.Int, 4, "TravelAgencyID")
        AddParameter_TX("@intAgencyBranchId", System.Data.SqlDbType.Int, 4, "AgencyBrancID")
        AddParameter_TX("@intTypeTicketID", System.Data.SqlDbType.VarChar, 1, "TypeTicketID")

        Return objParametersRegistriesDetails
    End Function

    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

        objParametersRegistriesDetails.Add(oParam)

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
