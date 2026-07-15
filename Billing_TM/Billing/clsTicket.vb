Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Billing_IO
    Public Class clsTicket
        Private mStrSerie As String
        Private mstrNumber As String
        Private mIntSupplierId As Integer
        Private mIntUseSupplierId As Integer
        Private mDatUseDate As Date
        Private mIntStateId As Integer
        Private mstrUDLFileName As String
        Private oParams As Collection
        Private mblnNational As Boolean
        Private mIntTravelAgencyBranchID As Integer
        Private mblnVoucher As Boolean
        Public Enum enState
            Facturado = 1
            PorFacturar
            Anulado
            Reembolsado
            EnProceso
        End Enum
        Dim intId As Integer
        Public Function ChangeState(ByVal NewState As enState) As Boolean
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUDLFileName
            odb.SPName = "SP_UPD_STOCK"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            oParams = New Collection

            AddParameter("@SUPPLIERID", Me.SupplierId, DbType.Int64)
            AddParameter("@SERIE", Me.Serie, DbType.String)
            AddParameter("@NUMBER", Me.Number, DbType.String)
            AddParameter("@PRODUCTSTATEID", Me.StateId, DbType.Int64)
            AddParameter("@TRAVELAGENCYID", Me.National, DbType.Boolean)
            AddParameter("@travelagencybranch", Me.TravelAgencyBranchID, DbType.Int64)

            If odb.ExecuteSP(oParams) Then
                Return True
            Else
                Return False
            End If


        End Function
        Public Property Id() As Integer
            Get
                Return intId
            End Get
            Set(ByVal Value As Integer)
                intId = Value
            End Set
        End Property
        Public Property National() As Boolean
            Get
                Return mblnNational
            End Get
            Set(ByVal Value As Boolean)
                mblnNational = Value
            End Set
        End Property
        Public Property Serie() As String
            Get
                Return mStrSerie
            End Get
            Set(ByVal Value As String)
                mStrSerie = Value
            End Set
        End Property
        Public Property Number() As String
            Get
                Return mstrNumber
            End Get
            Set(ByVal Value As String)
                mstrNumber = Value
            End Set
        End Property
        Public Property SupplierId() As Integer
            Get
                Return mIntSupplierId
            End Get
            Set(ByVal Value As Integer)
                mIntSupplierId = Value
            End Set
        End Property
        Public Property UseSupplierId() As Integer
            Get
                Return mIntUseSupplierId
            End Get
            Set(ByVal Value As Integer)
                mIntUseSupplierId = Value
            End Set
        End Property
        Public Property UseDate() As Date
            Get
                Return mDatUseDate
            End Get
            Set(ByVal Value As Date)
                mDatUseDate = Value

            End Set
        End Property
        Public Property StateId() As Integer
            Get
                Return mIntStateId
            End Get
            Set(ByVal Value As Integer)
                mIntStateId = Value
            End Set
        End Property
        Public Property UDLFileName() As String
            Get
                Return mstrUDLFileName
            End Get
            Set(ByVal Value As String)
                mstrUDLFileName = Value
            End Set
        End Property
        Public Property TravelAgencyBranchID() As Integer
            Get
                Return mIntTravelAgencyBranchID
            End Get
            Set(ByVal Value As Integer)
                mIntTravelAgencyBranchID = Value
            End Set
        End Property

        Public Property Voucher() As Boolean
            Get
                Return mblnVoucher
            End Get
            Set(ByVal Value As Boolean)
                mblnVoucher = Value
            End Set
        End Property
        Public Function VerifyVoucher() As Byte
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUDLFileName
            odb.SPName = "sp_VaucherUtilizado"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            oParams = New Collection

            AddParameter("@SERIE", Me.Serie, DbType.String)
            AddParameter("@NUMBER", Me.Number, DbType.String)
            AddParameterDir("@EXIST", 0, DbType.Int16, ParameterDirection.InputOutput)

            If odb.ExecuteSP(oParams) Then
                If oParams.Item(3).VALUE > 0 Then
                    Return 1
                End If
            Else
                Return False
            End If
        End Function
        Public Function conControlVaucherStock() As Integer
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUDLFileName
            odb.SPName = "sp_ControlVaucherStock"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            oParams = New Collection

            AddParameter("@SUPPLIERID", Me.SupplierId, DbType.Int64)
            AddParameterDir("@STATE", 0, DbType.Int16, ParameterDirection.InputOutput)

            If odb.ExecuteSP(oParams) Then
                Return oParams.Item(2).VALUE
            Else
                Return False
            End If
        End Function
        Public Sub VoucherporFacturar()
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUDLFileName
            odb.SPName = "sp_Voucherporfacturar"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            oParams = New Collection

            AddParameter("@SUPPLIERID", Me.SupplierId, DbType.Int64)
            'AddParameterDir("@STATE", 0, DbType.Int16, ParameterDirection.InputOutput)

            If odb.ExecuteSP(oParams) Then
                MsgBox("Proceso cancelado")
                'Return oParams.Item(2).VALUE
            Else
                MsgBox("Error proceso cancelación")
                '    Return False
            End If
        End Sub
        Public Function ExistInStock() As Boolean

            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUDLFileName
            odb.SPName = "SP_LOAD_EXIST_TKTINSTOCK"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            oParams = New Collection
            AddParameter("@SUPPLIERID", Me.SupplierId, DbType.Int64)
            AddParameter("@SERIE", Me.Serie, DbType.String)
            AddParameter("@NUMBER", Me.Number, DbType.String)
            AddParameter("@STATE", Me.StateId, DbType.Int64)
            AddParameter("@NATIONAL", Me.National, DbType.Boolean)
            AddParameterDir("@EXIST", 0, DbType.Boolean, ParameterDirection.InputOutput)
            AddParameter("@travelagencybranch", Me.TravelAgencyBranchID, DbType.Int64)

            If Voucher Then
                AddParameter("@VOUCHER", 1, DbType.Boolean)
            End If

            If odb.ExecuteSP(oParams) Then
                Return oParams.Item(6).VALUE
            Else
                Return False
            End If
        End Function
        Public Function ListFromSerie() As DataSet
            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim ds As DataSet
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUDLFileName
            odb.SPName = "SP_LOAD_TICKETSFROMSTOCK"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            oParams = New Collection

            AddParameter("@SERIE", Me.Serie, DbType.String)
            AddParameter("@travelagencybranch", Me.TravelAgencyBranchID, DbType.Int64)
            AddParameter("@sUPPLIERiD", Me.SupplierId, DbType.Int64)
            AddParameter("@National", Me.National, DbType.Boolean)
            AddParameter("@VOUCHER", Me.Voucher, DbType.Boolean)

            If odb.ExecuteSP(oParams) Then
                ds = odb.Dataset
                odb = Nothing
                Return ds
            Else
                Return Nothing
            End If
        End Function
        Public Function ReleaseTicket() As Boolean

            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUDLFileName
            odb.SPName = "sp_release_Ticket"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            oParams = New Collection

            AddParameter("@ID", Me.Id, DbType.Int64)


            If odb.ExecuteSP(oParams) Then
                Return True
            Else
                Return False
            End If
        End Function
        Public Function LockTicket(ByVal SecondState As Integer) As Boolean

            Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
            Dim TICKETID As Integer
            Dim PORFACTURAR As Int16 = 2
            odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & mstrUDLFileName
            odb.SPName = "SP_LOCK_TICKET"
            odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
            oParams = New Collection

            AddParameter("@SUPPLIERID", Me.SupplierId, DbType.Int64)
            AddParameter("@SERIE", Me.Serie, DbType.String)
            AddParameter("@NUMBER", Me.Number, DbType.String)
            AddParameter("@STATE", PORFACTURAR, DbType.Int64)
            AddParameter("@SECONDSTATE", SecondState, DbType.Int64)
            If National Then
                AddParameter("@NATIONAL", 1, DbType.Boolean)
            Else
                AddParameter("@NATIONAL", 0, DbType.Boolean)
            End If
            AddParameterDir("@EXIST", 0, DbType.Int64, ParameterDirection.InputOutput)
            AddParameter("@travelagencybranch", Me.TravelAgencyBranchID, DbType.Int64)

            If Voucher Then
                AddParameter("@VOUCHER", 1, DbType.Boolean)
            Else
                AddParameter("@VOUCHER", 0, DbType.Boolean)
            End If
            AddParameterDir("@TICKETID", 0, DbType.Int64, ParameterDirection.InputOutput)

            If odb.ExecuteSP(oParams) Then
                Me.Id = oParams.Item(10).VALUE
                Return oParams.Item(7).VALUE
            Else
                Return False
            End If

        End Function

        Private Overloads Function AddParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParams.Add(oParam)
        End Function

        Private Overloads Function AddParameterDir(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType, ByVal Direction As Data.ParameterDirection)
            Dim oParam As New SqlClient.SqlParameter(Name, Value)
            oParam.DbType = Type
            oParam.Direction = Direction
            oParams.Add(oParam)

        End Function

    End Class
End Namespace

