Imports IntegraMenuUserC
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConexSS
    Inherits IntegraMenuUserC.IntegraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.errSQL = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.pbSentencias = New System.Windows.Forms.ProgressBar()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.btnManual = New IntegraMenuUserC.uscIntegraBoton(true)
        Me.btnDesasitida = New IntegraMenuUserC.uscIntegraBoton(true)
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.ckCliente = New System.Windows.Forms.CheckBox()
        Me.ckIntegra = New System.Windows.Forms.CheckBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnCancelar = New IntegraMenuUserC.uscIntegraBoton(true)
        Me.btnCrear = New IntegraMenuUserC.uscIntegraBoton(true)
        Me.btnCargarServidores = New IntegraMenuUserC.uscIntegraBoton(true)
        Me.pgbAct = New System.Windows.Forms.ProgressBar()
        Me.cboServer = New System.Windows.Forms.ComboBox()
        Me.chkEnblanco = New System.Windows.Forms.CheckBox()
        Me.txtPwd = New System.Windows.Forms.TextBox()
        Me.txtUser = New System.Windows.Forms.TextBox()
        Me.lblContraseña = New IntegraMenuUserC.uscLabel()
        Me.lblUSer = New IntegraMenuUserC.uscLabel()
        Me.lblServidor = New IntegraMenuUserC.uscLabel()
        CType(Me.errSQL, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'errSQL
        '
        Me.errSQL.ContainerControl = Me
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(154, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(302, 20)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "Amadeus Billing Management"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Location = New System.Drawing.Point(154, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(294, 54)
        Me.Label1.TabIndex = 36
        Me.Label1.Text = "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Copyright 1997-2016" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Amadeus Colombia se reserva todos los derechos"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(154, 71)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(151, 13)
        Me.Label3.TabIndex = 38
        Me.Label3.Text = "Configurar ABM Paso 1/2"
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Location = New System.Drawing.Point(147, 93)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(309, 155)
        Me.TabControl1.TabIndex = 39
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.pbSentencias)
        Me.TabPage2.Controls.Add(Me.Label4)
        Me.TabPage2.Controls.Add(Me.btnManual)
        Me.TabPage2.Controls.Add(Me.btnDesasitida)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(301, 129)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Sin MS SQL Server"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'pbSentencias
        '
        Me.pbSentencias.Location = New System.Drawing.Point(9, 97)
        Me.pbSentencias.Name = "pbSentencias"
        Me.pbSentencias.Size = New System.Drawing.Size(286, 23)
        Me.pbSentencias.TabIndex = 41
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(6, 18)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(69, 13)
        Me.Label4.TabIndex = 40
        Me.Label4.Text = "Instalación"
        '
        'btnManual
        '
        Me.btnManual.Location = New System.Drawing.Point(105, 62)
        Me.btnManual.Name = "btnManual"
        Me.btnManual.Size = New System.Drawing.Size(75, 23)
        Me.btnManual.TabIndex = 1
        Me.btnManual.Text = "Manual"
        Me.btnManual.UseVisualStyleBackColor = True
        '
        'btnDesasitida
        '
        Me.btnDesasitida.Location = New System.Drawing.Point(105, 34)
        Me.btnDesasitida.Name = "btnDesasitida"
        Me.btnDesasitida.Size = New System.Drawing.Size(75, 23)
        Me.btnDesasitida.TabIndex = 0
        Me.btnDesasitida.Text = "Desasistida"
        Me.btnDesasitida.UseVisualStyleBackColor = True
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.ckCliente)
        Me.TabPage1.Controls.Add(Me.ckIntegra)
        Me.TabPage1.Controls.Add(Me.Panel1)
        Me.TabPage1.Controls.Add(Me.btnCargarServidores)
        Me.TabPage1.Controls.Add(Me.pgbAct)
        Me.TabPage1.Controls.Add(Me.cboServer)
        Me.TabPage1.Controls.Add(Me.chkEnblanco)
        Me.TabPage1.Controls.Add(Me.txtPwd)
        Me.TabPage1.Controls.Add(Me.txtUser)
        Me.TabPage1.Controls.Add(Me.lblContraseña)
        Me.TabPage1.Controls.Add(Me.lblUSer)
        Me.TabPage1.Controls.Add(Me.lblServidor)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(301, 129)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Con MS SQL Server"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'ckCliente
        '
        Me.ckCliente.AutoSize = True
        Me.ckCliente.BackColor = System.Drawing.Color.Transparent
        Me.ckCliente.Location = New System.Drawing.Point(173, 54)
        Me.ckCliente.Name = "ckCliente"
        Me.ckCliente.Size = New System.Drawing.Size(82, 17)
        Me.ckCliente.TabIndex = 56
        Me.ckCliente.Text = "Solo Cliente"
        Me.ckCliente.UseVisualStyleBackColor = False
        '
        'ckIntegra
        '
        Me.ckIntegra.AutoSize = True
        Me.ckIntegra.BackColor = System.Drawing.Color.Transparent
        Me.ckIntegra.Location = New System.Drawing.Point(173, 32)
        Me.ckIntegra.Name = "ckIntegra"
        Me.ckIntegra.Size = New System.Drawing.Size(122, 17)
        Me.ckIntegra.TabIndex = 55
        Me.ckIntegra.Text = "Usuario Self Service"
        Me.ckIntegra.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.Controls.Add(Me.btnCancelar)
        Me.Panel1.Controls.Add(Me.btnCrear)
        Me.Panel1.Location = New System.Drawing.Point(146, 104)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(150, 21)
        Me.Panel1.TabIndex = 54
        '
        'btnCancelar
        '
        Me.btnCancelar.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnCancelar.Location = New System.Drawing.Point(0, 0)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(75, 21)
        Me.btnCancelar.TabIndex = 39
        Me.btnCancelar.Text = "&Cancelar"
        'Me.btnCancelar.UseVisualStyleBackColor = True
        '
        'btnCrear
        '
        Me.btnCrear.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnCrear.Location = New System.Drawing.Point(75, 0)
        Me.btnCrear.Name = "btnCrear"
        Me.btnCrear.Size = New System.Drawing.Size(75, 21)
        Me.btnCrear.TabIndex = 33
        Me.btnCrear.Text = "&Aceptar"
        Me.btnCrear.UseVisualStyleBackColor = True
        '
        'btnCargarServidores
        '
        Me.btnCargarServidores.Location = New System.Drawing.Point(270, 7)
        Me.btnCargarServidores.Name = "btnCargarServidores"
        Me.btnCargarServidores.Size = New System.Drawing.Size(26, 21)
        Me.btnCargarServidores.TabIndex = 52
        Me.btnCargarServidores.Text = "..."
        Me.btnCargarServidores.UseVisualStyleBackColor = True
        '
        'pgbAct
        '
        Me.pgbAct.Location = New System.Drawing.Point(5, 79)
        Me.pgbAct.Maximum = 30
        Me.pgbAct.Name = "pgbAct"
        Me.pgbAct.Size = New System.Drawing.Size(291, 19)
        Me.pgbAct.TabIndex = 51
        '
        'cboServer
        '
        Me.cboServer.DropDownHeight = 180
        Me.cboServer.DropDownWidth = 200
        Me.cboServer.FormattingEnabled = True
        Me.cboServer.IntegralHeight = False
        Me.cboServer.Location = New System.Drawing.Point(76, 7)
        Me.cboServer.Name = "cboServer"
        Me.cboServer.Size = New System.Drawing.Size(195, 21)
        Me.cboServer.TabIndex = 50
        '
        'chkEnblanco
        '
        Me.chkEnblanco.AutoSize = True
        Me.chkEnblanco.BackColor = System.Drawing.Color.Transparent
        Me.chkEnblanco.Location = New System.Drawing.Point(173, 55)
        Me.chkEnblanco.Name = "chkEnblanco"
        Me.chkEnblanco.Size = New System.Drawing.Size(130, 17)
        Me.chkEnblanco.TabIndex = 49
        Me.chkEnblanco.Text = "Contraseña en blanco"
        Me.chkEnblanco.UseVisualStyleBackColor = False
        Me.chkEnblanco.Visible = False
        '
        'txtPwd
        '
        Me.txtPwd.Location = New System.Drawing.Point(76, 55)
        Me.txtPwd.Name = "txtPwd"
        Me.txtPwd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPwd.Size = New System.Drawing.Size(88, 20)
        Me.txtPwd.TabIndex = 45
        '
        'txtUser
        '
        Me.txtUser.Location = New System.Drawing.Point(76, 31)
        Me.txtUser.Name = "txtUser"
        Me.txtUser.Size = New System.Drawing.Size(88, 20)
        Me.txtUser.TabIndex = 44
        Me.txtUser.Text = "sa"
        '
        'lblContraseña
        '
        Me.lblContraseña.BackColor = System.Drawing.Color.Transparent
        Me.lblContraseña.Location = New System.Drawing.Point(2, 55)
        Me.lblContraseña.Name = "lblContraseña"
        Me.lblContraseña.Size = New System.Drawing.Size(100, 20)
        Me.lblContraseña.TabIndex = 47
        Me.lblContraseña.Text = "Contraseña"
        '
        'lblUSer
        '
        Me.lblUSer.BackColor = System.Drawing.Color.Transparent
        Me.lblUSer.Location = New System.Drawing.Point(2, 31)
        Me.lblUSer.Name = "lblUSer"
        Me.lblUSer.Size = New System.Drawing.Size(100, 20)
        Me.lblUSer.TabIndex = 46
        Me.lblUSer.Text = "Usuario"
        '
        'lblServidor
        '
        Me.lblServidor.BackColor = System.Drawing.Color.Transparent
        Me.lblServidor.Location = New System.Drawing.Point(2, 7)
        Me.lblServidor.Name = "lblServidor"
        Me.lblServidor.Size = New System.Drawing.Size(100, 20)
        Me.lblServidor.TabIndex = 43
        Me.lblServidor.Text = "Servidor"
        '
        'frmConexSS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.IntegraConfiguration.My.Resources.Resources.welcome1
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(460, 251)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MaximumSize = New System.Drawing.Size(460, 251)
        Me.MinimumSize = New System.Drawing.Size(460, 251)
        Me.Name = "frmConexSS"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Configurar AITM 2.3 Paso 1/2"
        CType(Me.errSQL, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents errSQL As System.Windows.Forms.ErrorProvider
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnCancelar As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents btnCrear As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents btnCargarServidores As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents pgbAct As System.Windows.Forms.ProgressBar
    Friend WithEvents cboServer As System.Windows.Forms.ComboBox
    Friend WithEvents chkEnblanco As System.Windows.Forms.CheckBox
    Friend WithEvents txtPwd As System.Windows.Forms.TextBox
    Friend WithEvents txtUser As System.Windows.Forms.TextBox
    Friend WithEvents lblContraseña As System.Windows.Forms.Label
    Friend WithEvents lblUSer As System.Windows.Forms.Label
    Friend WithEvents lblServidor As System.Windows.Forms.Label
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents btnManual As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents btnDesasitida As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents pbSentencias As System.Windows.Forms.ProgressBar
    Friend WithEvents ckIntegra As System.Windows.Forms.CheckBox
    Public WithEvents ckCliente As System.Windows.Forms.CheckBox
End Class
