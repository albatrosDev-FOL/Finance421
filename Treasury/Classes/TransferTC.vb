Imports DB_Component_V2
Imports System.Data
Imports System.Data.SqlClient


Namespace Treasury


    Public Class TransferTC

#Region "Variables"

        Private objParameters As Collection
        Private mudlFile As String
        Private intTipo As Integer
        Private strCoin As String
        Private mdsData As DataSet
        Private dFechaDesde As DateTime
        Private dFechaHasta As DateTime
        Private intID As Integer
        Private intTreasuryAccountsID1 As Integer
        Private intTreasuryAccountsID2 As Integer
        Private strDocument As String
        Private dtRC1 As DataTable
        Private decTrm As Double
        Private intAgyBranch As Integer
        Private strObservation As String
        Private strUsuario As String

#End Region

#Region "Propertys"

        Public Property Usuario() As String
            Get
                Return strUsuario
            End Get
            Set(ByVal Value As String)
                strUsuario = Value
            End Set
        End Property

        Public Property Observation() As String
            Get
                Return strObservation
            End Get
            Set(ByVal Value As String)
                strObservation = Value
            End Set
        End Property

        Public Property AgyBranch() As Integer
            Get
                Return intAgyBranch
            End Get
            Set(ByVal Value As Integer)
                intAgyBranch = Value
            End Set
        End Property

        Public Property Trm() As Double
            Get
                Return decTrm
            End Get
            Set(ByVal Value As Double)
                decTrm = Value
            End Set
        End Property

        Public Property RC1() As DataTable
            Get
                Return dtRC1
            End Get
            Set(ByVal Value As DataTable)
                dtRC1 = Value
            End Set
        End Property


        Public Property Document() As String
            Get
                Return strDocument
            End Get
            Set(ByVal Value As String)
                strDocument = Value
            End Set
        End Property

        Public Property TreasuryAccountsID1() As Integer
            Get
                Return intTreasuryAccountsID1
            End Get
            Set(ByVal Value As Integer)
                intTreasuryAccountsID1 = Value
            End Set
        End Property

        Public Property TreasuryAccountsID2() As Integer
            Get
                Return intTreasuryAccountsID2
            End Get
            Set(ByVal Value As Integer)
                intTreasuryAccountsID2 = Value
            End Set
        End Property

        Public Property FechaHasta() As DateTime
            Get
                Return dFechaHasta
            End Get
            Set(ByVal Value As DateTime)
                dFechaHasta = Value
            End Set
        End Property

        Public Property FechaDesde() As DateTime
            Get
                Return dFechaDesde
            End Get
            Set(ByVal Value As DateTime)
                dFechaDesde = Value
            End Set
        End Property


        Public Property dsData() As DataSet
            Get
                Return mdsData
            End Get
            Set(ByVal Value As DataSet)
                mdsData = Value
            End Set
        End Property

        Public Property ID() As Integer
            Get
                Return intID
            End Get
            Set(ByVal Value As Integer)
                intID = Value
            End Set
        End Property

        Public Property Tipo() As Integer
            Get
                Return intTipo
            End Get
            Set(ByVal Value As Integer)
                intTipo = Value
            End Set
        End Property

        Public Property Coin() As String
            Get
                Return strCoin
            End Get
            Set(ByVal Value As String)
                strCoin = Value
            End Set
        End Property

        Public Property udlFile() As String
            Get
                Return mudlFile
            End Get
            Set(ByVal Value As String)
                mudlFile = Value
            End Set
        End Property

#End Region

#Region "Methods"

        Public Function ListRCTC() As Boolean

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_LoadRCTC"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@TreasuryAccountsID", DbType.Int32, ID, ParameterDirection.Input)
            AddParameter("@datInitialDate", DbType.DateTime, FechaDesde, ParameterDirection.Input)
            AddParameter("@datFinalDate", DbType.DateTime, FechaHasta, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsData = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing
            Return True

        End Function


        Public Function VerificaCierre() As Boolean

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim dstt As DataTable, resul As Boolean = False

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_VerificaCierreTransTC"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@Cta1", DbType.Int32, intTreasuryAccountsID1, ParameterDirection.Input)
            AddParameter("@Cta2", DbType.Int32, intTreasuryAccountsID2, ParameterDirection.Input)
            AddParameter("@Fecha", DbType.DateTime, FechaDesde, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then
                dstt = objDatabase.Dataset.Tables(0)
                If dstt.Rows(0).Item(0) = 1 Then
                    resul = True
                End If
            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing
            Return resul


        End Function

        Public Function GetCuentasTC() As Boolean

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_GetCuentaTransTC"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@Tipo", DbType.Int32, intTipo, ParameterDirection.Input)
            AddParameter("@Coin", DbType.String, "", ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsData = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing
            Return True

        End Function

        Private Sub FillRcT()

            Dim workRow() As DataRow, row As DataRow
            workRow = dtRC1.Select()
            For Each row In workRow

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
                objDatabase.SPName = "sp_InsertTransferRCTC"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection
                AddParameter("@TreasuryDocumentID", DbType.Int32, row.Item("TreasuryDocumentID"), ParameterDirection.Input)
                AddParameter("@DocumentNumber", DbType.String, row.Item("DocumentNumber"), ParameterDirection.Input)
                AddParameter("@Valor", DbType.Double, row.Item("Amount"), ParameterDirection.Input)

                Try
                    objDatabase.ExecuteSP(objParameters)
                Catch ex As Exception

                End Try

                objDatabase = Nothing

            Next

        End Sub

        Public Function loadTRC() As Boolean

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_LoadItemTC"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection
            AddParameter("@Id", DbType.Int32, ID, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsData = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing
            Return True

        End Function

        Public Function Busca() As Boolean

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_SeekTransTC"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@FechaDesde", DbType.DateTime, FechaDesde, ParameterDirection.Input)
            AddParameter("@FechaHasta", DbType.DateTime, FechaHasta, ParameterDirection.Input)
            AddParameter("@Document", DbType.String, Document, ParameterDirection.Input)
            AddParameter("@Tipo", DbType.Int32, Tipo, ParameterDirection.Input)   '' 1 ultimos 10, 2 rango, 3 documento

            If objDatabase.ExecuteSP(objParameters) Then

                dsData = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing
            Return True

        End Function


        Public Function SaveTransfer() As Boolean

            FillRcT()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation

            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
            objDatabase.SPName = "sp_SaveTransferTC"
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@TreasuryAccountsID1", DbType.Int32, TreasuryAccountsID1, ParameterDirection.Input)
            AddParameter("@TreasuryAccountsID2", DbType.Int32, TreasuryAccountsID2, ParameterDirection.Input)
            AddParameter("@Document", DbType.String, Document, ParameterDirection.Input)     ' si va lleno agrupamos el valor 
            AddParameter("@TRM", DbType.Double, Trm, ParameterDirection.Input)
            AddParameter("@Fecha", DbType.DateTime, FechaDesde, ParameterDirection.Input)
            AddParameter("@AgyBranch", DbType.Int32, AgyBranch, ParameterDirection.Input)
            AddParameter("@Observation", DbType.String, Observation, ParameterDirection.Input)
            AddParameter("@USERt", DbType.String, Usuario, ParameterDirection.Input)

            If objDatabase.ExecuteSP(objParameters) Then

                dsData = objDatabase.Dataset

            Else

                Throw New System.Exception(objDatabase.ErrorNumber.ToString +
                    " " + objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing
            Return True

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


End Namespace

