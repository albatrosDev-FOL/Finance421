Imports System.Collections.Generic

Public Class ResolutionBE
#Region "Variables"


    Private mstrUdlFileName As String
    Private resolutionNumber As Int64
    Private prefix As String
    Private rangIn As Int64
    Private ranfFin As Int64
    Private dateSince As DateTime
    Private dateTo As DateTime
    Private dateResol As DateTime
    Private travelAgencyID As Int32
    Private contingency As Boolean
    Private tecnicPass As String = ""
    Private mtextResolution As String = ""
    Private mvalidationinvoice As Integer = -1
    Private mvalidationDate As DateTime
    Private misvalidationDate As Boolean


    Private id As Int32

    Private objParameters As Collection

    Public Property MstrUdlFileName1 As String
        Get
            Return mstrUdlFileName
        End Get
        Set(value As String)
            mstrUdlFileName = value
        End Set
    End Property

    Public Property ResolutionNumber1 As Int64
        Get
            Return resolutionNumber
        End Get
        Set(value As Int64)
            resolutionNumber = value
        End Set
    End Property

    Public Property Prefix1 As String
        Get
            Return prefix
        End Get
        Set(value As String)
            prefix = value
        End Set
    End Property

    Public Property RangIn1 As Int64
        Get
            Return rangIn
        End Get
        Set(value As Int64)
            rangIn = value
        End Set
    End Property

    Public Property RanfFin1 As Int64
        Get
            Return ranfFin
        End Get
        Set(value As Int64)
            ranfFin = value
        End Set
    End Property

    Public Property DateSince1 As Date
        Get
            Return dateSince
        End Get
        Set(value As Date)
            dateSince = value
        End Set
    End Property

    Public Property DateTo1 As Date
        Get
            Return dateTo
        End Get
        Set(value As Date)
            dateTo = value
        End Set
    End Property



    Public Property TravelAgencyID1 As Integer
        Get
            Return travelAgencyID
        End Get
        Set(value As Integer)
            travelAgencyID = value
        End Set
    End Property

    Public Property Id1 As Integer
        Get
            Return id
        End Get
        Set(value As Integer)
            id = value
        End Set
    End Property

    Public Property DateResol1 As Date
        Get
            Return dateResol
        End Get
        Set(value As Date)
            dateResol = value
        End Set
    End Property



    Public Property TecnicPass1 As String
        Get
            Return tecnicPass
        End Get
        Set(value As String)
            tecnicPass = value
        End Set
    End Property

    Public Property Contingency1 As Boolean
        Get
            Return contingency
        End Get
        Set(value As Boolean)
            contingency = value
        End Set
    End Property

    Public Property TextResolution As String
        Get
            Return mtextResolution
        End Get
        Set(value As String)
            mtextResolution = value
        End Set
    End Property

    Public Property Validationinvoice As Integer
        Get
            Return mvalidationinvoice
        End Get
        Set(value As Integer)
            mvalidationinvoice = value
        End Set
    End Property

    Public Property ValidationDate As Date
        Get
            Return mvalidationDate
        End Get
        Set(value As Date)
            mvalidationDate = value
        End Set
    End Property

    Public Property IsvalidationDate As Boolean
        Get
            Return misvalidationDate
        End Get
        Set(value As Boolean)
            misvalidationDate = value
        End Set
    End Property


