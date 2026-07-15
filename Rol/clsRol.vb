Imports DB_Component_V2
Imports System.Data
Imports System.Data.SqlClient



Public Class clsRol

#Region "Variables"

    'jerarquias
    Private intMenu As Integer
    Private intSubMenu As Integer
    Private intItem As Integer
    ' variables de roles
    Private intCodeRole As Integer
    Private strName As String
    Private strDescription As String
    Private dsRolOp As Rol.dsRolOpcion
    Private intNewReg As Integer
    ' variables de componentes
    Private objParameters As Collection
    Private mudlFile As String
    Private mudlFileBacckOffice As String

#End Region

#Region "Propertys"

    Public Property NewReg() As Integer
        Get
            Return intNewReg
        End Get
        Set(ByVal Value As Integer)
            intNewReg = Value
        End Set
    End Property

    Public Property RolOp() As Rol.dsRolOpcion
        Get
            Return dsRolOp
        End Get
        Set(ByVal Value As Rol.dsRolOpcion)
            dsRolOp = Value
        End Set
    End Property

    Public Property Description() As String
        Get
            Return strDescription
        End Get
        Set(ByVal Value As String)
            strDescription = Value
        End Set
    End Property


    Public Property Name() As String
        Get
            Return strName
        End Get
        Set(ByVal Value As String)
            strName = Value
        End Set
    End Property


    Public Property CodeRole() As Integer
        Get
            Return intCodeRole
        End Get
        Set(ByVal Value As Integer)
            intCodeRole = Value
        End Set
    End Property

    Public Property Menu() As Integer
        Get
            Return intMenu
        End Get
        Set(ByVal Value As Integer)
            intMenu = Value
        End Set
    End Property

    Public Property SubMenu() As Integer
        Get
            Return intSubMenu
        End Get
        Set(ByVal Value As Integer)
            intSubMenu = Value
        End Set
    End Property

    Public Property Item() As Integer
        Get
            Return intItem
        End Get
        Set(ByVal Value As Integer)
            intItem = Value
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

    Public Property udlFileBackOffice() As String
        Get
            Return mudlFileBacckOffice
        End Get
        Set(ByVal Value1 As String)
            mudlFileBacckOffice = Value1
        End Set
    End Property

#End Region

