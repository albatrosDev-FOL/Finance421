Imports DB_Component_V2
Imports System.Data
Imports System.Data.SqlClient

Public Class clsImportC

#Region "Variables"

    Private dsRegistry As DataSet
    Private dsResultado As DataSet
    Private mstrArchivo As String
    Private drNewRow As DataRow
    Private gstrUsuario As String
    Private objDatabase As DataBaseCompV2.clsDbOperation
    Private oParams As Collection
    Private mudlFile As String
    Private objParameters As Collection
    Private blnSError As Boolean


#End Region

#Region "Propertys"

    Public Property SError() As Boolean
        Get
            Return blnSError
        End Get
        Set(ByVal Value As Boolean)
            blnSError = Value
        End Set
    End Property

    Public Property Resultado() As DataSet
        Get
            Return dsResultado
        End Get
        Set(ByVal Value As DataSet)
            dsResultado = Value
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

    Public Property Usuario() As String
        Get
            Return gstrUsuario
        End Get
        Set(ByVal Value As String)
            gstrUsuario = Value
        End Set
    End Property

    Public Property Archivo() As String
        Get
            Return mstrArchivo
        End Get
        Set(ByVal Value As String)
            mstrArchivo = Value
        End Set
    End Property

#End Region

#Region "Methods"

    Public Function LoadC() As Boolean

        Try

            CreateDSRegistry()
            LoadRegistry()
            DeleteUser()
            CargoRegistry()
            Procesa()

            Return True

        Catch ex As Exception

            Throw New System.Exception(ex.Message)
            Return False

        End Try

    End Function

    Private Function CreateDSRegistry()

        dsRegistry = New DataSet

        Dim tblArr As New DataTable("ImportConsilia")
        tblArr.Columns.Add("Usuario", System.Type.GetType("System.String"))
        tblArr.Columns.Add("CompanyID", System.Type.GetType("System.Int32"))
        tblArr.Columns.Add("AgencyBranchID", System.Type.GetType("System.Int32"))
        tblArr.Columns.Add("DocumentID", System.Type.GetType("System.Int32"))
        tblArr.Columns.Add("DocumentNumber", System.Type.GetType("System.String"))
        tblArr.Columns.Add("Date", System.Type.GetType("System.String"))
        tblArr.Columns.Add("AccountClass", System.Type.GetType("System.String"))
        tblArr.Columns.Add("AccountGroup", System.Type.GetType("System.String"))
        tblArr.Columns.Add("AccountGreater", System.Type.GetType("System.String"))
        tblArr.Columns.Add("SubAccount", System.Type.GetType("System.String"))
        tblArr.Columns.Add("AuxiliarAccount", System.Type.GetType("System.String"))
        tblArr.Columns.Add("ThirdPartyDocument", System.Type.GetType("System.String"))
        tblArr.Columns.Add("CenterCostID", System.Type.GetType("System.Int32"))
        tblArr.Columns.Add("MovementType", System.Type.GetType("System.String"))
        tblArr.Columns.Add("Value", System.Type.GetType("System.Decimal"))
        tblArr.Columns.Add("Base", System.Type.GetType("System.Decimal"))
        tblArr.Columns.Add("Detail", System.Type.GetType("System.String"))
        tblArr.Columns.Add("Closed", System.Type.GetType("System.Boolean"))
        tblArr.Columns.Add("TransactionID", System.Type.GetType("System.Int32"))

        dsRegistry.Tables.Add(tblArr)


    End Function

    Private Function LoadRegistry()

        Dim objStreamReader As System.IO.StreamReader
        Dim strFill As String

        'objStreamReader = New System.IO.StreamReader(Trim(Me.mstrArchivo), System.Text.Encoding.UTF7)
        objStreamReader = New System.IO.StreamReader(Trim(Me.mstrArchivo), System.Text.Encoding.UTF8)

        Do While objStreamReader.Peek() >= 0

            strFill = objStreamReader.ReadLine()
            If Len(strFill) > 0 Then

                drNewRow = dsRegistry.Tables("ImportConsilia").NewRow

                drNewRow("Usuario") = Me.Usuario
                drNewRow("CompanyID") = CType(Trim(strFill.Substring(0, 4)), Integer)
                drNewRow("AgencyBranchID") = CType(Trim(strFill.Substring(4, 4)), Integer)
                drNewRow("DocumentID") = CType(Trim(strFill.Substring(8, 4)), Integer)
                drNewRow("DocumentNumber") = strFill.Substring(12, 10)
                drNewRow("Date") = strFill.Substring(22, 10)
                drNewRow("AccountClass") = strFill.Substring(32, 1)
                drNewRow("AccountGroup") = strFill.Substring(33, 1)
                drNewRow("AccountGreater") = strFill.Substring(34, 2)
                drNewRow("SubAccount") = strFill.Substring(36, 2)
                drNewRow("AuxiliarAccount") = strFill.Substring(38, 44)
                drNewRow("ThirdPartyDocument") = strFill.Substring(82, 50)
                drNewRow("CenterCostID") = CType(Trim(strFill.Substring(132, 4)), Integer)
                drNewRow("MovementType") = strFill.Substring(136, 1)
                drNewRow("Value") = strFill.Substring(137, 19)
                drNewRow("Base") = strFill.Substring(156, 19)
                drNewRow("Detail") = strFill.Substring(175, 250)

                If strFill.Substring(425, 1) = "1" Then
                    drNewRow("Closed") = True
                Else
                    drNewRow("Closed") = False
                End If
                'drNewRow("Closed") = strFill.Substring(425, 1)


                drNewRow("TransactionID") = strFill.Substring(426, 4)

                dsRegistry.Tables("ImportConsilia").Rows.Add(drNewRow)

            End If  ' del linea > 0

        Loop

    End Function

    Private Function DeleteUser()

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

        objDatabase.SPName = "sp_DeleteUser"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection
        AddParameter("@strUsuario", DbType.String, Me.Usuario, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If


    End Function

    Private Function CargoRegistry()

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim daMovement As SqlClient.SqlDataAdapter
        Dim objCommInsert As New SqlClient.SqlCommand
        Dim param As SqlParameter
        Dim myTrans As SqlTransaction

        objDatabase.UDLFile = _
            System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

        Dim conString As String = objDatabase.ConnectionString()
        Dim con As New SqlConnection(conString)

        daMovement = New SqlClient.SqlDataAdapter

        ' INSERT
        objCommInsert.Connection = con
        objCommInsert.CommandType = CommandType.StoredProcedure
        objCommInsert.CommandText = "sp_InsertConsilia"

        daMovement.InsertCommand = objCommInsert

        daMovement.InsertCommand.Parameters.Add _
            ("@Usuario", System.Data.SqlDbType.VarChar, 50, "Usuario")
        daMovement.InsertCommand.Parameters.Add _
            ("@intCompanyID", System.Data.SqlDbType.Int, 4, "CompanyID")
        daMovement.InsertCommand.Parameters.Add _
            ("@intAgencyBranchID", System.Data.SqlDbType.Int, 4, "AgencyBranchID")
        daMovement.InsertCommand.Parameters.Add _
            ("@intDocumentID", System.Data.SqlDbType.Int, 4, "DocumentID")
        daMovement.InsertCommand.Parameters.Add _
            ("@strDocumentNumber", System.Data.SqlDbType.VarChar, 10, "DocumentNumber")
        daMovement.InsertCommand.Parameters.Add _
            ("@datDate", System.Data.SqlDbType.VarChar, 10, "Date")
        daMovement.InsertCommand.Parameters.Add _
            ("@strAccountClass", System.Data.SqlDbType.VarChar, 1, "AccountClass")
        daMovement.InsertCommand.Parameters.Add _
            ("@strAccountGroup", System.Data.SqlDbType.VarChar, 1, "AccountGroup")
        daMovement.InsertCommand.Parameters.Add _
            ("@strAccountGreater", System.Data.SqlDbType.VarChar, 2, "AccountGreater")
        daMovement.InsertCommand.Parameters.Add _
            ("@strSubAccount", System.Data.SqlDbType.VarChar, 2, "SubAccount")
        daMovement.InsertCommand.Parameters.Add _
            ("@strAuxiliarAccount", System.Data.SqlDbType.VarChar, 44, "AuxiliarAccount")
        daMovement.InsertCommand.Parameters.Add _
            ("@strThirdPartyDocument", System.Data.SqlDbType.VarChar, 50, "ThirdPartyDocument")
        daMovement.InsertCommand.Parameters.Add _
           ("@intCenterCostID", System.Data.SqlDbType.Int, 4, "CenterCostID")
        daMovement.InsertCommand.Parameters.Add _
           ("@strMovementType", System.Data.SqlDbType.VarChar, 1, "MovementType")

        '
        param = New SqlParameter("@decValue", System.Data.SqlDbType.Decimal, 9, "Value")
        param.Precision = 18
        param.Scale = 2
        daMovement.InsertCommand.Parameters.Add(param)
        '
        param = New SqlParameter("@decBase", System.Data.SqlDbType.Decimal, 9, "Base")
        param.Precision = 18
        param.Scale = 2
        daMovement.InsertCommand.Parameters.Add(param)
        '
        daMovement.InsertCommand.Parameters.Add _
            ("@strDetail", System.Data.SqlDbType.VarChar, 250, "Detail")
        daMovement.InsertCommand.Parameters.Add _
            ("@blnClosed", System.Data.SqlDbType.Bit, 1, "Closed")
        daMovement.InsertCommand.Parameters.Add _
            ("@intTransactionID", System.Data.SqlDbType.Int, 4, "TransactionID")

        con.Open()
        myTrans = con.BeginTransaction()

        daMovement.InsertCommand.Transaction = myTrans

        Try

            daMovement.Update(dsRegistry, "ImportConsilia")
            myTrans.Commit()
            Return True

        Catch ex As Exception

            myTrans.Rollback()
            MsgBox(ex.Message)
            Return False

        Finally

            con.Close()

        End Try

        daMovement = Nothing
        objDatabase = Nothing


    End Function

    Private Function Procesa()

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile

        Dim conString As String = objDatabase.ConnectionString()

        objDatabase.SPName = "sp_ProcImport"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@strUsuario", DbType.String, Me.Usuario, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Me.dsResultado = objDatabase.Dataset

            If Me.dsResultado.Tables(0).Columns(0).ColumnName = "CompanyID" Then
                Me.blnSError = False
            Else
                Me.blnSError = True
            End If

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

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
