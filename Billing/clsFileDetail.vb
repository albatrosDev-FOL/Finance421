' Static Model


Public Class clsFileDetail

    Private mintProductID As Integer
    Private mstrProductDescription As String
    Private mstrTMR As String
    Private mstrPaxFirstName As String
    Private mstrPaxLastName As String
    Private mstrPaxType As String
    Private mstr1AValidationValue As String
    Private mintId As Integer
    Private mIntDBErrorId As Integer
    Private mstrUdlFileName As String
    Private mstrDBError As String
    Private oParams As Collection

    Public Property Id() As Integer
        Get
            Return mintId
        End Get
        Set(ByVal Value As Integer)
            mintId = Value
        End Set
    End Property
    Public Property ProductID() As Integer
        Get
            Return mintProductID
        End Get
        Set(ByVal Value As Integer)
            mintProductID = Value
        End Set
    End Property
    Public Property ProductDescription() As String
        Get
            Return mstrProductDescription
        End Get
        Set(ByVal Value As String)
            mstrProductDescription = Value
        End Set
    End Property

    Public Property AmadeusValidationValue() As String
        Get
            Return mstr1AValidationValue
        End Get
        Set(ByVal Value As String)
            mstr1AValidationValue = Value
        End Set
    End Property
    Public Property TMR() As String
        Get
            Return mstrTMR
        End Get
        Set(ByVal Value As String)
            mstrTMR = Value
        End Set
    End Property
    Public Property PaxFirstName() As String
        Get
            Return mstrPaxFirstName
        End Get
        Set(ByVal Value As String)
            mstrPaxFirstName = Value
        End Set
    End Property
    Public Property PaxLastName() As String
        Get
            Return mstrPaxLastName
        End Get
        Set(ByVal Value As String)
            mstrPaxLastName = Value
        End Set
    End Property
    Public Property PaxType() As String
        Get
            Return mstrPaxType
        End Get
        Set(ByVal Value As String)
            mstrPaxType = Value
        End Set
    End Property

    Public Function LoadPayments() As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsPayments As DataSet
        oParams = New Collection
        AddOParameter("@FileDetailId", Me.Id, DbType.Int64)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_Load_PaymentsByFileDetailId"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(oParams) Then
            dsPayments = objDatabase.Dataset
            objDatabase = Nothing
            Return dsPayments
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

    Public Function UpdatePayments(ByVal dsPayments As DataSet, ByVal FileDetailId As Integer, ByVal CreatorUser As String) As Boolean
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim oLog As LogAuditoria.clsLog
        Const PAYMENTMODIFIED As Int16 = 154

        odb.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        If odb.OpenCx_Tx() Then
            odb.BeginTrans()
            Try
                'Step 1
                oParams = New Collection
                AddTxParameterSptx("@FILEDETAILID", SqlDbType.Int, FileDetailId, 4, ParameterDirection.Input)
                odb.SPName = "sp_del_paymentModified"
                odb.ExecuteSP_Tx(oParams, False)

                'Step 2
                odb.InsertParameters = CreateUpdatePaymentParams()
                odb.InsertSpName_Tx = "SP_INS_UPD_PAYMENTMODIFIED"
                odb.UpdateDs(dsPayments.Tables(0), False)
                'Step 3
                oLog = New LogAuditoria.clsLog
                oLog.UdlFileName = mstrUdlFileName
                oLog.DocumentValue = FileDetailId
                oLog.TypeCode = PAYMENTMODIFIED
                oLog.User = CreatorUser
                oLog.Save()

                odb.CommmitTrans()
            Catch ex As Exception
                odb.RollBackTrans()
                Return False

            Finally
                odb.CloseCx_Tx()
                odb = Nothing
            End Try
            Return True
        Else
            Return False
        End If

    End Function

    Private Function AddTxParameterSptx(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As Object, ByVal size As Integer, ByVal Direction As Data.ParameterDirection)
        Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
        oParam.Value = Value
        oParam.Direction = Direction
        oParams.Add(oParam)
    End Function

    Private Function CreateUpdatePaymentParams() As Collection
        oParams = New Collection
        AddTxParameter("@FileDetailId", SqlDbType.Int, 4, "FileDetailId")
        AddTxParameter("@PaymentMethodId", SqlDbType.Int, 4, "PaymentMethodId")
        AddTxParameter("@PaymentCardId", SqlDbType.Int, 4, "PaymentCardId")
        AddTxParameter("@Value", SqlDbType.Decimal, 15, "Value")
        AddTxParameter("@VoucherNumber", SqlDbType.VarChar, 50, "VoucherNumber")
        AddTxParameter("@Authorization", SqlDbType.VarChar, 50, "Authorization")
        Return oParams
    End Function

    Public Function LoadCorporateCustomerChanges() As DataSet
        Dim objDatabase As New DB_Component_V2.DataBaseCompV2.clsDbOperation
        Dim dsItems As DataSet
        oParams = New Collection
        AddOParameter("@FileDetailId", mintId, DbType.Int32)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName
        objDatabase.SPName = "sp_List_ChangeCorporateItems"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(oParams) Then
            dsItems = objDatabase.Dataset
            objDatabase = Nothing
            Return dsItems
        Else
            Me.DBError = objDatabase.ErrorDescription
            Me.DBErrorId = objDatabase.ErrorNumber
            Return Nothing
        End If
    End Function

#Region "DATABASE"

    Private Function AddOParameter(ByVal Name As String, ByVal Value As Object, ByVal Type As DbType)
        Dim oParam As New SqlClient.SqlParameter(Name, Value)
        oParam.DbType = Type
        oParams.Add(oParam)
    End Function

    Private Function AddTxParameter(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        oParams.Add(oParam)

    End Function
    Private Function AddTxParameterDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String, _
              ByVal Pres As Byte, ByVal Scale As Byte)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)
        oParam.Precision = Pres
        oParam.Scale = Scale
        oParams.Add(oParam)

    End Function

    Public Property DBError() As String
        Get
            Return mstrDBError
        End Get
        Set(ByVal Value As String)
            mstrDBError = Value

        End Set
    End Property

    Public Property DBErrorId() As Integer
        Get
            Return mIntDBErrorId
        End Get
        Set(ByVal Value As Integer)
            mIntDBErrorId = Value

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

End Class ' END CLASS DEFINITION clsFileDetail
