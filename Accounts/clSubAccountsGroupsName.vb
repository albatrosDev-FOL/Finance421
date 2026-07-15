Imports DB_Component_V2
'Autor:             Manuel Borroto
'Fecha Creacion:    08/03/2004
'Proposito:         Objeto de manejo de la tabla sub características de grupos de cuentas (puc)
'Modificado por:    Sandra Rincón
'Fecha Modificado:  12/04/2004
Public Class clSubAccountsGroupsName

#Region "Variables"
    Private mintID As Integer

    Private mintAccountGroupsNameID As Integer
    Private mstrAccountGroupsName As String

    Private mstrName As String
    '
    Private mUdlFileName As String
    Private objParameters As Collection
    Private objAuditoria As LogAuditoria.clsLog

#End Region

#Region "Properties"

    Public Property ID() As Integer
        Get
            Return mintID
        End Get
        Set(ByVal value As Integer)
            mintID = value
        End Set
    End Property


    Public Property AccountGroupsNameID() As Integer
        Get
            Return mintAccountGroupsNameID
        End Get
        Set(ByVal value As Integer)
            mintAccountGroupsNameID = value
        End Set
    End Property

    Public Property AccountGroupsName() As String
        Get
            Return mstrAccountGroupsName
        End Get
        Set(ByVal Value As String)
            mstrAccountGroupsName = Value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return mstrName
        End Get
        Set(ByVal value As String)
            mstrName = value
        End Set
    End Property

    Public Property UdlFileName() As String
        Get
            Return mUdlFileName
        End Get
        Set(ByVal Value As String)
            mUdlFileName = Value
        End Set
    End Property

#End Region

#Region "Methods"

    Public Function Save(ByVal strUser As String) As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim objParameter As SqlClient.SqlParameter

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mUdlFileName
        objDatabase.SPName = "sp_SaveSubAccountGroupsName"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)
        AddParameter("@intAccountGroupsNameID", DbType.Int32, mintAccountGroupsNameID, ParameterDirection.Input)
        AddParameter("@strName", DbType.String, mstrName, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) = False Then
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False

        Else
            objAuditoria = New LogAuditoria.clsLog

            objParameter = objParameters.Item(objParameters.Count)

            If objParameter.Value = 1 Then
                objAuditoria.DocumentValue = Me.ID
                objAuditoria.TypeCode = 118
                objAuditoria.User = strUser

            Else
                objAuditoria.DocumentValue = Me.ID
                objAuditoria.TypeCode = 67
                objAuditoria.User = strUser

            End If

            objAuditoria.UdlFileName = Me.mUdlFileName
            objAuditoria.Save()
            objAuditoria = Nothing
            Return True
        End If

        objDatabase = Nothing

    End Function

    Public Function Delete(ByVal CreatorUser As String) As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mUdlFileName
        objDatabase.SPName = "sp_DeleteSubAccountGroupsName"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            objAuditoria = New LogAuditoria.clsLog
            objAuditoria.UdlFileName = System.Environment.SystemDirectory & "\DatabasesConnections\" & mUdlFileName
            objAuditoria.DocumentValue = mintID.ToString + mstrName
            objAuditoria.TypeCode = 68
            objAuditoria.User = CreatorUser
            objAuditoria.Save()
            Return True

        Else

            Throw New System.Exception("Error al eliminar el subgrupo de cuenta " _
                + objDatabase.ErrorNumber.ToString)
            Return False

        End If
        objDatabase = Nothing
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsAccount As DataSet
        Dim objRow As DataRow

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mUdlFileName
        objDatabase.SPName = "sp_LoadSubAccountGroupsName"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            dsAccount = objDatabase.Dataset

        Else

            Throw New System.Exception(objDatabase.ErrorNumber.ToString + _
                " " + objDatabase.ErrorDescription)

        End If


        If Not IsNothing(dsAccount) Then
            If dsAccount.Tables(0).Rows.Count <> 0 Then
                objRow = dsAccount.Tables(0).Rows.Item(0)

                Me.ID = objRow.Item("ID")
                Me.AccountGroupsNameID = objRow.Item("AccountGroupsNameID")
                Me.Name = objRow.Item("Name")
                Return True

            Else

                Throw New System.Exception("No existe ese SubGrupo de Cuenta en el sistema")
                Return False

            End If

        Else

            Return False

        End If

        objDatabase = Nothing

    End Function

    Public Function List() As DataSet
        Dim objDatabase As New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mUdlFileName
        objDatabase.SPName = "sp_ListSubAccountGroupsName"
        objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        objParameters = New Collection

        AddParameter("@intAccountGroupsNameId", DbType.Int32, mintAccountGroupsNameID, ParameterDirection.Input)

        If objDatabase.ExecuteSP(objParameters) Then

            Return objDatabase.Dataset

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
