Public Class ActivitiesEconomics
    'Autor:             Ing. Elizabeth González
    'Fecha Creacion:    01/07/2005
    'Proposito:         Objeto de manejo de la tabla Actividades Economicas
    'Modificado por:    
    'Fecha Modificado:  

#Region "Variables"
    Private mintID As Integer
    Private mintCodeDANE As Integer
    Private mstrName As String

    Private mstrMessageError As String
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
    End Property 'ID

    Public Property CodeDANE() As Integer
        Get
            Return mintCodeDANE
        End Get
        Set(ByVal Value As Integer)
            mintCodeDANE = Value
        End Set
    End Property 'Código DANE

    Public Property Name() As String
        Get
            Return mstrName
        End Get
        Set(ByVal Value As String)
            mstrName = Value
        End Set
    End Property 'Nombre de la ciudad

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

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListActivitiesEconomics"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function 'Lista la Actividades Economicas

    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsActivities As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.String, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadEconomicActivity"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsActivities = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsActivities) Then
            If dsActivities.Tables(0).Rows.Count <> 0 Then
                objRow = dsActivities.Tables(0).Rows.Item(0)
                Me.CodeDANE = objRow.Item("CodeDANE")
                Me.Name = objRow.Item("Name")

                Return True
            Else
                Throw New System.Exception("No Hay existe ese aeropuerto")
                Return False

            End If
        Else
            Return False
        End If
    End Function 'Carga una Actividad Economica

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

        AddParameter("@intID", DbType.String, mintID, ParameterDirection.Input)
        AddParameter("@intCodeDANE", DbType.String, mintCodeDANE, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)
        AddParameter("@intTransaction", DbType.Int32, "0", ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_SaveActivitiesEconomics"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)

            If objParameter.Value = 1 Then
                objAuditoria.DocumentValue = Me.CodeDANE
                objAuditoria.TypeCode = 58
                objAuditoria.User = strUsuario

            Else
                objAuditoria.DocumentValue = Me.CodeDANE
                objAuditoria.TypeCode = 57
                objAuditoria.User = strUsuario
            End If

            objAuditoria.UdlFileName = Me.UdlFileName
            objAuditoria.Save()

            Return True

            objAuditoria = Nothing
            Return True
        End If

        objDatabase = Nothing
    End Function 'Graba una Actividad Economica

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
