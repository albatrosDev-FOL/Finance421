Imports DB_Component_V2
Imports CRYPTO = System.Security.Cryptography
Imports System.Text
Imports LogAuditoria

Public Class clsUser
    'Implements IDbInteract
    'Autor:             Ing. OSCAR JAVIER HERNANDEZ
    'Fecha Creacion:    28/01/2004
    'Empresa:           Amadeus Colombia
    'Proposito:         Realiza autenticacion contra base de datos y carga propiedades de usuario 
    'Modificado por:    
    'Fecha Modificado:
    Private mstrFName As String
    Private mstrLName As String
    Private mstrPassword As String
    Private mstrLogin As String
    Private mstrIdNumber As String
    Private mIntIdtype As String
    Private mstrUDLFile As String
    Private oParam As SqlClient.SqlParameter
    Private oParams As Collection
    Private mOMenuPermission As Collection
    Private mstrEncrypPassword As String
    Private mintUserCode As Integer
    Private mEnIdTypes As enIdType
    Private mStrDbError As String
    Private mIntTABCode As Integer
    Private mIntSecurityQ As Integer
    Private mstrAppUDL As String
    Const StrRSAXMLObject As String = "<RSAKeyValue><Modulus>o+uY4r38JqbVl+zN0BSKriB9vVwjDQgrqmxUXHtzTyKguQ5t6N6g4UTcL7kmlDpgFUx+Q02aIvh0KX0ygLnkqnX" &
                                      "+R4/2VW4NRRq8lWYGvEgQG/ea4UVXnRm79f7fxSRAj5cDTHGg/6cr0V+UdB2nQpqV6RUIZn44CGMCR8XUwAU=</Modulus><Exponent>AQAB</Exponent>" &
                                      "<P>11s1be/M1qlVIicfnOJPFc6SjOsXxoCfqY18JNt/ufhLIkNpPwrSdJesVzBouhBoumYFlp/a4B2tx5lUz+YzjQ==</P><Q>wttLVGb7p0H2+21OncdchBZQEwSmdsM4GngRmZm1ws" &
                                      "+XyvnixmFAdwbF5i4uSzcPStk0dbCBPHvuzrT7nAEkWQ==</Q><DP>VO49lgu6ZvYFAyEW0JJXyivblAOrLrfPP9jymr6OEtOfHfYj7Z7g/OZMK16GDssl4k0V6x9D/Jr3y/3mes84iQ==</DP>" &
                                      "<DQ>fOiMendlnEtJ4tSoD7ZLlRSkkfxqJTlxTm5ngdopzM68VE4pU9flticuVyaFYIvUDrv7x/G0dqxPYkxb+h41SQ==</DQ><InverseQ>UfivmSC3Uk233wzA/SDIVZcqVVSQxFpK3QWB+djSWvGrf80y/3UjJiZtDMfgusBIn1cKOjvQ9i9t9/hEXHzNHw==</InverseQ><D>Acado2c3ghuwmLLCEA0I65YChrim0I9UGcaOq2nS9/qCDz8uxaUTzRz33bR9zIFNZS2s+IGwt8xFReXLVEWvSn0HDwpPPjGjzJTBiJsZqQKaCUb/3aNKw4qILVz1SpUf4477TCnf8OifQXaXasvGzeUMSV0o0UP5eWWAVZ+tyME=</D></RSAKeyValue>"
#Region "PROPERTIES"
    Public Property AutUDLFileName() As String
        Get
            Return mstrUDLFile
        End Get
        Set(ByVal Value As String)
            mstrUDLFile = Value
        End Set
    End Property
    Public Property AppUDLFileName() As String
        Get
            Return mstrAppUDL
        End Get
        Set(ByVal Value As String)
            mstrAppUDL = Value
        End Set
    End Property
    Public Property DBError() As String
        Get
            Return mStrDbError
        End Get
        Set(ByVal Value As String)
            mStrDbError = Value
        End Set
    End Property
    Public Structure stPermission
        Public Value As Boolean
        Public Name As String
        Public Code As Integer
        Public MAlias As String
    End Structure
    Public Enum enIdType
        CedulaCiudadania = 1
        TI
        Pasaporte
        CExtranjeria
    End Enum
    Public Property IdType() As enIdType
        Get
            Return mEnIdTypes
        End Get
        Set(ByVal Value As enIdType)
            mEnIdTypes = enIdType.CedulaCiudadania
        End Set
    End Property
    Public Property UserCode() As Integer
        Get
            Return mintUserCode
        End Get
        Set(ByVal Value As Integer)
            mintUserCode = Value
        End Set
    End Property
    Public Property FirstName() As String
        Get
            Return mstrFName
        End Get
        Set(ByVal Value As String)
            mstrFName = Value
        End Set
    End Property
    Property LastName() As String
        Get
            Return mstrLName
        End Get
        Set(ByVal Value As String)
            mstrLName = Value
        End Set
    End Property
    Property Password() As String
        Get
            Return mstrPassword
        End Get
        Set(ByVal Value As String)
            mstrPassword = Value
            'mstrEncrypPassword = EncrypPwd(Value)
        End Set
    End Property
    Property Login() As String
        Get
            Return mstrLogin
        End Get
        Set(ByVal Value As String)
            mstrLogin = Value
        End Set
    End Property
    Public Property IdentificationNumber() As String
        Get
            Return mstrIdNumber
        End Get
        Set(ByVal Value As String)
            mstrIdNumber = Value
        End Set
    End Property
    Public Property TravelAgencyBranchCode() As Integer
        Get
            Return mIntTABCode
        End Get
        Set(ByVal Value As Integer)
            mIntTABCode = Value
        End Set
    End Property

    Property SecurityQ() As Integer
        Get
            Return mIntSecurityQ
        End Get
        Set(ByVal Value As Integer)
            mIntSecurityQ = Value
        End Set
    End Property

