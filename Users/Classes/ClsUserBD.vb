Imports DB_Component_V2
Imports System.Data
Imports System.Data.SqlClient

'Autor:             Daniel Torres De Janòn
'Fecha Creacion:    16/12/2005
'Proposito:         Sirve para guardar el usuario el password de la base de datos para los reportes
'Modificado por:    
'Fecha Modificado:  
'Proposito:         

Public Class ClsUserBD

#Region "Variables"
  Private objDatabase As DataBaseCompV2.clsDbOperation
  Private oParams As Collection
  Private objParameters As Collection
  Private mUdlFileBackOffice As String
  Private objAuditoria As LogAuditoria.clsLog
  Private mstrUserBD As String
    Private mstrPasswordBD As String
    Private bNoLog As Boolean = True
#End Region

#Region "Properties"

    Public Property NoLog() As Boolean
        Get
            Return bNoLog
        End Get
        Set(ByVal Value As Boolean)
            bNoLog = Value
        End Set
    End Property

    Public Property UdlFileBackOffice() As String
        Get
            Return mUdlFileBackOffice
        End Get
        Set(ByVal Value As String)
            mUdlFileBackOffice = Value
        End Set
    End Property

    Public Property UserBD() As String
        Get
            Return mstrUserBD
        End Get
        Set(ByVal Value As String)
            mstrUserBD = Value
        End Set
    End Property

    Public Property PasswordBD() As String
        Get
            Return mstrPasswordBD
        End Get
        Set(ByVal Value As String)
            mstrPasswordBD = Value
        End Set
    End Property

#End Region

#Region "Metodos"
    Public Function Load() As Boolean
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileBackOffice
        odb.SPName = "sp_LoadUserBD"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        If odb.ExecuteSP() Then
            If Not IsNothing(odb.Dataset) Then
                If odb.Dataset.Tables.Count > 0 Then
                    If odb.Dataset.Tables(0).Rows.Count > 0 Then
                        If Not IsDBNull(odb.Dataset.Tables(0).Rows(0).Item(0)) Then
                            Me.UserBD = odb.Dataset.Tables(0).Rows(0).Item(0)
                        Else
                            Me.UserBD = ""
                        End If

                        If Not IsDBNull(odb.Dataset.Tables(0).Rows(0).Item(1)) Then
                            Me.PasswordBD = odb.Dataset.Tables(0).Rows(0).Item(1)
                        Else
                            Me.PasswordBD = ""
                        End If
                    Else
                        Me.UserBD = ""
                        Me.PasswordBD = ""
                    End If
                Else
                    Me.UserBD = ""
                    Me.PasswordBD = ""
                End If
            Else
                Me.UserBD = ""
                Me.PasswordBD = ""
            End If
            Return True
        Else
            Return False
        End If
    End Function

    Public Function Save(ByVal strUsuario As String) As Boolean
        Dim odb As New DB_Component_V2.DataBaseCompV2.clsDbOperation

        odb.UDLFile = System.Environment.SystemDirectory & "/databasesconnections/" & Me.UdlFileBackOffice
        odb.SPName = "sp_SaveUserBD"
        odb.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset

        objParameters = New Collection

        AddParameter("@strUserBD", DbType.String, Me.UserBD, ParameterDirection.Input)
        AddParameter("@strPasswordDB", DbType.String, Me.PasswordBD, ParameterDirection.Input)

        If odb.ExecuteSP(objParameters) And Me.bNoLog = False Then
            objAuditoria = New LogAuditoria.clsLog
            objAuditoria.UdlFileName = Me.UdlFileBackOffice
            objAuditoria.DocumentValue = Me.UserBD
            objAuditoria.TypeCode = 6
            objAuditoria.User = strUsuario
            objAuditoria.Save()
            Return True
        Else
            Return False
        End If
    End Function

    Private Function AddParameter(ByVal Name As String, _
                                  ByVal Type As DbType, _
                                  ByVal Value As String, _
                                  ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        objParameters.Add(oParam)
    End Function

#End Region

End Class
