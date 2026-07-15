Public Class ObtenerDatos

#Region "Variables"
    Private mstrUdlFileName As String
    Private objParameters As Collection
#End Region

#Region "Propiedades"
    Public Property UdlFileName()
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value)
            mstrUdlFileName = Value
        End Set
    End Property
#End Region

#Region "Metodos"
    Public Function List(ByVal Desde As String, ByVal Hasta As String) As DataSet
        Dim objDataBase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Por Favor Escriba el UdlFileName")
        End If

        objParameters = New Collection

        AddParameter("@FechaInit", DbType.DateTime, Desde, ParameterDirection.Input)
        AddParameter("@FechaFin", DbType.DateTime, Hasta, ParameterDirection.Input)
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "Sp_FileTxtCxp"
        objDataBase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDataBase.ExecuteSP(objParameters) = True Then
            Return objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)

        End If
    End Function

    Public Function ListFileCountble(ByVal Desde As String, ByVal Hasta As String) As DataSet
        Dim objDataBase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Por Favor Escriba el UdlFileName")
        End If

        objParameters = New Collection

        AddParameter("@datInitialDate", DbType.DateTime, Desde, ParameterDirection.Input)
        AddParameter("@datFinalDate", DbType.DateTime, Hasta, ParameterDirection.Input)
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "sp_FileTxtCountableMov"
        objDataBase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDataBase.ExecuteSP(objParameters) = True Then
            Return objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)

        End If

    End Function

    Public Function ListFilePLE(ByVal Desde As String, ByVal Hasta As String) As DataSet
        Dim objDataBase As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Por Favor Escriba el UdlFileName")
        End If

        objParameters = New Collection

        AddParameter("@FechaIni", DbType.DateTime, Desde, ParameterDirection.Input)
        AddParameter("@FechaFin", DbType.DateTime, Hasta, ParameterDirection.Input)
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & mstrUdlFileName
        objDataBase.SPName = "Sp_FileTxtPLE"
        objDataBase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDataBase.ExecuteSP(objParameters) = True Then
            Return objDataBase.Dataset
        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)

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
#End Region



End Class
