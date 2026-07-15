Public Class clsAuthentication
  'Autor:             Ing. OSCAR JAVIER HERNANDEZ
  'Empresa:           Amadeus Colombia
  'Fecha Creacion:    28/01/2004
  'Proposito:         Autenticar Usuario
  'Modificado por:    
  'Fecha Modificado:
  Private mstrUDLFile As String
  Private moUser As clsUser
  Private moPermission As clsPermission
  Private mStrDbError As String
    Private mstrAppUDL As String

    Public Sub Salir()
        System.Windows.Forms.Application.Exit()
    End Sub
  Public Function Authenticate(ByVal strApplication As String) As Boolean
    Dim frmAut As New frmLogon
    frmAut.strUDLFile = mstrUDLFile
    frmAut.AppstrUDLFile = mstrAppUDL
        frmAut.Application = strApplication
        AddHandler frmAut.salirlogon, AddressOf Salir

    frmAut.ShowDialog()
    mStrDbError = frmAut.DBError
    User = frmAut.User
    'Permission = frmAut.Permission
    Return frmAut.Response
    End Function
    'Public Function ReAuthenticate(ByVal strApplication As String, ByVal UserName As String, ByVal Password As String) As Boolean
    '    Dim frmAut As New frmLogon
    '    frmAut.strUDLFile = mstrUDLFile
    '    frmAut.AppstrUDLFile = mstrAppUDL
    '    frmAut.Application = strApplication
    '    frmAut.ReAuthenticate(UserName, Password)
    '    mStrDbError = frmAut.DBError
    '    User = frmAut.User
    '    'Permission = frmAut.Permission
    '    Return frmAut.Response
    'End Function
    Public Property User() As clsUser
        Get
            Return moUser
        End Get
        Set(ByVal Value As clsUser)
            moUser = Value
        End Set
    End Property
    Public Property Permission() As clsPermission
        Get
            Return moPermission
        End Get
        Set(ByVal Value As clsPermission)
            moPermission = Value
        End Set
    End Property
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


End Class
