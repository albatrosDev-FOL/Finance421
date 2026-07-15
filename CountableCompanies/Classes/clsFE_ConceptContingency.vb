Public Class clsFE_ConceptContingency
    Private mstrUdlFileName As String
    Private objParameters As Collection

    Private mintID As Integer 'Identificación de la compañía


    Public Property UdlFileName() As String
        Get
            Return mstrUdlFileName
        End Get
        Set(ByVal Value As String)
            mstrUdlFileName = Value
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


    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.mstrUdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadConceptsContingency"

        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function


    Public Function ListContingencyCompany() As DataSet

        Try

            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

            If Me.mstrUdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objParameters = New Collection
            AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
            objDatabase.SPName = "sp_LoadContingencyCompany"

            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            If objDatabase.ExecuteSP(objParameters) Then
                Return objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If

        Catch ex As Exception
            Throw ex
        End Try

    End Function



    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function



End Class