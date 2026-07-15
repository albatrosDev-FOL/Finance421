Imports DB_Component_V2

Public Class clsSupplierFE
    Private supID As Integer
    Private supService As String
    Private supEndpoint As String
    Private supEndpointHttps As String
    Private timeEjecution As String
    Private mstrUdlFileName As String
    Private objParameters As Collection

    Public Property SupID1 As Integer
        Get
            Return supID
        End Get
        Set(value As Integer)
            supID = value
        End Set
    End Property

    Public Property SupService1 As String
        Get
            Return supService
        End Get
        Set(value As String)
            supService = value
        End Set
    End Property

    Public Property SupEndpoint1 As String
        Get
            Return supEndpoint
        End Get
        Set(value As String)
            supEndpoint = value
        End Set
    End Property

    Public Property MstrUdlFileName1 As String
        Get
            Return mstrUdlFileName
        End Get
        Set(value As String)
            mstrUdlFileName = value
        End Set
    End Property

    Public Property SupEndpointHttps1 As String
        Get
            Return supEndpointHttps
        End Get
        Set(value As String)
            supEndpointHttps = value
        End Set
    End Property

    Public Property TimeEjecution1 As String
        Get
            Return timeEjecution
        End Get
        Set(value As String)
            timeEjecution = value
        End Set
    End Property

    Public Function List() As DataSet
        Dim objDataBase As DataBaseCompV2.clsDbOperation

        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & MstrUdlFileName1

        objDataBase.SPName = "FE_ListSupplier"
        objDataBase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDataBase.ExecuteSP() Then
            Return objDataBase.Dataset

        Else
            Throw New System.Exception(objDataBase.ErrorNumber.ToString + " " + objDataBase.ErrorDescription)
        End If

        objDataBase = Nothing
    End Function

    Public Function ListConfigurationXML() As Object
        Dim objDataBase As DataBaseCompV2.clsDbOperation
        Dim dr As SqlClient.SqlDataReader
        Dim time As String
        objDataBase = New DataBaseCompV2.clsDbOperation
        objDataBase.UDLFile = System.Environment.SystemDirectory & "\DataBasesConnections\" & MstrUdlFileName1

        objDataBase.SPName = "FE_LoadTimeEjecution"
        objDataBase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataReader
        If objDataBase.ExecuteSP(objParameters) Then
            dr = objDataBase.SqlDataReader
            If dr.Read Then
                time = dr.Item("hora")
                dr = Nothing
                objDataBase = Nothing
                Return time
            Else
                Return Nothing
            End If
        Else
            Return Nothing
        End If

        objDataBase = Nothing
    End Function

    Private Sub AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)

        oParam = Nothing
    End Sub

    Public Sub Save()
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim blnBackOffice As Boolean


        If Me.mstrUdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")

        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objParameters = New Collection

                AddParameter("@servicio", DbType.String, supService, ParameterDirection.Input)
                AddParameter("@endpoint_http", DbType.String, supEndpoint, ParameterDirection.Input)
                AddParameter("@endpoint_https", DbType.String, supEndpointHttps, ParameterDirection.Input)
                AddParameter("@idsup", DbType.Int32, supID, ParameterDirection.Input)


                objDatabase.SPName = "FE_InsertSupplierConfiguration"
                blnBackOffice = objDatabase.ExecuteSP_Tx(objParameters, True)

                objParameter = objParameters.Item(objParameters.Count)

                If blnBackOffice = True Then
                    objDatabase.CommmitTrans()
                Else
                    objDatabase.RollBackTrans()
                    objDatabase.CloseCx_Tx()
                    objDatabase = Nothing
                End If
            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("No se pudo guardar la configuración " + ex.ToString)

            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If
    End Sub

    Public Sub SaveConfiguration(ByVal CreatorUser As String)
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim blnBackOffice As Boolean


        If Me.mstrUdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")

        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objParameters = New Collection

                AddParameter("@Time", DbType.String, timeEjecution, ParameterDirection.Input)



                objDatabase.SPName = "FE_SaveTimeEjecution"
                blnBackOffice = objDatabase.ExecuteSP_Tx(objParameters, True)

                objParameter = objParameters.Item(objParameters.Count)


                If blnBackOffice = True Then
                    objDatabase.CommmitTrans()
                Else
                    objDatabase.RollBackTrans()
                    objDatabase.CloseCx_Tx()
                    objDatabase = Nothing
                End If

                Dim oLog As LogAuditoria.clsLog
                If objDatabase.ExecuteSP(objParameters) Then
                    oLog = New LogAuditoria.clsLog
                    oLog.UdlFileName = mstrUdlFileName
                    oLog.DocumentValue = timeEjecution
                    oLog.TypeCode = 263
                    oLog.User = CreatorUser
                    oLog.Save()
                End If
            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("No se pudo guardar la configuración " + ex.ToString)

            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If
    End Sub
End Class
