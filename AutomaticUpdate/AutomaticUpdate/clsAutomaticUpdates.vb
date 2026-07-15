Namespace AutomaticUpdate
    Public Class clsAutomaticUpdates
        Private mintPollInterval As Integer
        Private mStrUpdateURL As String
        Private mIntDownloadRetryAttemps As String
        Private mUdlFileName As String
        Public moParams As Collection
        Private intTravelAgencyBranchId As Integer
        Private mstrScriptPath As String

        Public Property UdlFileName As String
            Get
                Return mUdlFileName
            End Get
            Set(ByVal Value As String)
                mUdlFileName = Value
            End Set
        End Property
        Public Property oParams As Collection
            Get
                Return moParams
            End Get
            Set(ByVal Value As Collection)
                moParams = Value
            End Set
        End Property

        Public Property PollInterval() As Integer
            Get
                Return mintPollInterval
            End Get
            Set(ByVal Value As Integer)
                mintPollInterval = Value
            End Set
        End Property
        Public Property UpdateURL As String
            Get
                Return mStrUpdateURL
            End Get
            Set(ByVal Value As String)
                mStrUpdateURL = Value
            End Set
        End Property
        Public Property DownloadRetryAttemps() As Integer
            Get
                Return mIntDownloadRetryAttemps
            End Get
            Set(ByVal Value As Integer)
                mIntDownloadRetryAttemps = Value
            End Set
        End Property
        Public Property TravelAgencyBranchId() As Integer
            Get
                Return intTravelAgencyBranchId
            End Get
            Set(ByVal Value As Integer)
                intTravelAgencyBranchId = Value
            End Set
        End Property

        Public Function Save() As Boolean
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            oParams = New Collection


            AddTxParameterSptx("@TravelagencyBranchId", SqlDbType.Int, Me.TravelAgencyBranchId, 4, ParameterDirection.Input)
            AddTxParameterSptx("@UpdateURL", SqlDbType.VarChar, Me.UpdateURL, 100, ParameterDirection.Input)
            AddTxParameterSptx("@PollInterval", SqlDbType.Int, Me.PollInterval, 4, ParameterDirection.Input)
            AddTxParameterSptx("@DownloadRetryAttempsParamId", SqlDbType.Int, Me.DownloadRetryAttemps, 4, ParameterDirection.Input)


            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "sp_upd_UpdateParameters"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery

            If objDatabase.ExecuteSP(oParams) Then
                Return True
            Else
                objDatabase = Nothing
                Return False
            End If
        End Function
        Public Function Load() As Boolean
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation

            oParams = New Collection


            AddTxParameterSptx("@TravelagencyBranchId", SqlDbType.Int, Me.TravelAgencyBranchId, 4, ParameterDirection.Input)

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_LOAD_UPDATEPARAMETERS"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(oParams) Then
                If objDatabase.Dataset.Tables(0).Rows.Count > 0 Then
                    Dim Dr As DataRow
                    Dr = objDatabase.Dataset.Tables(0).Rows(0)
                    Me.UpdateURL = Dr.Item("StringValue")
                End If

                If objDatabase.Dataset.Tables(1).Rows.Count > 0 Then
                    Dim Dr As DataRow
                    Dr = objDatabase.Dataset.Tables(1).Rows(0)
                    Me.PollInterval = Dr.Item("NumericValue")
                End If

                If objDatabase.Dataset.Tables(2).Rows.Count > 0 Then
                    Dim Dr As DataRow
                    Dr = objDatabase.Dataset.Tables(2).Rows(0)
                    Me.DownloadRetryAttemps = Dr.Item("NumericValue")
                End If

                Return True
            Else
                objDatabase = Nothing
                Return False
            End If

        End Function

        Private Function AddTxParameter(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As Object, ByVal Direction As Data.ParameterDirection)

            Dim oParam As New SqlClient.SqlParameter(Name, Type)
            oParam.Value = Value
            oParam.Direction = Direction
            oParams.Add(oParam)

        End Function
        Public Function UpdateScripts()
            Dim ScriptFileNames() As String
            Dim en As System.Collections.IEnumerator
            Dim ostream As IO.TextReader
            Dim strScriptCommands As String
            Dim strLine As String

            'odb.UDLFile = Me.UdlFileName
            'odb.SPName = "SP_LIST_SCRIPTS"
            'odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            'If odb.ExecuteSP() Then
            '  ds = odb.Dataset
            'End If
            ' ds=
            Dim oFolder As System.IO.Directory
            Dim oFile As System.IO.File
            ScriptFileNames = oFolder.GetFileSystemEntries(Me.ScriptPath, "*.sql")
            en = ScriptFileNames.GetEnumerator

            While en.MoveNext
                ostream = oFile.OpenText(CStr(en.Current))
                strLine = ""

                While Not strLine Is Nothing

                    strLine = ostream.ReadLine()
                    If InStr(strLine, "GO", CompareMethod.Text) And Len(Trim(strLine)) = 2 Then
                        ''strScriptCommands &= strLine & vbNewLine no agrego go
                        Call ExecuteCommands(strScriptCommands)
                        strScriptCommands = ""
                    Else
                        If Len(Trim(strLine)) <> 0 Then
                            strScriptCommands &= strLine & vbNewLine
                        End If
                    End If
                End While
                ' oFile.GetCreationTime()
                Console.WriteLine(CStr(en.Current))
            End While

        End Function
        Private Function ExecuteCommands(ByVal strCommand As String) As Boolean
            Dim oDb As New DB_Component_V2.DataBaseCompV2.clsDbOperation

            oParams = New Collection
            oDb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileName
            oDb.SPName = "sp_executesql"
            oDb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            AddTxParameter("@stmt", SqlDbType.NText, strCommand, ParameterDirection.Input)
            oDb.OpenCx_Tx()
            oDb.BeginTrans()

            Try
                oDb.ExecuteSP_Tx(oParams, False)

            Catch ex As Exception
                oDb.RollBackTrans()
            End Try
            oDb.CommmitTrans()

        End Function

        Private Function AddTxParameterSptx(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As Object, ByVal size As Integer, ByVal Direction As Data.ParameterDirection)
            Dim oParam As New SqlClient.SqlParameter(Name, Type, size)

            oParam.Value = Value
            oParam.Direction = Direction
            oParams.Add(oParam)

        End Function
        Public Function ListExecutedScripts() As DataSet
            Dim objDatabase As DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim oDataset As DataSet

            If Me.UdlFileName = "" Then
                Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            End If

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            oParams = New Collection

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "SP_LIST_SCRIPTS"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

            If objDatabase.ExecuteSP(oParams) Then
                oDataset = objDatabase.Dataset
                objDatabase = Nothing
                Return oDataset
            Else
                Return Nothing
            End If

        End Function
        Public Property ScriptPath() As String
            Get
                Return mstrScriptPath
            End Get
            Set(ByVal Value As String)
                mstrScriptPath = Value
            End Set
        End Property

    End Class
End Namespace


