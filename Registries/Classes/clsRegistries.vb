'Autor:             Ing. Sandra Rincón
'Fecha Creacion:    01/03/2004
'Proposito:         Objeto de manejo de la tabla de registro de 
'                   causaciones
'Modificado por:    
'Fecha Modificado:

Public Class clsRegistries

#Region "Variables"

    Private mintID As Integer 'ID de la Causacion

    Private mintTravelAgencyID As Integer 'Identificación de la Agencia
    Private mstrTravelAgencyName As String ' Nombre de la Agencia

    Private mstrName As String 'Nombre de la causación

    Private mdsRegistriesDetails As DataSet    'Colección de detalles de las causaciones

    Private mstrMessageError As String
    Private mstrUdlFileName As String
    Private objParameters As Collection
    Private objParametersRegistriesDetails As Collection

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

    Public Property Name() As String
        Get
            Return mstrName
        End Get
        Set(ByVal Value As String)
            mstrName = Value
        End Set
    End Property

    Public Property RegistriesDetails() As DataSet
        Get
            Return mdsRegistriesDetails
        End Get
        Set(ByVal Value As DataSet)
            mdsRegistriesDetails = Value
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

    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_ListRegistries"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsRegistry As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_LoadRegistry"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then
            dsRegistry = objDatabase.Dataset

        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsRegistry) Then
            If dsRegistry.Tables(0).Rows.Count <> 0 Then
                objRow = dsRegistry.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.TravelAgencyID = objRow.Item("TravelAgencyID")
                Me.TravelAgencyName = objRow.Item("TravelAgencyName")
                Me.Name = objRow.Item("Name")
                Me.RegistriesDetails = New DataSet
                Me.RegistriesDetails = dsRegistry
                Me.RegistriesDetails.Tables.Remove(Me.RegistriesDetails.Tables(0))

                Return True
            Else
                Throw New System.Exception("No existe ese registro en el sistema")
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
        Dim ColParametersRegistryDetails As Collection
        Dim intMaxID As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        AddParameter_PTX("@intID", System.Data.SqlDbType.Int, mintID, ParameterDirection.Input)
        AddParameter_PTX("@intTravelAgencyID", System.Data.SqlDbType.Int, mintTravelAgencyID, ParameterDirection.Input)
        AddParameter_PTX("@strName", System.Data.SqlDbType.VarChar, mstrName, ParameterDirection.Input)
        AddParameter_PTX("@intMaxID", System.Data.SqlDbType.Int, "0", ParameterDirection.Output)
        AddParameter_PTX("@intTransaction", System.Data.SqlDbType.Int, "0", ParameterDirection.Output)


        ColParametersRegistryDetails = CreateRegistryDetailsParams()

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            objDatabase.InsertParameters = objParameters
            objDatabase.SPName = "sp_SaveRegistry"

            Try

                objDatabase.ExecuteSP_Tx(objParameters, False)
                
                If mintID > 0 Then
                    objParameters = Nothing
                    objParameters = New Collection

                    AddParameter_PTX("@intRegistryID", System.Data.SqlDbType.Int, mintID, ParameterDirection.Input)
                    objDatabase.InsertParameters = objParameters
                    objDatabase.SPName = "sp_DeleteRegistryDetails"
                    objDatabase.ExecuteSP_Tx(objParameters, False)

                    objDatabase.InsertParameters = ColParametersRegistryDetails
                    objDatabase.InsertSpName_Tx = "sp_InsertUpdRegistryDetails"

                Else
                    objDatabase.InsertParameters = ColParametersRegistryDetails
                    objDatabase.InsertSpName_Tx = "sp_InsertRegistryDetails"

                    objParameter = objParameters.Item(objParameters.Count - 1)
                    intMaxID = objParameter.Value

                    Call mUpdateDataSet(intMaxID)
                End If

                objDatabase.UpdateDs(mdsRegistriesDetails.Tables(0), False)

                objDatabase.CommmitTrans()

                objAuditoria = New LogAuditoria.clsLog

                objParameter = objParameters.Item(objParameters.Count)

                If objParameter.Value = 1 Then
                    objAuditoria.DocumentValue = Me.ID
                    objAuditoria.TypeCode = 37
                    objAuditoria.User = strUsuario

                Else
                    objAuditoria.DocumentValue = Me.ID
                    objAuditoria.TypeCode = 36
                    objAuditoria.User = strUsuario
                End If

                objAuditoria.UdlFileName = mstrUdlFileName
                objAuditoria.Save()

                objAuditoria = Nothing

                Return True

            Catch ex As Exception

                objDatabase.RollBackTrans()
                Throw New System.Exception( _
                    "No se pudo guardar el registro" + ex.ToString)
                Return False

            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing

            End Try
        End If

        objDatabase = Nothing

        Return True
    End Function

    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

        objParametersRegistriesDetails.Add(oParam)

    End Function

    Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam As New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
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

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_DeleteRegistry"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)


            objAuditoria.DocumentValue = Me.ID
            objAuditoria.TypeCode = 38
            objAuditoria.User = strUsuario

            objAuditoria.Save()
            Return True
        End If

        objDatabase = Nothing
        objAuditoria = Nothing
    End Function

    Private Function CreateRegistryDetailsParams() As Collection

        objParametersRegistriesDetails = New Collection

        AddParameter_TX("@intRegistryID", System.Data.SqlDbType.Int, 4, "RegistryID")
        AddParameter_TX("@strDescription", System.Data.SqlDbType.VarChar, 100, "Description")
        AddParameter_TX("@intCostCenterID", System.Data.SqlDbType.Int, 4, "CostCenterID")
        AddParameter_TX("@intPercentage", System.Data.SqlDbType.Int, 4, "Percentage")

        Return objParametersRegistriesDetails

    End Function

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function

    Private Sub mUpdateDataSet(ByVal intMaxID As Integer)
        Dim intIndex As Integer

        For intIndex = 0 To mdsRegistriesDetails.Tables(0).Rows.Count - 1
            mdsRegistriesDetails.Tables(0).Rows(intIndex).Item("RegistryID") = intMaxID
        Next
    End Sub
#End Region

End Class
