'Autor:             Ing. Sandra Rincón
'Fecha Creacion:    01/03/2004
'Proposito:         Objeto de manejo de la tabla de Centros de Costos
'Modificado por:    
'Fecha Modificado:

Public Class clsCostCenters

#Region "Variables"
    Private mintID As Integer 'Identificación del centro de costo

    Private mintTravelAgencyID As Integer 'Identificación de la Agencia
    Private mstrTravelAgencyName As String 'Nombre de la Agencia

    Private mstrCode As String 'Código del centro de costo
    Private mstrName As String 'Nombre del Centro de Costo
    Private mintIG As Integer  ' 1 ingresos 2 grastos
    Private mintNoBranch As Integer

    Private mstrUdlFileName As String
    Private objParameters As Collection
#End Region

#Region "Properties"

    Public Property NoBranch() As Integer
        Get
            Return mintNoBranch
        End Get
        Set(ByVal Value As Integer)
            mintNoBranch = Value
        End Set
    End Property


    Public Property IG() As Integer
        Get
            Return mintIG
        End Get
        Set(ByVal Value As Integer)
            mintIG = Value
        End Set
    End Property


    Public Property ID() As Integer
        Get
            Return mintID
        End Get
        Set(ByVal Value As Integer)
            mintID = Value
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

    Public Property Code() As String
        Get
            Return mstrCode
        End Get
        Set(ByVal Value As String)
            mstrCode = Value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return mstrName
        End Get
        Set(ByVal Value As String)
            mstrName = Value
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

    Public Function ListBuCC() As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@intTipo", DbType.Int32, mintIG, ParameterDirection.Input)
        AddParameter("@intNoBranch", DbType.Int32, mintNoBranch, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListBUCostCenters"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function

    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@strCode", DbType.String, mstrCode, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListCountableCostCenters"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsCostCenter As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadCountableCostCenter"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsCostCenter = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsCostCenter) Then
            If dsCostCenter.Tables(0).Rows.Count <> 0 Then
                objRow = dsCostCenter.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.TravelAgencyID = objRow.Item("TravelAgencyID")
                Me.TravelAgencyName = objRow.Item("TravelAgencyName")
                Me.Code = objRow.Item("Code")
                Me.Name = objRow.Item("Name")
                Me.IG = objRow.Item("Tipo")
                Return True
            Else
                Throw New System.Exception("No existe ese centro de costo en el sistema")
                Return False

            End If
        Else
            Return False
        End If
    End Function

    Public Function ExistCostCenterCode() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsCostCenter As DataSet

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@strCode", DbType.String, mstrCode, ParameterDirection.Input)
        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ExistCostCenterCode"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsCostCenter = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsCostCenter) Then
            If dsCostCenter.Tables(0).Rows.Count <> 0 Then
                Return True
            Else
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
        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@strCode", DbType.String, mstrCode, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.Output)
        AddParameter("@intIG", DbType.Int32, mintIG, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveCountableCostCenter"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)

            objAuditoria.UdlFileName = Me.UdlFileName
            If objParameter.Value = 1 Then
                objAuditoria.DocumentValue = Me.Name
                objAuditoria.TypeCode = 21
                objAuditoria.User = strUsuario

            Else
                objAuditoria.DocumentValue = Me.Name
                objAuditoria.TypeCode = 22
                objAuditoria.User = strUsuario

            End If

            objAuditoria.Save()
            Return True
        End If

        objDatabase = Nothing
        objAuditoria = Nothing
    End Function

    Public Function Delete(ByVal strUsuario As String) As Boolean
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
        AddParameter("@resul", DbType.Boolean, False, ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_DeleteCountableCostCenter"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else

            If objParameters.Item(2).Value = True Then

                objAuditoria = New LogAuditoria.clsLog
                objParameter = objParameters.Item(objParameters.Count)
                objAuditoria.DocumentValue = Me.Name
                objAuditoria.TypeCode = 23
                objAuditoria.User = strUsuario

                objAuditoria.Save()

                Return True
            Else
                Return False
            End If

            Return True
        End If

        objDatabase = Nothing
        objAuditoria = Nothing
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