#End Region
#Region "Methods"
    Public Function List() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.mstrUdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation



        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadResolutions"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

     Public Function ListSupportDoc() As DataSet
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.mstrUdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation



        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadResolutionsSupportDoc"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP() Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If
    End Function

    Private Sub AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam As SqlClient.SqlParameter = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)

    End Sub

    Public Function Save(ByVal strUsuario As String, ByVal resolPast As List(Of String)) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim blnBackOffice As Boolean
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.mstrUdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objParameters = New Collection

                AddParameter("@numero", DbType.Int64, resolutionNumber, ParameterDirection.Input)
                AddParameter("@prefijo", DbType.String, prefix, ParameterDirection.Input)
                AddParameter("@rangoI", DbType.Int64, rangIn, ParameterDirection.Input)
                AddParameter("@rangoF", DbType.Int64, ranfFin, ParameterDirection.Input)
                AddParameter("@fechaDesde", DbType.DateTime, dateSince, ParameterDirection.Input)
                AddParameter("@fechaHasta", DbType.DateTime, dateTo, ParameterDirection.Input)
                AddParameter("@fecharesolucion", DbType.DateTime, DateResol1, ParameterDirection.Input)

                AddParameter("@sucursal", DbType.Int32, travelAgencyID, ParameterDirection.Input)
                AddParameter("@contingencia", DbType.Boolean, contingency, ParameterDirection.Input)
                AddParameter("@tecnicPass", DbType.String, tecnicPass, ParameterDirection.Input)
                If Not IsvalidationDate Then
                    AddParameter("@valNumVal", DbType.Int32, Validationinvoice, ParameterDirection.Input)
                Else
                    AddParameter("@dateVal", DbType.DateTime, ValidationDate, ParameterDirection.Input)
                End If


                AddParameter("@intTransaction", DbType.Int32, 0, ParameterDirection.InputOutput)

                AddParameter("@intID", DbType.Int32, Id1, ParameterDirection.InputOutput)


                objDatabase.SPName = "FE_InsertResolution"
                blnBackOffice = objDatabase.ExecuteSP_Tx(objParameters, True)

                objParameter = objParameters.Item(objParameters.Count)

                id = Convert.ToInt32(objParameter.Value)

                If (blnBackOffice) Then
                    objAuditoria = New LogAuditoria.clsLog
                    objParameter = objParameters.Item(objParameters.Count - 1)

                    If objParameter.Value = 1 Then
                        compareInputs(resolPast, strUsuario)


                    Else
                        If contingency Then
                            saveLog(262, strUsuario, resolutionNumber)
                        Else
                            saveLog(252, strUsuario, resolutionNumber)
                        End If

                    End If


                End If




                If blnBackOffice = True Then
                    objDatabase.CommmitTrans()
                Else
                    objDatabase.RollBackTrans()
                    objDatabase.CloseCx_Tx()
                    objDatabase = Nothing
                End If
            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("No se pudo guardar la Resolución " + ex.ToString)
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If
    End Function
     Public Function SaveSupportDoc(ByVal strUsuario As String, ByVal resolPast As List(Of String)) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim blnBackOffice As Boolean
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.mstrUdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objParameters = New Collection

                AddParameter("@numero", DbType.Int64, resolutionNumber, ParameterDirection.Input)
                AddParameter("@prefijo", DbType.String, prefix, ParameterDirection.Input)
                AddParameter("@rangoI", DbType.Int64, rangIn, ParameterDirection.Input)
                AddParameter("@rangoF", DbType.Int64, ranfFin, ParameterDirection.Input)
                AddParameter("@fechaDesde", DbType.DateTime, dateSince, ParameterDirection.Input)
                AddParameter("@fechaHasta", DbType.DateTime, dateTo, ParameterDirection.Input)
                AddParameter("@fecharesolucion", DbType.DateTime, DateResol1, ParameterDirection.Input)
                AddParameter("@sucursal", DbType.Int32, travelAgencyID, ParameterDirection.Input)
                


                AddParameter("@intTransaction", DbType.Int32, 0, ParameterDirection.InputOutput)

                AddParameter("@intID", DbType.Int32, Id1, ParameterDirection.InputOutput)


                objDatabase.SPName = "FE_InsertResolutionSuppDoc"
                blnBackOffice = objDatabase.ExecuteSP_Tx(objParameters, True)

                objParameter = objParameters.Item(objParameters.Count)

                id = Convert.ToInt32(objParameter.Value)

                If (blnBackOffice) Then
                    objAuditoria = New LogAuditoria.clsLog
                    objParameter = objParameters.Item(objParameters.Count - 1)

                    If objParameter.Value = 1 Then
                        compareInputsSupport(resolPast, strUsuario)


                    Else
                        saveLog(263, strUsuario, resolutionNumber)
                    End If
                End If
                If blnBackOffice = True Then
                    objDatabase.CommmitTrans()
                Else
                    objDatabase.RollBackTrans()
                    objDatabase.CloseCx_Tx()
                    objDatabase = Nothing
                End If
            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("No se pudo guardar la Resolución " + ex.ToString)
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If
    End Function
    Private Sub compareInputs(resolPast As List(Of String), ByVal usu As String)


        If Not (resolPast.Item(0).Equals(travelAgencyID.ToString)) Then
            saveLog(253, usu, travelAgencyID.ToString) 'sucursal

        End If
        If Not (resolPast.Item(1).Equals(resolutionNumber.ToString)) Then
            saveLog(254, usu, resolutionNumber.ToString) 'resolucion

        End If
        If Not (resolPast.Item(2).Equals(prefix.ToString)) Then
            saveLog(255, usu, prefix.ToString) 'prefijo

        End If
        If Not (resolPast.Item(3).Equals(rangIn.ToString)) Then
            saveLog(256, usu, rangIn.ToString) 'rangoinicial
        End If
        If Not (resolPast.Item(4).Equals(ranfFin.ToString)) Then
            saveLog(257, usu, ranfFin.ToString) 'rangofinal
        End If
        If Not (DateTime.Parse(resolPast.Item(5)).Equals(dateSince)) Then
            saveLog(258, usu, dateSince.ToString()) 'fechadesde
        End If
        If Not (DateTime.Parse(resolPast.Item(6)).Equals(dateTo)) Then
            saveLog(259, usu, dateTo.ToString()) 'fechahasta
        End If
        If Not (resolPast.Item(7).Equals(tecnicPass)) Then
            saveLog(260, usu, tecnicPass) 'clave tecnica
        End If
        If Not (resolPast.Item(8).Equals(contingency.ToString)) Then
            saveLog(261, usu, contingency) 'contingencia
        End If


    End Sub

    Private Sub compareInputsSupport(resolPast As List(Of String), ByVal usu As String)


        If Not (resolPast.Item(0).Equals(travelAgencyID.ToString)) Then
            saveLog(253, usu, travelAgencyID.ToString) 'sucursal

        End If
        If Not (resolPast.Item(1).Equals(resolutionNumber.ToString)) Then
            saveLog(254, usu, resolutionNumber.ToString) 'resolucion

        End If
        If Not (resolPast.Item(2).Equals(prefix.ToString)) Then
            saveLog(255, usu, prefix.ToString) 'prefijo

        End If
        If Not (resolPast.Item(3).Equals(rangIn.ToString)) Then
            saveLog(256, usu, rangIn.ToString) 'rangoinicial
        End If
        If Not (resolPast.Item(4).Equals(ranfFin.ToString)) Then
            saveLog(257, usu, ranfFin.ToString) 'rangofinal
        End If
        If Not (DateTime.Parse(resolPast.Item(5)).Equals(dateSince)) Then
            saveLog(258, usu, dateSince.ToString()) 'fechadesde
        End If
        If Not (DateTime.Parse(resolPast.Item(6)).Equals(dateTo)) Then
            saveLog(259, usu, dateTo.ToString()) 'fechahasta
        End If
      


    End Sub

    Private Sub saveLog(ByVal typec As Integer, ByVal user As String, ByVal campo As String)
        Dim objAuditoria As LogAuditoria.clsLog
        objAuditoria = New LogAuditoria.clsLog
        objAuditoria.UdlFileName = mstrUdlFileName
        objAuditoria.DocumentValue = "Resolución No. " & id.ToString & "(" & campo & ")"
        objAuditoria.TypeCode = typec
        objAuditoria.User = user
        objAuditoria.Save()
        objAuditoria = Nothing
    End Sub

    Public Function LoadResUpdate(ByVal gintTravelAgencyBranchID As Integer, ByVal gintContingency As Integer) As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.mstrUdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@TravelAgyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
        AddParameter("@Contingency", DbType.Int32, gintContingency, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadResValid"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function
     Public Function LoadResUpdateSupportDoc(ByVal gintTravelAgencyBranchID As Integer) As DataSet

        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation

        If Me.mstrUdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@TravelAgyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "FE_LoadResValidSupportDoc"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If objDatabase.ExecuteSP(objParameters) Then
            Return objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
        End If

    End Function
    Public Function SaveResolutionText(ByVal resid As Integer, ByVal user As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim blnBackOffice As Boolean
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.mstrUdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objParameters = New Collection


                AddParameter("@travid", DbType.Int32, TravelAgencyID1, ParameterDirection.Input)
                AddParameter("@resolutionid", DbType.Int32, resid, ParameterDirection.Input)
                AddParameter("@texto", DbType.String, mtextResolution, ParameterDirection.Input)
                AddParameter("@type", DbType.Int32, 0, ParameterDirection.InputOutput)

                objDatabase.SPName = "FE_InsertResolutionText"
                blnBackOffice = objDatabase.ExecuteSP_Tx(objParameters, True)




                objAuditoria = New LogAuditoria.clsLog
                objParameter = objParameters.Item(objParameters.Count)

                If objParameter.Value = 1 Then
                    saveLog(851, user, "Texto resolución: " + resid.ToString)
                Else
                    saveLog(852, user, "Texto resolución: " + resid.ToString)
                End If







                If blnBackOffice = True Then
                    objDatabase.CommmitTrans()
                Else
                    objDatabase.RollBackTrans()
                    objDatabase.CloseCx_Tx()
                    objDatabase = Nothing
                End If

            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("No se pudo guardar la Resolución " + ex.Message)
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try

        End If
        Return True
    End Function
     Public Function SaveResolutionTextSupportDoc(ByVal resid As Integer, ByVal user As String) As Boolean
        Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter
        Dim blnBackOffice As Boolean
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.mstrUdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objParameters = New Collection


                AddParameter("@travid", DbType.Int32, TravelAgencyID1, ParameterDirection.Input)
                AddParameter("@resolutionid", DbType.Int32, resid, ParameterDirection.Input)
                AddParameter("@texto", DbType.String, mtextResolution, ParameterDirection.Input)
                AddParameter("@type", DbType.Int32, 0, ParameterDirection.InputOutput)

                objDatabase.SPName = "FE_InsertResolutionTextSupportDoc"
                blnBackOffice = objDatabase.ExecuteSP_Tx(objParameters, True)




                objAuditoria = New LogAuditoria.clsLog
                objParameter = objParameters.Item(objParameters.Count)

                If objParameter.Value = 1 Then
                    saveLog(857, user, "Texto resolución: " + resid.ToString)
                Else
                    saveLog(858, user, "Texto resolución: " + resid.ToString)
                End If







                If blnBackOffice = True Then
                    objDatabase.CommmitTrans()
                Else
                    objDatabase.RollBackTrans()
                    objDatabase.CloseCx_Tx()
                    objDatabase = Nothing
                End If

            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("No se pudo guardar la Resolución " + ex.Message)
                Return False
            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try

        End If
        Return True
    End Function
#End Region


End Class
