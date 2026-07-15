'Author:         Daniel Torres De Janón
'Creation Date:  24/04/2004
'Purpose:        Manejo de Usuarios
'Modified By:    Daniel Torres De Janón
'Update Date:    02/08/2004 'Se agrego que usuario puede tener varios roles

Imports LogAuditoria
Imports DB_Component_V2

Public Class clsUsers
#Region "Variables"
    Private mintCodeUser As Integer
    Private mstrFirstName As String
    Private mstrLastName As String
    Private mstrDocumentNumber As String
    Private mintDocumentTypeID As Integer
    Private mstrLogin As String
    Private mstrPassword As String
    Private mstrQuestion1 As String
    Private mstrQuestion2 As String
    Private mstrQuestion3 As String
    Private mstrAnswer1 As String
    Private mstrAnswer2 As String
    Private mstrAnswer3 As String
    Private mintRoleID As Integer
    Private mintIsFirstQuestion As Integer
    Private mintFirstTime As Integer
    Private mintTravelAgencyID As Integer
    Private mdsTravelAgencyBranches As DataSet
    Private mdsRoles As DataSet
    Private mintTravelAgencyBranchID As Integer
    Private booActivo As Boolean
    Private booBloqueado As Boolean
    Private mstrUdlFileName As String
    Private mstrUdlFileNameBackOffice As String
    Private objParameters As Collection
    Private objParametersRegistriesDetails As Collection
#End Region

#Region "Properties"

    Public Property Activo() As Boolean
        Get
            Return booActivo
        End Get
        Set(ByVal Value As Boolean)
            booActivo = Value
        End Set
    End Property

    Public Property Bloqueado() As Boolean
        Get
            Return booBloqueado
        End Get
        Set(ByVal Value As Boolean)
            booBloqueado = Value
        End Set
    End Property


    Public Property FirstTime() As Integer
        Get
            Return mintFirstTime
        End Get
        Set(ByVal Value As Integer)
            mintFirstTime = Value
        End Set
    End Property

    Public Property CodeUser() As Integer
        Get
            Return mintCodeUser
        End Get
        Set(ByVal Value As Integer)
            mintCodeUser = Value
        End Set
    End Property

    Public Property FirstName() As String
        Get
            Return mstrFirstName
        End Get
        Set(ByVal Value As String)
            mstrFirstName = Value
        End Set
    End Property

    Public Property LastName() As String
        Get
            Return mstrLastName
        End Get
        Set(ByVal Value As String)
            mstrLastName = Value
        End Set
    End Property

    Public Property DocumentTypeID() As Integer
        Get
            Return mintDocumentTypeID
        End Get
        Set(ByVal Value As Integer)
            mintDocumentTypeID = Value
        End Set
    End Property

    Public Property DocumentNumber() As String
        Get
            Return mstrDocumentNumber
        End Get
        Set(ByVal Value As String)
            mstrDocumentNumber = Value
        End Set
    End Property

    Public Property Login() As String
        Get
            Return mstrLogin
        End Get
        Set(ByVal Value As String)
            mstrLogin = Value
        End Set
    End Property

    Public Property Password() As String
        Get
            Return mstrPassword
        End Get
        Set(ByVal Value As String)
            mstrPassword = Value
        End Set
    End Property

    Public Property RoleID() As Integer
        Get
            Return mintRoleID
        End Get
        Set(ByVal Value As Integer)
            mintRoleID = Value
        End Set
    End Property

    Public Property TravelAgencyID() As Integer
        Get
            Return mintTravelAgencyID
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyID = Value
        End Set
    End Property

    Public Property TravelAgencyBranches() As DataSet
        Get
            Return mdsTravelAgencyBranches
        End Get
        Set(ByVal Value As DataSet)
            mdsTravelAgencyBranches = Value
        End Set
    End Property

    Public Property Roles() As DataSet
        Get
            Return mdsRoles
        End Get
        Set(ByVal Value As DataSet)
            mdsRoles = Value
        End Set
    End Property

    Public Property TravelAgencyBranchID() As Integer
        Get
            Return mintTravelAgencyBranchID
        End Get
        Set(ByVal Value As Integer)
            mintTravelAgencyBranchID = Value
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

    Public Property UdlFileNameBackOffice() As String
        Get
            Return mstrUdlFileNameBackOffice
        End Get
        Set(ByVal Value As String)
            mstrUdlFileNameBackOffice = Value
        End Set
    End Property

    Public Property Question1() As String
        Get
            Return mstrQuestion1
        End Get
        Set(ByVal Value As String)
            mstrQuestion1 = Value
        End Set
    End Property

    Public Property Question2() As String
        Get
            Return mstrQuestion2
        End Get
        Set(ByVal Value As String)
            mstrQuestion2 = Value
        End Set
    End Property

    Public Property Question3() As String
        Get
            Return mstrQuestion3
        End Get
        Set(ByVal Value As String)
            mstrQuestion3 = Value
        End Set
    End Property

    Public Property Answer1() As String
        Get
            Return mstrAnswer1
        End Get
        Set(ByVal Value As String)
            mstrAnswer1 = Value
        End Set
    End Property

    Public Property Answer2() As String
        Get
            Return mstrAnswer2
        End Get
        Set(ByVal Value As String)
            mstrAnswer2 = Value
        End Set
    End Property

    Public Property Answer3() As String
        Get
            Return mstrAnswer3
        End Get
        Set(ByVal Value As String)
            mstrAnswer3 = Value
        End Set
    End Property

