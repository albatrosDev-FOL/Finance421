Imports DB_Component_V2

'Autor:             Ing. Elizabeth González L.
'Fecha Creacion:    18/11/2004
'Proposito:         Objeto de manejo de la tabla de StockSpecial
'Modificado por:    
'Fecha Modificado:  

Public Class clsStockSpecial

#Region "Variables"
    Private mintID As Integer
    Private mstrName As String
    Private mintSupplierID As Integer
    Private mintTravelAgencyID As Integer
    Private mdecPorciento As Decimal
    Private mdecNeto As Decimal
    Private mdecPorciento1 As Decimal
    Private mdecNeto1 As Decimal
    Private mstrMessageError As String
    Private mstrUdlFileName As String
    Private mblnExento As Boolean
    Private objParameters As Collection
    Private intStockSpecialId As Integer
    Private intfileDetailId As Integer
#End Region

#Region "Properties"

    Public Property Exento() As Boolean
        Get
            Return mblnExento
        End Get
        Set(ByVal Value As Boolean)
            mblnExento = Value
        End Set
    End Property

    Public Property Porciento1() As Decimal
        Get
            Return mdecPorciento1
        End Get
        Set(ByVal Value As Decimal)
            mdecPorciento1 = Value
        End Set
    End Property 'Identificación

    Public Property Neto1() As Decimal
        Get
            Return mdecNeto1
        End Get
        Set(ByVal Value As Decimal)
            mdecNeto1 = Value
        End Set
    End Property 'Identificación

    Public Property Porciento() As Decimal
        Get
            Return mdecPorciento
        End Get
        Set(ByVal Value As Decimal)
            mdecPorciento = Value
        End Set
    End Property 'Identificación

    Public Property Neto() As Decimal
        Get
            Return mdecNeto
        End Get
        Set(ByVal Value As Decimal)
            mdecNeto = Value
        End Set
    End Property 'Identificación

    Public Property ID() As Integer
        Get
            Return mintID
        End Get
        Set(ByVal Value As Integer)
            mintID = Value
        End Set
    End Property 'Identificación
    Public Property Name() As String
        Get
            Return mstrName
        End Get
        Set(ByVal Value As String)
            mstrName = Value
        End Set
    End Property 'Descripción del stockSpecial

    Public Property SupplierID() As Integer
        Get
            Return mintSupplierID
        End Get
        Set(ByVal Value As Integer)
            mintSupplierID = Value
        End Set
    End Property 'Código del proveedor

    Public Property TravelAgencyID() As Integer
        Get
            Return mintTravelAgencyID
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyID = Value
        End Set
    End Property 'Código de la agencia

    Public Property UdlFileName() As String
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
        End Set
    End Property
    Public Property StockSpecialId() As Integer
        Get
            Return intStockSpecialId
        End Get
        Set(ByVal Value As Integer)
            intStockSpecialId = Value
        End Set
    End Property
    Public Property FileDetailId() As Integer
        Get
            Return intfileDetailId
        End Get
        Set(ByVal Value As Integer)
            intFileDetailId = Value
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

        AddParameter("@intSupplierID", DbType.String, mintSupplierID, ParameterDirection.Input)
        AddParameter("@intTravelAgenciesID", DbType.String, mintTravelAgencyID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListStockSpecial"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function 'Lista los boletos especiales
    Public Function ListStockSpecialByTicket() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@Id", DbType.String, intfileDetailId, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListStockSpecialByTicket"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function
    Public Function ListStockSpecialById() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@Id", DbType.String, intStockSpecialId, ParameterDirection.Input)
        AddParameter("@SupplierId", DbType.Int64, SupplierID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListStockSpecialById"
        objDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsStockSpecial As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadStockSpecial"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsStockSpecial = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsStockSpecial) Then
            If dsStockSpecial.Tables(0).Rows.Count <> 0 Then
                objRow = dsStockSpecial.Tables(0).Rows.Item(0)
                Me.ID = objRow.Item("Id")
                Me.SupplierID = objRow.Item("SupplierId")
                Me.Name = objRow.Item("Name")
                Me.TravelAgencyID = objRow.Item("TravelAgenciesID")

                Dim com As Decimal
                Dim net As Decimal

                If IsDBNull(objRow.Item("PorComision")) Then
                    com = 0
                Else
                    com = objRow.Item("PorComision")
                End If

                If IsDBNull(objRow.Item("NetoComision")) Then
                    net = 0
                Else
                    net = objRow.Item("NetoComision")
                End If

                If IsDBNull(objRow.Item("Exento")) Then
                    Me.Exento = False
                Else
                    Me.Exento = objRow.Item("Exento")
                End If

                Me.mdecPorciento = com
                Me.mdecNeto = net

                ''''''''''''''
                Dim com1 As Decimal
                Dim net1 As Decimal

                If IsDBNull(objRow.Item("PorPrestacion")) Then
                    com1 = 0
                Else
                    com1 = objRow.Item("PorPrestacion")
                End If

                If IsDBNull(objRow.Item("NetoPrestacion")) Then
                    net1 = 0
                Else
                    net1 = objRow.Item("NetoPrestacion")
                End If

                Me.mdecPorciento1 = com1
                Me.mdecNeto1 = net1

                Return True
            Else
                Throw New System.Exception("No Hay existe ese Producto")
                Return False

            End If
        Else
            Return False
        End If
    End Function 'Carga un stock especial

  Public Function Save(ByVal strUsuario As String) As Boolean
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objAuditoria As LogAuditoria.clsLog

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
      Return False
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
    AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
    AddParameter("@intSupplierId", DbType.Int32, mintSupplierID, ParameterDirection.Input)
    AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

    '''''''''''''''''''''''
    AddParameter("@decPorComision", DbType.Decimal, mdecPorciento, ParameterDirection.Input)
    objParameters.Item(5).Precision = 18
    objParameters.Item(5).Scale = 4

    AddParameter("@decNetoComision", DbType.Decimal, mdecNeto, ParameterDirection.Input)

    objParameters.Item(6).Precision = 18
    objParameters.Item(6).Scale = 2

    AddParameter("@decPorComision1", DbType.Decimal, mdecPorciento1, ParameterDirection.Input)
    objParameters.Item(7).Precision = 18
    objParameters.Item(7).Scale = 4

    AddParameter("@decNetoComision1", DbType.Decimal, mdecNeto1, ParameterDirection.Input)

    objParameters.Item(8).Precision = 18
    objParameters.Item(8).Scale = 2

    AddParameter("@bitExento", DbType.Boolean, Me.Exento, ParameterDirection.Input)

    ''''''''''''''''''''''''''''

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_SaveStockSpecial"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

    If objDatabase.ExecuteSP(objParameters) = False Then
      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
      Return False

    Else
      objAuditoria = New LogAuditoria.clsLog

      If mintID > 0 Then
        objAuditoria.DocumentValue = Me.Name
        objAuditoria.TypeCode = 185
        objAuditoria.User = strUsuario
      Else
        objAuditoria.DocumentValue = Me.Name
        objAuditoria.TypeCode = 184
        objAuditoria.User = strUsuario
      End If

      objAuditoria.UdlFileName = Me.UdlFileName
      objAuditoria.Save()
      Return True

      objAuditoria = Nothing
    End If

    objDatabase = Nothing
  End Function

  Public Function Delete(ByVal strUsuario As String) As Integer
    Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
    Dim objParameter As SqlClient.SqlParameter
    Dim objAuditoria As LogAuditoria.clsLog

    If Me.UdlFileName = "" Then
      Throw New System.Exception("Falta establecer la propiedad UdlFileName")
    End If

    objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

    objParameters = New Collection

    AddParameter("@IntID", DbType.Int32, mintID, ParameterDirection.Input)
    AddParameter("@IntError", DbType.Int32, 0, ParameterDirection.Output)

    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
    objDatabase.SPName = "sp_DeleteStockSpecial"
    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

    If objDatabase.ExecuteSP(objParameters) Then
      objParameter = objParameters.Item(objParameters.Count)

      objAuditoria = New LogAuditoria.clsLog

      objAuditoria.DocumentValue = Me.Name
      objAuditoria.TypeCode = 186
      objAuditoria.User = strUsuario
      objAuditoria.UdlFileName = Me.UdlFileName
      objAuditoria.Save()

      If IsDBNull(objParameter.Value) Then
        Return 0
      Else
        Return objParameter.Value
      End If
    Else
      Return objDatabase.ErrorNumber

      Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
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
