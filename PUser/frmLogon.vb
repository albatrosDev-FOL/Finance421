Imports System.Collections.Generic
Imports System.Configuration
Imports System.Net.NetworkInformation
Imports System.Windows.Forms
Imports System.Xml.Linq



Public Class frmLogon
    Inherits IntegraMenuUserC.IntegraForm
#Region " Windows Form Designer generated code "
    Dim historial As New AutoCompleteStringCollection()
    Public Sub New()
        MyBase.New()
        'Verifica si existe una carpeta de version vieja para limpiarla
        verifyDirectoryToDelete()
        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    Private Sub verifyDirectoryToDelete()
        Dim versionToDelete As String
        Dim path As String
        versionToDelete = New String("")
        versionToDelete = getValueConfig("OldVersionIntegra")
        path = IO.Directory.GetParent(System.Windows.Forms.Application.StartupPath).FullName & "\" & versionToDelete

        Try
            If (System.IO.Directory.Exists(path) And versionToDelete <> "") Then
                System.IO.Directory.Delete(path, True)

            End If
        Catch


        End Try


    End Sub

    Private Function getValueConfig(key As String) As String
        Dim value As String
        value = String.Empty

        If (Not IsNothing(ConfigurationManager.AppSettings(key))) Then
            value = ConfigurationManager.AppSettings(key).ToString
        End If

        Return value
    End Function

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents cmdcancel As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents txtLogin As System.Windows.Forms.TextBox
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents lblPassword As IntegraMenuUserC.uscLabel
    Friend WithEvents errP As System.Windows.Forms.ErrorProvider
    Friend WithEvents lblRestore As IntegraMenuUserC.uscLabel
    Friend WithEvents pnlBotones As Windows.Forms.Panel
    Friend WithEvents pnlOk As Windows.Forms.Panel
    Friend WithEvents pnlCancel As Windows.Forms.Panel
    Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
    Friend WithEvents PictureBox2 As Windows.Forms.PictureBox
    Friend WithEvents lblLogin As IntegraMenuUserC.uscLabel

    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLogon))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblRestore = New IntegraMenuUserC.uscLabel()
        Me.pnlBotones = New System.Windows.Forms.Panel()
        Me.pnlOk = New System.Windows.Forms.Panel()
        Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
        Me.pnlCancel = New System.Windows.Forms.Panel()
        Me.cmdcancel = New IntegraMenuUserC.uscIntegraBoton()
        Me.lblLogin = New IntegraMenuUserC.uscLabel()
        Me.lblPassword = New IntegraMenuUserC.uscLabel()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.txtLogin = New System.Windows.Forms.TextBox()
        Me.errP = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.GroupBox1.SuspendLayout()
        Me.pnlBotones.SuspendLayout()
        Me.pnlOk.SuspendLayout()
        Me.pnlCancel.SuspendLayout()
        CType(Me.errP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox1.Controls.Add(Me.lblRestore)
        Me.GroupBox1.Controls.Add(Me.pnlBotones)
        Me.GroupBox1.Controls.Add(Me.lblLogin)
        Me.GroupBox1.Controls.Add(Me.lblPassword)
        Me.GroupBox1.Controls.Add(Me.txtPassword)
        Me.GroupBox1.Controls.Add(Me.txtLogin)
        Me.GroupBox1.Location = New System.Drawing.Point(154, 38)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(300, 129)
        Me.GroupBox1.TabIndex = 100
        Me.GroupBox1.TabStop = False
        '
        'lblRestore
        '
        Me.lblRestore.AutoSize = True
        Me.lblRestore.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.errP.SetIconAlignment(Me.lblRestore, System.Windows.Forms.ErrorIconAlignment.MiddleLeft)
        Me.lblRestore.Location = New System.Drawing.Point(6, 73)
        Me.lblRestore.Name = "lblRestore"
        Me.lblRestore.Size = New System.Drawing.Size(140, 13)
        Me.lblRestore.TabIndex = 1
        Me.lblRestore.Text = "¿Olvidó su contraseña?"
        '
        'pnlBotones
        '
        Me.pnlBotones.Controls.Add(Me.pnlOk)
        Me.pnlBotones.Controls.Add(Me.pnlCancel)
        Me.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBotones.Location = New System.Drawing.Point(3, 97)
        Me.pnlBotones.Name = "pnlBotones"
        Me.pnlBotones.Size = New System.Drawing.Size(294, 29)
        Me.pnlBotones.TabIndex = 100
        '
        'pnlOk
        '
        Me.pnlOk.Controls.Add(Me.cmdok)
        Me.pnlOk.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlOk.Location = New System.Drawing.Point(159, 0)
        Me.pnlOk.Name = "pnlOk"
        Me.pnlOk.Size = New System.Drawing.Size(68, 29)
        Me.pnlOk.TabIndex = 0
        '
        'cmdok
        '
        Me.cmdok.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
        Me.cmdok.Location = New System.Drawing.Point(1, 0)
        Me.cmdok.Name = "cmdok"
        Me.cmdok.Size = New System.Drawing.Size(67, 29)
        Me.cmdok.TabIndex = 4
        Me.cmdok.Text = "&Aceptar"
        Me.cmdok.UseVisualStyleBackColor = False
        '
        'pnlCancel
        '
        Me.pnlCancel.Controls.Add(Me.cmdcancel)
        Me.pnlCancel.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlCancel.Location = New System.Drawing.Point(227, 0)
        Me.pnlCancel.Name = "pnlCancel"
        Me.pnlCancel.Size = New System.Drawing.Size(67, 29)
        Me.pnlCancel.TabIndex = 0
        '
        'cmdcancel
        '
        Me.cmdcancel.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
        Me.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.cmdcancel.Location = New System.Drawing.Point(0, 0)
        Me.cmdcancel.Name = "cmdcancel"
        Me.cmdcancel.Size = New System.Drawing.Size(67, 29)
        Me.cmdcancel.TabIndex = 5
        Me.cmdcancel.Text = "&Cancelar"
        Me.cmdcancel.UseVisualStyleBackColor = False
        '
        'lblLogin
        '
        Me.lblLogin.AutoSize = True
        Me.lblLogin.Location = New System.Drawing.Point(6, 17)
        Me.lblLogin.Name = "lblLogin"
        Me.lblLogin.Size = New System.Drawing.Size(46, 13)
        Me.lblLogin.TabIndex = 100
        Me.lblLogin.Text = "Usuario:"
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Location = New System.Drawing.Point(6, 46)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(64, 13)
        Me.lblPassword.TabIndex = 100
        Me.lblPassword.Text = "Contraseña:"
        '
        'txtPassword
        '
        Me.txtPassword.Location = New System.Drawing.Point(105, 42)
        Me.txtPassword.MaxLength = 50
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(189, 20)
        Me.txtPassword.TabIndex = 2
        '
        'txtLogin
        '
        Me.txtLogin.Location = New System.Drawing.Point(105, 17)
        Me.txtLogin.Name = "txtLogin"
        Me.txtLogin.Size = New System.Drawing.Size(189, 20)
        Me.txtLogin.TabIndex = 1
        '
        'errP
        '
        Me.errP.ContainerControl = Me
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(122, 183)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(342, 26)
        Me.Label1.TabIndex = 100
        Me.Label1.Text = "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Copyright 2021  Albatross Travel It Group se reserva todos los derechos"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.PUser.My.Resources.Resources.logoAITM
        Me.PictureBox2.Location = New System.Drawing.Point(2, 38)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(151, 129)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 104
        Me.PictureBox2.TabStop = False
        '
        'frmLogon
        '
        Me.AcceptButton = Me.cmdok
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit
        Me.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.CancelButton = Me.cmdcancel
        Me.ClientSize = New System.Drawing.Size(464, 212)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(480, 251)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(460, 251)
        Me.Name = "frmLogon"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "ATIG - Finance 4.2.1 - Autenticación"
        Me.TopMost = True
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.pnlBotones.ResumeLayout(False)
        Me.pnlOk.ResumeLayout(False)
        Me.pnlCancel.ResumeLayout(False)
        CType(Me.errP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

#End Region

    Public Response As Boolean
    Public Permission As Collection
    Public Application As String
    Public strUDLFile As String
    Public AppstrUDLFile As String
    Public User As clsUser
    Private mStrDbError As String
    Public Declare Function GetQueueStatus Lib "user32.dll" (flags As UInteger) As UInteger
    Public bCancel As Boolean
    Public Event salirlogon()
    Public intChances As Integer

    Private Sub cmdok_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdok.Click




        Dim result As Integer
        Dim oUser As New clsUser

        oUser.AutUDLFileName = strUDLFile
        oUser.AppUDLFileName = AppstrUDLFile

        Dim Pass As New Integra_Base.Integra_Base.Encriptar
        Dim Flag As Integer
        Flag = oUser.ValidatePassMethod

        If Flag = 0 Then
            ''Cambia la contraseña de todos los usuarios del metodo utilizado habitualmente al metodo de SHA512
            ''Solo se debe ejecutar una vez
            Dim Clave As New Users.clsUsers
            Clave.UdlFileName = "AutConnection.udl"
            Clave.UdlFileNameBackOffice = "BackOffice.udl"
            Clave.CambiarContraseñas()

        End If

        If (txtLogin.Text) = "" Then
            Me.errP.SetError(Me.txtLogin, "Debe digitar el Login")
        ElseIf txtPassword.Text = "" Then
            Me.errP.SetError(Me.txtPassword, "Debe digitar el Password")
        Else
            Me.errP.SetError(Me.txtLogin, "")
            Me.errP.SetError(Me.txtPassword, "")
            If intChances < 5 Then
                oUser.Login = txtLogin.Text
                oUser.Password = Pass.EncriptarSHA512(txtPassword.Text)
                If Not oUser.Logon(Application, result) Then
                    Me.DBError = oUser.DBError
                    If result = 0 Then
                        MsgBox("El usuario no se encuentra en la base de datos o está inactivo", MsgBoxStyle.Exclamation, "Autenticación")
                    Else
                        If result = 4 Then
                            MsgBox("El usuario se encuentra bloqueado", MsgBoxStyle.Exclamation, "Autenticación")
                        Else
                            MsgBox("Clave inválida", MsgBoxStyle.Exclamation, "Autenticación")
                        End If
                    End If
                    Response = False
                Else
                    Me.Hide()
                    Response = True
                    User = oUser
                    ValidateDates(oUser)
                    If result = 3 Then
                        Dim ChangePassword As New frmChangePassword()
                        ChangePassword.Pass = Pass.EncriptarSHA512(txtPassword.Text)
                        ChangePassword.User = txtLogin.Text
                        ChangePassword.ShowDialog()
                    End If
                    Dim objpUser As New PUser.clsUser
                    Dim objUsers As New Users.clsUsers
                    GuardarEnHistorial(txtLogin.Text)
                    Try
                        With objUsers
                            .UdlFileName = "AutConnection.udl"
                            .UdlFileNameBackOffice = "BackOffice.udl"
                            .Login = txtLogin.Text
                            .LastAccess()
                        End With
                    Catch ex As Exception
                    End Try
                    Me.Hide()
                    Exit Sub
                End If
                intChances += 1
            Else
                Dim LimitAccess As New Users.clsUsers
                LimitAccess.UdlFileName = "AutConnection.udl"
                LimitAccess.UdlFileNameBackOffice = "BackOffice.udl"
                LimitAccess.Login = txtLogin.Text
                LimitAccess.LockoutUser()
                MsgBox("El número de intentos para acceder al sistema fue superado.  El usuario será bloqueado por 30 minutos", MsgBoxStyle.Exclamation, "Autenticación")
                Response = False
                Me.Hide()
            End If
        End If
    End Sub
    Private Sub ValidateDates(ByVal oUser As clsUser)
        Dim clsAgency As New clsAgency
        Dim Service As New ServiceValidates.ServiceClient
        Dim SendNotification As Boolean = False
        Dim oLog As LogAuditoria.clsLog
        oLog = New LogAuditoria.clsLog
        oLog.UdlFileName = "BackOffice.udl"
        Try
            oLog.User = oUser.FirstName + " " + oUser.LastName
            oLog.TransDate = Date.Now
            oLog.TypeCode = 225

            '1. Consulta Nit y OfficeId de la Agencia
            clsAgency = clsAgency.GetAgency()

            '2. Valida si ya se consultó el web service de lo contrario trae la infomración de fecha soporte y fecha limite
            If (clsAgency.ValidWebService) Then
                'Consulta Nit y OfficeId
                clsAgency = clsAgency.GetAgency()
                Dim Value As New ServiceValidates.CompositeType
                Value.Nit = clsAgency.Nit_
                Value.OfficeID = clsAgency.Office_Id

                '3. Llama al WS para traer las fechas de validación 
                Value = Service.GetExpirationDateServer(Value)
                Dim computerProperties As IPGlobalProperties = IPGlobalProperties.GetIPGlobalProperties
                Dim nics() As NetworkInterface = NetworkInterface.GetAllNetworkInterfaces

                If (Value.DiasV <> "" And Value.FechaS <> "" And Value.FechaL <> "") Then
                    '4. Actualiza las fechas de acceso a medios en Integra
                    clsAgency.UpdateDate(Value.FechaS, Value.FechaL, Value.DiasV)
                    oLog.DocumentValue = "O.K"
                Else
                    oLog.DocumentValue = "Nothing"
                End If
            End If
            oLog.Save()

            'Valida si envia correo
            Dim sentmail As Boolean = False
            'Valida si debe mostrar mensaje o no
            Dim viewmessaje As Boolean = False
            'Valida si no deja generar factuar
            Dim nogenerate As Boolean = False

            '5. Consulta si ya esta en la fecha de pre aviso soporte
            If (clsAgency.GetDateSupport(sentmail, viewmessaje, nogenerate)) Then
                oLog = New LogAuditoria.clsLog
                oLog.User = oUser.FirstName + " " + oUser.LastName
                oLog.TransDate = Date.Now
                oLog.DocumentValue = "BS"
                oLog.TypeCode = 227
                oLog.Save()

                '5.1 Indica que no debe permitir generar facturas
                Dim url As String
                url = System.Windows.Forms.Application.StartupPath & "\IntegraMenu.exe.config"
                If (nogenerate) Then
                    Dim WebConfig As XDocument = XDocument.Load(url)
                    WebConfig = XDocument.Parse(WebConfig.ToString())
                    Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
                    Dim xelement As XElement = XElement.Load(url)
                    Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()
                    Dim objEncriop As New Integra_Base.Integra_Base.Encriptar
                    For Each appset As XElement In xd.Descendants("configuration").Descendants("appSettings").Elements
                        Select Case appset.FirstAttribute.Value.ToString
                            Case "SD"
                                appset.LastAttribute.Value = "BACT"
                        End Select
                    Next appset
                    Dim xdoc As System.Xml.XmlDocument = Me.ToXmlDocument(xd)
                    xdoc.Save(url)
                End If

                '5.2 Indica que debe mostrar mensaje de advertencia al usuario de integra
                If (viewmessaje) Then
                    MsgBox("Se encuentra próximo a vencer su período de soporte, agradecemos se comunique con su comercial", MsgBoxStyle.Exclamation, "Autenticación")
                    clsAgency.UpdateDateM()
                End If

                If (sentmail) Then
                    clsAgency.UpdateDateS()
                    '5.3 Envía correo al comercial indicando que está proximo a vencer el soporte
                    Service.SendNotificationSupportExpired(clsAgency.Office_Id, clsAgency.Nit_)
                End If

            End If

            '6. Consulta si ya aplica fecha Límite para bloqueo
            sentmail = False
            If (clsAgency.GetDateLimit(sentmail)) Then
                oLog = New LogAuditoria.clsLog
                oLog.User = oUser.FirstName + " " + oUser.LastName
                oLog.TransDate = Date.Now
                oLog.TypeCode = 228
                oLog.DocumentValue = "BL"
                oLog.Save()
                Dim url As String
                url = System.Windows.Forms.Application.StartupPath & "\IntegraMenu.exe.config"
                '6.1 Guardar valor que indica bloqueo activo en Integra
                clsAgency.UpdateDateB()
                Dim WebConfig As XDocument = XDocument.Load(url)
                WebConfig = XDocument.Parse(WebConfig.ToString())
                Dim xd As XDocument = XDocument.Parse(WebConfig.ToString())
                Dim xelement As XElement = XElement.Load(url)
                Dim appConfig As IEnumerable(Of XElement) = xelement.Elements()
                Dim objEncriop As New Integra_Base.Integra_Base.Encriptar
                For Each appset As XElement In xd.Descendants("configuration").Descendants("appSettings").Elements
                    Select Case appset.FirstAttribute.Value.ToString
                        Case "LD"
                            appset.LastAttribute.Value = "BACT"
                    End Select
                Next appset
                Dim xdoc As System.Xml.XmlDocument = Me.ToXmlDocument(xd)
                xdoc.Save(url)

                '6.2 Envía correo funcionarios Amadeus indicando que se cumplio fecha límite
                If (sentmail) Then
                    Service.SendNotificationLimitExpired(clsAgency.Office_Id, clsAgency.nit)
                End If
            End If

        Catch ex As Exception
            oLog.DocumentValue = ex.Message
            oLog.TransCode = 226
            oLog.Save()
        End Try
    End Sub

    Private Function ToXmlDocument(xDocument As XDocument) As System.Xml.XmlDocument
        Dim xmlDocument = New System.Xml.XmlDocument()
        Using xmlReader = xDocument.CreateReader()
            xmlDocument.Load(xmlReader)
        End Using
        Return xmlDocument
    End Function

    Public Sub ErrorMessage(ByVal strErrorM As String)
        MsgBox(strErrorM, MsgBoxStyle.OkOnly)
    End Sub
    Private Sub cmdcancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdcancel.Click
        Response = False
        Me.Hide()
    End Sub
    Public Property DBError() As String
        Get
            Return mStrDbError
        End Get
        Set(ByVal Value As String)
            mStrDbError = Value
        End Set
    End Property
    Private Sub Salir()
        RaiseEvent salirlogon()
    End Sub
    Private Sub frmLogon_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        Try
            If e.KeyData = System.Windows.Forms.Keys.Control + System.Windows.Forms.Keys.Alt + System.Windows.Forms.Keys.A Then
                Me.TopMost = False
                Dim objFormCadena As New frmConex
                objFormCadena.init(System.Windows.Forms.Application.StartupPath & "\IntegraMenu.exe.config", "")
                'objFormCadena.init("D:\Proyectos\2010\Integra_2.3\IntegraMenu\App.config", "")
                objFormCadena.Owner = Me
                AddHandler objFormCadena.Salir, AddressOf Salir
                objFormCadena.ShowDialog()
                Me.TopMost = True
                ''Validación para hacer resert
            ElseIf e.KeyData = System.Windows.Forms.Keys.Control + System.Windows.Forms.Keys.Alt + System.Windows.Forms.Keys.B Then
                Dim clsAgency As New clsAgency
                clsAgency.UpdateDateN()
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub lblRestore_Click(sender As Object, e As EventArgs) Handles lblRestore.Click
        If (txtLogin.Text) = "" Then
            Me.errP.SetError(Me.txtLogin, "Debe digitar el login")
            Exit Sub
        End If
        Me.Hide()
        Dim ChangePassword As New frmChangePassword()
        ChangePassword.Pass = ""
        ChangePassword.User = txtLogin.Text
        ChangePassword.PassStatus = 1
        ChangePassword.TopMost = True
        ChangePassword.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)
        Me.TopMost = False
        Dim objFormCadena As New frmConex
        objFormCadena.init(System.Windows.Forms.Application.StartupPath & "\IntegraMenu.exe.config", "")
        'objFormCadena.init("D:\Proyectos\2010\Integra_2.3\IntegraMenu\App.config", "")
        objFormCadena.Owner = Me
        AddHandler objFormCadena.Salir, AddressOf Salir
        objFormCadena.ShowDialog()
        Me.TopMost = True
    End Sub

    Private Sub frmLogon_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtLogin.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        txtLogin.AutoCompleteSource = AutoCompleteSource.CustomSource
        txtLogin.AutoCompleteCustomSource = historial

    End Sub


    Private Sub GuardarEnHistorial(ByVal texto As String)

        If (Not String.IsNullOrWhiteSpace(texto) And Not historial.Contains(texto)) Then
            historial.Add(texto)
        End If
    End Sub

End Class