#End Region

#Region "Methods"

    Public Function List() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intRoleID", DbType.Int32, mintRoleID, ParameterDirection.Input)
        AddParameter("@intTravelAgencyBranchID", DbType.Int32, mintTravelAgencyBranchID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_ListUsers"
        If objDatabase.ExecuteSP(objParameters) = True Then
            Return objDatabase.Dataset

        Else
            Return Nothing
        End If

        objDatabase = Nothing
    End Function

    Public Function ListRoles() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_ListRoles"
        If objDatabase.ExecuteSP() = True Then
            Return objDatabase.Dataset
        Else
            Return Nothing
        End If

        objDatabase = Nothing
    End Function

    Public Function ListIDTypes() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_ListIDTypes"
        If objDatabase.ExecuteSP() = True Then
            Return objDatabase.Dataset

        Else
            Return Nothing
        End If

        objDatabase = Nothing
    End Function

    Public Function ListTravelAgencyBranches() As DataSet
        Dim objDatabase As DataBaseCompV2.clsDbOperation

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intTravelAgencyID", DbType.Int32, mintTravelAgencyID, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_ListTravelAgencyBranches"
        If objDatabase.ExecuteSP(objParameters) = True Then
            Return objDatabase.Dataset
        Else
            Return Nothing
        End If

        objDatabase = Nothing
    End Function

    Public Function Load() As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim dsUsers As DataSet
        Dim objRow As DataRow

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintCodeUser, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_LoadUsers"
        If objDatabase.ExecuteSP(objParameters) = True Then
            dsUsers = objDatabase.Dataset
        Else
            Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            Return False
        End If

        If Not IsNothing(dsUsers) Then
            If dsUsers.Tables(0).Rows.Count > 0 Then
                objRow = dsUsers.Tables(0).Rows.Item(0)

                Me.CodeUser = objRow.Item("CodeUser")
                Me.FirstName = objRow.Item("FirstName")
                Me.LastName = objRow.Item("LastName")
                Me.Login = objRow.Item("Login")
                Me.Password = objRow.Item("Password")
                Me.DocumentNumber = objRow.Item("IdNumber")
                Me.DocumentTypeID = objRow.Item("IdType")
                Me.Activo = objRow.Item("Activo")
                Me.Bloqueado = objRow.Item("Bloqueado")
                Me.TravelAgencyBranches = New DataSet
                Me.TravelAgencyBranches = dsUsers
                Me.TravelAgencyBranches.Tables.RemoveAt(0)
                Me.Roles = New DataSet
                Me.Roles = dsUsers


                Return True
            Else
                Throw New System.Exception("No esta creado el usuario")
                Return False
            End If
        Else
            Throw New System.Exception("No esta creado el usuario")
            Return False
        End If
    End Function

    Public Function Save(ByVal strUsuario As String) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim objParameter As SqlClient.SqlParameter
        Dim ColParametersRegistryDetails As Collection
        Dim intMaxID As Integer

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation

        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & mstrUdlFileName

        If objDatabase.OpenCx_Tx() Then
            objDatabase.BeginTrans()
            Try
                objParameters = New Collection

                AddParameter_PTX("@intCodeUser", System.Data.SqlDbType.Int, mintCodeUser, ParameterDirection.Input, 4)
                AddParameter_PTX("@strFirstName", System.Data.SqlDbType.VarChar, mstrFirstName, ParameterDirection.Input, 30)
                AddParameter_PTX("@strLastName", System.Data.SqlDbType.VarChar, mstrLastName, ParameterDirection.Input, 30)
                AddParameter_PTX("@strDocumentNumber", System.Data.SqlDbType.VarChar, mstrDocumentNumber, ParameterDirection.Input, 15)
                AddParameter_PTX("@intDocumentTypeID", System.Data.SqlDbType.Int, mintDocumentTypeID, ParameterDirection.Input, 4)
                AddParameter_PTX("@strLogin", System.Data.SqlDbType.VarChar, mstrLogin, ParameterDirection.Input, 40)
                AddParameter_PTX("@strPassword", System.Data.SqlDbType.VarChar, mstrPassword, ParameterDirection.Input, 384)

                AddParameter_PTX("@Activo", System.Data.SqlDbType.Bit, Me.Activo, ParameterDirection.Input, 1)
                AddParameter_PTX("@Bloqueado", System.Data.SqlDbType.Bit, Me.booBloqueado, ParameterDirection.Input, 1)

                AddParameter_PTX("@intMaxID", System.Data.SqlDbType.Int, 0, ParameterDirection.InputOutput, 4)
                AddParameter_PTX("@intTransaction", System.Data.SqlDbType.Int, "0", ParameterDirection.Output, 4)

                objDatabase.InsertParameters = objParameters
                objDatabase.SPName = "sp_SaveUser"
                objDatabase.ExecuteSP_Tx(objParameters, False)

                objAuditoria = New LogAuditoria.clsLog

                objParameter = objParameters.Item(objParameters.Count - 1)
                intMaxID = objParameter.Value

                objParameter = objParameters.Item(objParameters.Count)

                Dim dato As String
                If Me.Activo Then
                    dato = Me.Login
                Else
                    dato = Me.Login + " Inactivo"
                End If

                If objParameter.Value = 1 Then
                    objAuditoria.DocumentValue = dato
                    objAuditoria.TypeCode = 137
                    objAuditoria.User = strUsuario
                Else
                    objAuditoria.DocumentValue = dato
                    objAuditoria.TypeCode = 136
                    objAuditoria.User = strUsuario
                End If

                objAuditoria.UdlFileName = Me.UdlFileNameBackOffice

                objAuditoria.Save()

                objAuditoria = Nothing

                If mintCodeUser > 0 Then
                    objParameters = Nothing

                    objParameters = New Collection

                    AddParameter_PTX("@intCodeUser", System.Data.SqlDbType.Int, mintCodeUser, ParameterDirection.Input, 4)

                    objDatabase.InsertParameters = objParameters
                    objDatabase.SPName = "sp_DeleteUserTravelAgencyBranches"
                    objDatabase.ExecuteSP_Tx(objParameters, False)

                    objParameters = Nothing

                    objParameters = New Collection

                    AddParameter_PTX("@intCodeUser", System.Data.SqlDbType.Int, mintCodeUser, ParameterDirection.Input, 4)

                    objDatabase.InsertParameters = objParameters
                    objDatabase.SPName = "sp_DeleteUserRole"
                    objDatabase.ExecuteSP_Tx(objParameters, False)
                End If

                ColParametersRegistryDetails = CreateRegistryDetailsParams()

                Call mUpdateDataSet(intMaxID)

                objDatabase.InsertParameters = ColParametersRegistryDetails
                objDatabase.InsertSpName_Tx = "sp_InsertUserTravelAgencyBranches"
                objDatabase.UpdateDs(mdsTravelAgencyBranches.Tables(0), False)


                ColParametersRegistryDetails = Nothing
                ColParametersRegistryDetails = CreateRegistryDetailsRolesParams()

                Call mUpdateDataSetRoles(intMaxID)

                objDatabase.InsertParameters = ColParametersRegistryDetails
                objDatabase.InsertSpName_Tx = "sp_InsertUserRole"
                objDatabase.UpdateDs(mdsRoles.Tables(0), False)

                objDatabase.CommmitTrans()

            Catch ex As Exception
                objDatabase.RollBackTrans()

                Throw New System.Exception("No se pudo guardar el Concepto " + ex.ToString)
                Return False

            Finally
                objDatabase.CloseCx_Tx()
                objDatabase = Nothing
            End Try
        End If

        objDatabase = Nothing
    End Function

    Public Function Delete(ByVal strusuario As String) As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@intID", DbType.Int32, mintCodeUser, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_DeleteAllUsers"

        If objDatabase.ExecuteSP(objParameters) = True Then

            objAuditoria = New LogAuditoria.clsLog

            objAuditoria.DocumentValue = Me.Login
            objAuditoria.TypeCode = 138
            objAuditoria.User = strusuario
            objAuditoria.UdlFileName = Me.UdlFileNameBackOffice
            objAuditoria.Save()

            Return True
        Else
            Return False
        End If
        objDatabase = Nothing
        objAuditoria = Nothing
    End Function

    Public Function decrypting() As Boolean
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "SP_Decrypting"

        If objDatabase.ExecuteSP(objParameters) = True Then
            Return True
        Else
            Return False
        End If
        objDatabase = Nothing
        objAuditoria = Nothing
    End Function

    Public Function VerifyUser(ByVal strUser As String) As Boolean

        Dim objDatabase As DataBaseCompV2.clsDbOperation

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@strUserLog", DbType.String, strUser, ParameterDirection.Input)
        AddParameter("@blnExists", DbType.Byte, 0, ParameterDirection.InputOutput)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_VerifyUser"

        If objDatabase.ExecuteSP(objParameters) = True Then
            Dim intVerifica As Integer
            intVerifica = objParameters.Item(2).value()
            If intVerifica = 1 Then
                Return False
                Exit Function
            Else
                Return True
            End If

        End If
        objDatabase = Nothing

    End Function

    Private Function AddParameter_TX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal DsColumn As String)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, size, DsColumn)

        objParametersRegistriesDetails.Add(oParam)

    End Function

    Private Function AddParameter_PTX(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection, ByVal Size As Integer)

        Dim oParam As New SqlClient.SqlParameter(Name, Type, Size)

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function

    Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
        Dim oParam = New SqlClient.SqlParameter

        oParam.ParameterName = Name

        oParam.DbType = Type

        oParam.Value = Value

        oParam.Direction = Direction

        objParameters.Add(oParam)
    End Function

    Private Function CreateRegistryDetailsParams() As Collection

        objParametersRegistriesDetails = New Collection

        AddParameter_TX("@intCodeUser", System.Data.SqlDbType.Int, 4, "CodeUser")
        AddParameter_TX("@intTravelAgencyBranchID", System.Data.SqlDbType.Int, 4, "TravelAgencyBranchID")

        Return objParametersRegistriesDetails
    End Function

    Private Function CreateRegistryDetailsRolesParams() As Collection

        objParametersRegistriesDetails = New Collection

        AddParameter_TX("@intCodeUser", System.Data.SqlDbType.Int, 4, "CodeUser")
        AddParameter_TX("@intRoleID", System.Data.SqlDbType.Int, 4, "RoleID")

        Return objParametersRegistriesDetails
    End Function

    Private Sub mUpdateDataSet(ByVal UserID As Integer)
        Dim intIndex As Integer

        For intIndex = 0 To Me.TravelAgencyBranches.Tables(0).Rows.Count - 1
            Me.TravelAgencyBranches.Tables(0).Rows(intIndex).Item(0) = UserID
        Next
    End Sub

    Private Sub mUpdateDataSetRoles(ByVal UserID As Integer)
        Dim intIndex As Integer

        For intIndex = 0 To Me.Roles.Tables(0).Rows.Count - 1
            Me.Roles.Tables(0).Rows(intIndex).Item(0) = UserID
        Next
    End Sub

    Public Function LockoutUser() As Boolean
        ' Se adiciona para version 1020 Colombia 20140102
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@strLogin", DbType.String, Login, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_LockUser"

        If objDatabase.ExecuteSP(objParameters) = True Then
            objAuditoria = New LogAuditoria.clsLog

            objAuditoria.DocumentValue = Me.Login
            objAuditoria.TypeCode = 997
            objAuditoria.User = Me.Login
            objAuditoria.UdlFileName = Me.UdlFileNameBackOffice

            objAuditoria.Save()

            Return True
        Else
            Return False
        End If
        objDatabase = Nothing
        objAuditoria = Nothing
    End Function

    Public Function ChangePassword() As Boolean
        ' Se adiciona para version 1020 Colombia 20140102
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@strLogin", DbType.String, Login, ParameterDirection.Input)
        AddParameter("@strPassword", DbType.String, mstrPassword, ParameterDirection.Input)
        AddParameter("@IsFirstTime", DbType.Int32, mintFirstTime, ParameterDirection.Input)
        AddParameter("@Question1", DbType.String, mstrQuestion1, ParameterDirection.Input)
        AddParameter("@Question2", DbType.String, mstrQuestion2, ParameterDirection.Input)
        AddParameter("@Question3", DbType.String, mstrQuestion3, ParameterDirection.Input)
        AddParameter("@Answer1", DbType.String, mstrAnswer1, ParameterDirection.Input)
        AddParameter("@Answer2", DbType.String, mstrAnswer2, ParameterDirection.Input)
        AddParameter("@Answer3", DbType.String, mstrAnswer3, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_ChangePassword"

        If objDatabase.ExecuteSP(objParameters) = True Then
            objAuditoria = New LogAuditoria.clsLog

            objAuditoria.DocumentValue = Me.Login
            objAuditoria.TypeCode = 998
            objAuditoria.User = Me.Login
            objAuditoria.UdlFileName = Me.UdlFileNameBackOffice

            objAuditoria.Save()

            Return True
        Else
            Return False
        End If
        objDatabase = Nothing
        objAuditoria = Nothing
    End Function

    Public Function CambiarContraseñas() As Boolean

        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog
        Dim dsUsers As DataSet
        Dim objRow As DataRow
        Dim intIndice As Integer
        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If
        ' decrypting()
        objDatabase = New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "SP_Decrypting"

        If objDatabase.ExecuteSP() = True Then
            objDatabase = New DataBaseCompV2.clsDbOperation
            objParameters = New Collection
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
            objDatabase.SPName = "sp_LoadUser"
            If objDatabase.ExecuteSP(objParameters) = True Then
                dsUsers = objDatabase.Dataset
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                Return False
            End If

            If Not IsNothing(dsUsers) Then
                If dsUsers.Tables.Count > 0 Then
                    If dsUsers.Tables(0).Rows.Count > 0 Then
                        Dim Encripta As New Integra_Base.Integra_Base.Encriptar
                        objDatabase = New DataBaseCompV2.clsDbOperation
                        objParameters = New Collection

                        AddParameter("@strLogin", DbType.String, Me.Login, ParameterDirection.Input)
                        AddParameter("@strPassword", DbType.String, Me.Password, ParameterDirection.Input)
                        AddParameter("@IsFirstTime", DbType.Int32, mintFirstTime, ParameterDirection.Input)
                        AddParameter("@Question1", DbType.String, mstrQuestion1, ParameterDirection.Input)
                        AddParameter("@Question2", DbType.String, mstrQuestion2, ParameterDirection.Input)
                        AddParameter("@Question3", DbType.String, mstrQuestion3, ParameterDirection.Input)
                        AddParameter("@Answer1", DbType.String, mstrAnswer1, ParameterDirection.Input)
                        AddParameter("@Answer2", DbType.String, mstrAnswer2, ParameterDirection.Input)
                        AddParameter("@Answer3", DbType.String, mstrAnswer3, ParameterDirection.Input)




                        For intIndice = 0 To dsUsers.Tables(0).Rows.Count - 1

                            Me.Login = dsUsers.Tables(0).Rows(intIndice).Item("Login").ToString
                            Me.Password = Encripta.EncriptarSHA512(LTrim(dsUsers.Tables(0).Rows(intIndice).Item("Password").ToString))
                            Me.mintFirstTime = dsUsers.Tables(0).Rows(intIndice).Item("IsFirstTime")
                            Me.Question1 = dsUsers.Tables(0).Rows(intIndice).Item("Question1")
                            Me.Question2 = dsUsers.Tables(0).Rows(intIndice).Item("Question2")
                            Me.Question3 = dsUsers.Tables(0).Rows(intIndice).Item("Question3")
                            Me.Answer1 = dsUsers.Tables(0).Rows(intIndice).Item("Answer1")
                            Me.Answer2 = dsUsers.Tables(0).Rows(intIndice).Item("Answer2")
                            Me.Answer3 = dsUsers.Tables(0).Rows(intIndice).Item("Answer3")

                            ChangePassword()
                        Next
                        'objRow = dsUsers.Tables(0).Rows.Item(0)
                        'Me.Login = objRow.Item("Login")
                        'Me.Password = objRow.Item("Password")
                        'Me.mintFirstTime = objRow.Item("IsFirstTime")
                    End If
                End If
            End If
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@strLogin", DbType.String, Me.Login, ParameterDirection.Input)
        AddParameter("@strPassword", DbType.String, Me.Password, ParameterDirection.Input)
        AddParameter("@IsFirstTime", DbType.Int32, mintFirstTime, ParameterDirection.Input)
        AddParameter("@Question1", DbType.String, mstrQuestion1, ParameterDirection.Input)
        AddParameter("@Question2", DbType.String, mstrQuestion2, ParameterDirection.Input)
        AddParameter("@Question3", DbType.String, mstrQuestion3, ParameterDirection.Input)
        AddParameter("@Answer1", DbType.String, mstrAnswer1, ParameterDirection.Input)
        AddParameter("@Answer2", DbType.String, mstrAnswer2, ParameterDirection.Input)
        AddParameter("@Answer3", DbType.String, mstrAnswer3, ParameterDirection.Input)


        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_ChangePassword"

        If objDatabase.ExecuteSP(objParameters) = True Then

            MethodChange()

            objAuditoria = New LogAuditoria.clsLog

            objAuditoria.DocumentValue = Me.Login
            objAuditoria.TypeCode = 170
            objAuditoria.User = Me.Login
            objAuditoria.UdlFileName = Me.UdlFileNameBackOffice

            objAuditoria.Save()

            Return True
        Else
            Return False
        End If
        objDatabase = Nothing
        objAuditoria = Nothing
    End Function

    Public Function LastAccess() As Boolean

        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@strLogin", DbType.String, Me.Login, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_LastAccess"

        If objDatabase.ExecuteSP(objParameters) = True Then
            ''objAuditoria = New LogAuditoria.clsLog
            ''objAuditoria.DocumentValue = Me.Login
            ''objAuditoria.TypeCode = 6
            ''objAuditoria.User = Me.Login
            ''objAuditoria.UdlFileName = Me.UdlFileNameBackOffice
            ''objAuditoria.Save()
            Return True
        Else
            Return False
        End If
        objDatabase = Nothing
        objAuditoria = Nothing
    End Function

    Public Function MethodChange()

        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "InsertPassMethod"

        If objDatabase.ExecuteSP() = True Then
            Return True
        Else
            Return False
        End If
        objDatabase = Nothing
        objAuditoria = Nothing
    End Function
    Public Function CambioContraseña() As Boolean
        ' Se adiciona para version 1020 Colombia 20140102
        Dim objDatabase As DataBaseCompV2.clsDbOperation
        Dim objAuditoria As LogAuditoria.clsLog

        If Me.UdlFileName = "" Then
            Throw New System.Exception("Falta establecer la propiedad UdlFileName")
            Return False
        End If

        objDatabase = New DataBaseCompV2.clsDbOperation
        objParameters = New Collection

        AddParameter("@strLogin", DbType.String, Me.Login, ParameterDirection.Input)
        AddParameter("@strPassword", DbType.String, Me.Password, ParameterDirection.Input)

        objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & Me.UdlFileName
        objDatabase.SPName = "sp_ChangePassword"

        If objDatabase.ExecuteSP(objParameters) = True Then
            objAuditoria = New LogAuditoria.clsLog

            objAuditoria.DocumentValue = Me.Login
            objAuditoria.TypeCode = 170
            objAuditoria.User = Me.Login
            objAuditoria.UdlFileName = Me.UdlFileNameBackOffice

            objAuditoria.Save()

            Return True
        Else
            Return False
        End If
        objDatabase = Nothing
        objAuditoria = Nothing
    End Function
#End Region
End Class