#Region "Methods"

    Public Function ListMenu() As DataSet

        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_ListMenu"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        objParameters = New Collection
        AddParameter("@intCodeRole", DbType.Int32, intCodeRole, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Return objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing


    End Function

    Public Function ListSubMenu() As DataSet

        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_ListSubMenu"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        objParameters = New Collection
        AddParameter("@intMenu", DbType.Int32, intMenu, ParameterDirection.Input)
        AddParameter("@intCodeRole", DbType.Int32, intCodeRole, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Return objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing

    End Function

    Public Function ListItem() As DataSet

        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_ListItem"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        objParameters = New Collection
        AddParameter("@intSubMenu", DbType.Int32, intSubMenu, ParameterDirection.Input)
        AddParameter("@intCodeRole", DbType.Int32, intCodeRole, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Return objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing

    End Function

    Public Function ListSubItem() As DataSet

        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_ListSubItem"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        objParameters = New Collection
        AddParameter("@intItem", DbType.Int32, intItem, ParameterDirection.Input)
        AddParameter("@intCodeRole", DbType.Int32, intCodeRole, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Return objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing

    End Function

    Public Function ListRol() As DataSet

        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_ListRol"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If objDatabase.ExecuteSP(objParameters) Then

            Return objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing

    End Function

    Public Function Save(ByVal strUsuario As String) As Boolean

        Dim objAuditoria As LogAuditoria.clsLog

        ' extraemos el conectionstring del componente 
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = _
            System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        Dim conString As String = objDatabase.ConnectionString()
        objDatabase = Nothing

        Dim myTrans As SqlTransaction
        Dim con As New SqlConnection(conString)

        ' roles
        Dim cmdRol As SqlCommand = _
            New SqlCommand("sp_Aut_Role", con)

        cmdRol.CommandType = CommandType.StoredProcedure

        Dim rolParam As SqlParameter
        rolParam = New SqlParameter("@intCodeRole", DbType.Int32)
        rolParam.Direction = ParameterDirection.InputOutput
        rolParam.Value = Me.intCodeRole
        cmdRol.Parameters.Add(rolParam)

        Dim rolParamName As SqlParameter
        rolParamName = New SqlParameter("@strName", DbType.String)
        rolParamName.Direction = ParameterDirection.Input
        rolParamName.Value = Me.strName
        cmdRol.Parameters.Add(rolParamName)

        Dim rolParamDes As SqlParameter
        rolParamDes = New SqlParameter("@strDescription", DbType.String)
        rolParamDes.Direction = ParameterDirection.Input
        rolParamDes.Value = Me.strDescription
        cmdRol.Parameters.Add(rolParamDes)

        Dim rolParamApp As SqlParameter
        rolParamApp = New SqlParameter("@intCodeApp", DbType.Int32)
        rolParamApp.Direction = ParameterDirection.Input
        rolParamApp.Value = 1
        cmdRol.Parameters.Add(rolParamApp)

        ' delete de las opciones
        Dim cmdDelOpcion As SqlCommand = _
            New SqlCommand("sp_DelOptionMPermission", con)
        cmdDelOpcion.CommandType = CommandType.StoredProcedure

        Dim delParam As SqlParameter
        delParam = New SqlParameter("@intCodeRole", DbType.Int32)
        delParam.Direction = ParameterDirection.Input

        'Rol Opciones
        Dim daRolOpcion As SqlClient.SqlDataAdapter
        Dim objCommInsert As New SqlClient.SqlCommand

        daRolOpcion = New SqlClient.SqlDataAdapter

        ' insert roles opciones
        objCommInsert.Connection = con
        objCommInsert.CommandType = CommandType.StoredProcedure
        objCommInsert.CommandText = "sp_InsOptionMPermission"
        daRolOpcion.InsertCommand = objCommInsert

        daRolOpcion.InsertCommand.Parameters.Add _
            ("@intCodeRole", System.Data.SqlDbType.Int, 4, "CodeRole")
        daRolOpcion.InsertCommand.Parameters.Add _
            ("@intCodeOpM", System.Data.SqlDbType.Int, 4, "CodeOpM")

        'transaccion
        con.Open()
        myTrans = con.BeginTransaction()

        cmdRol.Transaction = myTrans
        cmdDelOpcion.Transaction = myTrans
        daRolOpcion.InsertCommand.Transaction = myTrans


        Try

            cmdRol.ExecuteNonQuery()

            'en el caso de rol nuevo actualiza el código de rol
            If Me.intCodeRole = 0 Then

                Dim row As DataRow
                For Each row In dsRolOp.Tables(0).Rows
                    row.BeginEdit()
                    row.Item("CodeRole") = rolParam.Value()
                    row.EndEdit()
                Next

            End If

            '  delete de todas las opciones (solo para modificacion)
            delParam.Value = rolParam.Value()
            cmdDelOpcion.Parameters.Add(delParam)
            cmdDelOpcion.ExecuteNonQuery()

            daRolOpcion.Update(dsRolOp, "Aut_OptionMPermission_Role")
            Me.intNewReg = rolParam.Value()

            myTrans.Commit()

            objAuditoria = New LogAuditoria.clsLog

            If Me.intCodeRole = 0 Then
                objAuditoria.DocumentValue = Me.strName
                objAuditoria.TypeCode = 203
                objAuditoria.User = strUsuario
            Else
                objAuditoria.DocumentValue = Me.strName
                objAuditoria.TypeCode = 205
                objAuditoria.User = strUsuario
            End If



            objAuditoria.UdlFileName = mudlFileBacckOffice
            objAuditoria.Save()

            objAuditoria = Nothing

            Return True

        Catch ex As Exception

            myTrans.Rollback()
            MsgBox(ex.Message)
            Return False

        Finally

            con.Close()

        End Try

        daRolOpcion = Nothing

    End Function

    Public Function DeleteRol(ByVal strUsuario As String) As Boolean

        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mudlFile
        objDatabase.SPName = "sp_DelAut_Role"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        objParameters = New Collection
        AddParameter("@intCodeRole", DbType.Int32, intCodeRole, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            objAuditoria = New LogAuditoria.clsLog

            objAuditoria.DocumentValue = Me.Name
            objAuditoria.TypeCode = 202
            objAuditoria.User = strUsuario

            objAuditoria.UdlFileName = mudlFileBacckOffice
            objAuditoria.Save()

            objAuditoria = Nothing

            Return True

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If

        objDatabase = Nothing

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
