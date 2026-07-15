Imports DB_Component_V2

'Autor:             Ing. Daniel Torres De Janón
'Fecha Creacion:    17/03/2004
'Proposito:         Objeto de manejo de la tabla de Productos
'Modificado por:    
'Fecha Modificado:  

Public Class clsProducts

#Region "Variables"
    Private mintID As Integer
    Private mstrDescription As String
    Private mstrValidityDate As DateTime
    Private mintTravelAgencyBranchID As Integer
    Private mintProductTypeID As Integer
    Private mblnInactive As Boolean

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
    End Property 'Identificación

    Public Property Description() As String
        Get
            Return mstrDescription
        End Get
        Set(ByVal Value As String)
            mstrDescription = Value
        End Set
    End Property 'Descripcción del producto

    Public Property ValidityDate() As DateTime
        Get
            Return mstrValidityDate
        End Get
        Set(ByVal Value As DateTime)
            mstrValidityDate = Value
        End Set
    End Property 'Vigencia del producto

    Public Property TravelAgencyBranchID() As Integer
        Get
            Return mintTravelAgencyBranchID
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyBranchID = Value
        End Set
    End Property 'Sucursal

    Public Property ProductTypeID() As Integer
        Get
            Return mintProductTypeID
        End Get
        Set(ByVal Value As Integer)
            mintProductTypeID = Value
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

    Public Property Inactive() As Boolean
        Get
            Return mblnInactive
        End Get
        Set(ByVal value As Boolean)
            mblnInactive = value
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

        AddParameter("@strDescription", DbType.String, mstrDescription, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListProducts"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListAll() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strDescription", DbType.String, mstrDescription, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListAllProducts"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Overloads Function List(ByVal bListSubProducts As Boolean) As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
        If bListSubProducts Then
            objDatabase.SPName = "sp_ListProductsAndSubProducts"
        Else
            AddParameter("@strDescription", DbType.String, mstrDescription, ParameterDirection.Input)
            objDatabase.SPName = "sp_ListProducts"
        End If

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function ListSubProductDescByProduct() As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        objDatabase.SPName = "ListSubProductDescByProduct"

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
        objDatabase.SPName = "sp_LoadProduct"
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
                Me.ID = objRow.Item("ID")
                Me.Description = objRow.Item("Description")
                Me.ValidityDate = objRow.Item("ValidityDate")
                Me.ProductTypeID = objRow.Item("ProductTypeId")
                Me.Inactive = objRow.Item("Inactive")
                Return True
            Else
                Throw New System.Exception("No se encuentra el Producto")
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
        AddParameter("@strDescription", DbType.String, mstrDescription, ParameterDirection.Input)
        AddParameter("@strValidityDate", DbType.DateTime, mstrValidityDate, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@intProductTypeId", DbType.Int32, mintProductTypeID, ParameterDirection.Input)
        AddParameter("@blnInactive", DbType.Boolean, mblnInactive, ParameterDirection.Input)
        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveProduct"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        Else
            objAuditoria = New LogAuditoria.clsLog
            objParameter = objParameters.Item(objParameters.Count)

            If objParameter.Value = 1 Then
                objAuditoria.DocumentValue = Me.Description
                objAuditoria.TypeCode = 92
                objAuditoria.User = strUsuario
            Else
                objAuditoria.DocumentValue = Me.Description
                objAuditoria.TypeCode = 91
                objAuditoria.User = strUsuario
            End If
            If mblnInactive Then
                objAuditoria.DocumentValue += " - Estado: Inactivo"
            Else
                objAuditoria.DocumentValue += " - Estado: Activo"
            End If

            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()
            Return True
            objAuditoria = Nothing
        End If

        objDatabase = Nothing
    End Function

    Private Sub AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam As New SqlClient.SqlParameter

        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Sub
#End Region
End Class