#End Region
#Region "METHODS"
    Public Function Logon(ByVal strAppName As String, ByRef result As Integer) As Boolean
        'Result 0:Usuario no encontrado
        'Result 1:Clave errada
        'Result 2:Usuario ok 
        'Result 3:Requiere cambio de Password
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsUser As Data.DataSet
        Dim oRow As DataRow
        Dim srtEncPwd As String
        Dim OMItem As stPermission
        Dim oAudit As clsLog
        Dim Locked As Boolean
        mOMenuPermission = New Collection

        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFile
        oParams = New Collection
        AddParameter("@LOGIN", DbType.String, mstrLogin, ParameterDirection.Input)

        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        oDatabase.SPName = "SP_VALIDATE_USER"
        If oDatabase.ExecuteSP(oParams) Then
            dsUser = oDatabase.Dataset
            If Not IsNothing(dsUser) And dsUser.Tables.Count <> 0 Then
                If dsUser.Tables(0).Rows.Count = 0 Then
                    result = 0
                    Return False
                Else
                    srtEncPwd = dsUser.Tables(0).Rows.Item(0).Item("PASSWORD").ToString()
                    Locked = dsUser.Tables(0).Rows.Item(0).Item("IsLocked")
                    Dim Encripta As New Integra_Base.Integra_Base.Encriptar
                    If Locked = True Then
                        result = 4
                        Return False
                    Else
                        If Me.Password = srtEncPwd Then 'USUARIO Y PWD OK
                            LoadUserProperties(dsUser.Tables(0).Rows.Item(0))
                            'Inserto Transaccion en el log
                            oAudit = New LogAuditoria.clsLog
                            oAudit.UdlFileName = mstrAppUDL
                            oAudit.DocumentValue = IdentificationNumber
                            oAudit.TypeCode = 6 'Id de transaccion Ingreso Usuario
                            oAudit.User = Login
                            oAudit.Save()
                            InsertUserState(UserCode, strAppName)
                            If dsUser.Tables(0).Rows.Item(0).Item("IsFirstTime").ToString() = True Then
                                result = 3
                            Else
                                result = 2
                            End If

                            Return True
                        End If
                        result = 1
                        Return False
                    End If
                End If
            End If
        Else
            mStrDbError = oDatabase.ErrorDescription
        End If
    End Function

    Public Function ValidateUser() As DataSet
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsUser As Data.DataSet
        mOMenuPermission = New Collection

        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFile
        oParams = New Collection
        AddParameter("@LOGIN", DbType.String, mstrLogin, ParameterDirection.Input)
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        oDatabase.SPName = "SP_VALIDATE_USER"
        If oDatabase.ExecuteSP(oParams) Then
            dsUser = oDatabase.Dataset
            Return dsUser
        End If
    End Function

    Public Function ValidatePassMethod() As Integer
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsUser As Data.DataSet
        mOMenuPermission = New Collection

        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFile
        oParams = New Collection
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        oDatabase.SPName = "ValidatePassMethod"
        If oDatabase.ExecuteSP() Then
            dsUser = oDatabase.Dataset
            If Not IsNothing(dsUser) And dsUser.Tables.Count <> 0 Then
                If dsUser.Tables(0).Rows.Count = 0 Then
                    Return 0
                Else
                    Return 1
                End If
            Else
                Return 0
            End If

        End If
    End Function
    Public Function ListSecurityQuestions() As String
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        Dim dsUser As Data.DataSet
        mOMenuPermission = New Collection

        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFile
        oParams = New Collection
        AddParameter("@Id", DbType.Int16, mIntSecurityQ, ParameterDirection.Input)
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        oDatabase.SPName = "SP_ListSecurityQuestions"
        If oDatabase.ExecuteSP(oParams) Then
            dsUser = oDatabase.Dataset
            If Not IsNothing(dsUser) And dsUser.Tables.Count <> 0 Then
                If dsUser.Tables(0).Rows.Count = 0 Then
                    Return ""
                Else
                    Return dsUser.Tables(0).Rows.Item(0).Item("SecurityQuestions").ToString
                End If
            End If
        End If
    End Function


    Private Sub InsertUserState(ByVal IntUserCode As Integer, ByVal strApp As String)
        Dim oDatabase As New DataBaseCompV2.clsDbOperation
        oDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFile
        oParams = New Collection
        AddParameter("@INTUSERCODE", DbType.Int16, IntUserCode, ParameterDirection.Input)
        AddParameter("@STRAPP", DbType.String, strApp, ParameterDirection.Input)
        oDatabase.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
        oDatabase.SPName = "SP_INS_USERSTATE"
        oDatabase.ExecuteSP(oParams)
        oDatabase = Nothing
    End Sub
    Private Sub LoadUserProperties(ByVal oRow As DataRow)
        FirstName = oRow.Item("FirstName").ToString()
        LastName = oRow.Item("LastName").ToString()
        IdentificationNumber = oRow.Item("IdNumber").ToString()
        IdType = oRow.Item("IdType")
        Login = oRow.Item("Login").ToString()
        UserCode = oRow.Item("codeuser")
    End Sub
    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        oParam = New SqlClient.SqlParameter
        oParam.ParameterName = Name
        oParam.DbType = Type
        oParam.Value = Value
        oParam.Direction = Direction
        oParams.Add(oParam)
    End Function


    Public Function Save(ByVal CreatorUser As String) As Boolean
        Dim oDbOperation As New DataBaseCompV2.clsDbOperation
        Dim dsUser As DataSet
        Dim oaudit As LogAuditoria.clsLog
        Dim intCmdType As Integer

        Dim Encripta As New Integra_Base.Integra_Base.Encriptar

        If TravelAgencyBranchCode = 0 Then
            Throw New System.Exception("Debe establecer la propiedad TravelAgencyBranchCode")
        End If
        oParams = New Collection
        oDbOperation.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFile

        AddParameter("@strFirstName", DbType.String, FirstName, ParameterDirection.Input)
        AddParameter("@strLastName", DbType.String, LastName, ParameterDirection.Input)
        AddParameter("@strPassword", DbType.String, Encripta.EncriptarSHA512(Password), ParameterDirection.Input)
        AddParameter("@strLogin", DbType.String, Login, ParameterDirection.Input)
        AddParameter("@strIdNumber", DbType.String, IdentificationNumber, ParameterDirection.Input)
        AddParameter("@intIdType", DbType.Int16, IdType, ParameterDirection.Input)
        AddParameter("@INTCODETAB", DbType.Int16, TravelAgencyBranchCode, ParameterDirection.Input)
        AddParameter("@INTCMDTYPE", DbType.Int16, "0", ParameterDirection.InputOutput)

        oDbOperation.SPName = "SP_SAVE_USER"
        oDbOperation.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
        If oDbOperation.ExecuteSP(oParams) Then
            intCmdType = oParams(oParams.Count - 1).VALUE
            dsUser = oDbOperation.Dataset
            oDbOperation = Nothing
            If dsUser.Tables.Count > 0 Then
                If dsUser.Tables(0).Rows.Count > 0 Then
                    LoadUserProperties(dsUser.Tables(0).Rows(0))
                    oaudit = New LogAuditoria.clsLog
                    oaudit.UdlFileName = mstrAppUDL
                    oaudit.DocumentValue = CStr(IdentificationNumber)
                    If intCmdType = 1 Then
                        oaudit.TypeCode = 11 'Modificacion Usuario
                    Else
                        oaudit.TypeCode = 8 'Ingresa Usuario
                    End If
                    oaudit.User = CreatorUser
                    oaudit.Save()
                End If
            End If
            Return True
        Else
            oDbOperation = Nothing
            Return False
        End If
    End Function

    'Public Function LogOut(ByVal intApp As Integer)
    '    Dim oDbOperation As New DataBaseCompV2.clsDbOperation
    '    Dim oaudit As LogAuditoria.clsLog
    '    Dim dsUser As DataSet
    '    oParams = New Collection
    '    oDbOperation.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUDLFile
    '    If UserCode = 0 Then
    '        Throw New System.Exception("Debe establecer la propiedad Usercode antes de usar este metodo")
    '    End If

    '    AddParameter("@INTUSERCODE", DbType.Int32, mintUserCode, ParameterDirection.Input)
    '    AddParameter("@intApp", DbType.Int16, intApp, ParameterDirection.Input)
    '    oDbOperation.SPName = "SP_DEL_LOGOUT"
    '    oDbOperation.ResultType = DataBaseCompV2.clsDbOperation.enResultType.rtDataset
    '    If oDbOperation.ExecuteSP(oParams) Then
    '        dsUser = oDbOperation.Dataset
    '        If dsUser.Tables.Count > 0 Then
    '            LoadUserProperties(dsUser.Tables(0).Rows.Item(0))
    '            oDbOperation = Nothing
    '            oaudit = New LogAuditoria.clsLog
    '            oaudit.UdlFileName = mstrAppUDL
    '            oaudit.DocumentValue = CStr(IdentificationNumber)
    '            oaudit.TypeCode = 7
    '            oaudit.User = Login
    '            oaudit.Save()
    '        End If
    '        Return True
    '    Else
    '        oDbOperation = Nothing
    '        Return False
    '    End If

    'End Function
#End Region


End Class
