Imports IntegraMenuUserC
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConex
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
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub
    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.chkEnblanco = New System.Windows.Forms.CheckBox()
        Me.txtPwd = New System.Windows.Forms.TextBox()
        Me.txtUser = New System.Windows.Forms.TextBox()
        Me.lblContraseña = New IntegraMenuUserC.uscLabel()
        Me.lblUSer = New IntegraMenuUserC.uscLabel()
        Me.lblServidor = New IntegraMenuUserC.uscLabel()
        Me.errSQL = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.cboServer = New System.Windows.Forms.ComboBox()
        Me.pgbAct = New System.Windows.Forms.ProgressBar()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnCancelar = New IntegraMenuUserC.uscIntegraBoton()
        Me.btnCrear = New IntegraMenuUserC.uscIntegraBoton()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.chkManeja = New System.Windows.Forms.CheckBox()
        Me.lblMensaje = New IntegraMenuUserC.uscLabel()
        Me.btncargar = New IntegraMenuUserC.uscIntegraBoton()
        CType(Me.errSQL, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'chkEnblanco
        '
        Me.chkEnblanco.AutoSize = True
        Me.chkEnblanco.BackColor = System.Drawing.Color.Transparent
        Me.chkEnblanco.Location = New System.Drawing.Point(437, 210)
        Me.chkEnblanco.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkEnblanco.Name = "chkEnblanco"
        Me.chkEnblanco.Size = New System.Drawing.Size(169, 21)
        Me.chkEnblanco.TabIndex = 4
        Me.chkEnblanco.Text = "Contraseña en blanco"
        Me.chkEnblanco.UseVisualStyleBackColor = False
        '
        'txtPwd
        '
        Me.txtPwd.Location = New System.Drawing.Point(304, 208)
        Me.txtPwd.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtPwd.Name = "txtPwd"
        Me.txtPwd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPwd.Size = New System.Drawing.Size(116, 22)
        Me.txtPwd.TabIndex = 3
        '
        'txtUser
        '
        Me.txtUser.Location = New System.Drawing.Point(304, 176)
        Me.txtUser.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtUser.Name = "txtUser"
        Me.txtUser.Size = New System.Drawing.Size(116, 22)
        Me.txtUser.TabIndex = 2
        Me.txtUser.Text = "sa"
        '
        'lblContraseña
        '
        Me.lblContraseña.BackColor = System.Drawing.Color.Transparent
        Me.lblContraseña.Location = New System.Drawing.Point(209, 210)
        Me.lblContraseña.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblContraseña.Name = "lblContraseña"
        Me.lblContraseña.Size = New System.Drawing.Size(91, 25)
        Me.lblContraseña.TabIndex = 31
        Me.lblContraseña.Text = "Contraseña"
        '
        'lblUSer
        '
        Me.lblUSer.BackColor = System.Drawing.Color.Transparent
        Me.lblUSer.Location = New System.Drawing.Point(209, 180)
        Me.lblUSer.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblUSer.Name = "lblUSer"
        Me.lblUSer.Size = New System.Drawing.Size(69, 25)
        Me.lblUSer.TabIndex = 30
        Me.lblUSer.Text = "Usuario"
        '
        'lblServidor
        '
        Me.lblServidor.BackColor = System.Drawing.Color.Transparent
        Me.lblServidor.Location = New System.Drawing.Point(209, 146)
        Me.lblServidor.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblServidor.Name = "lblServidor"
        Me.lblServidor.Size = New System.Drawing.Size(69, 25)
        Me.lblServidor.TabIndex = 26
        Me.lblServidor.Text = "Servidor"
        '
        'errSQL
        '
        Me.errSQL.ContainerControl = Me
        '
        'cboServer
        '
        Me.cboServer.DropDownHeight = 180
        Me.cboServer.DropDownWidth = 200
        Me.cboServer.FormattingEnabled = True
        Me.cboServer.IntegralHeight = False
        Me.cboServer.Location = New System.Drawing.Point(304, 143)
        Me.cboServer.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cboServer.Name = "cboServer"
        Me.cboServer.Size = New System.Drawing.Size(267, 24)
        Me.cboServer.TabIndex = 0
        '
        'pgbAct
        '
        Me.pgbAct.Location = New System.Drawing.Point(213, 272)
        Me.pgbAct.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pgbAct.Maximum = 30
        Me.pgbAct.Name = "pgbAct"
        Me.pgbAct.Size = New System.Drawing.Size(393, 23)
        Me.pgbAct.TabIndex = 35
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(205, 20)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(403, 25)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "Amadeus Finance Travel Management  Versión 2.3"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(209, 89)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(182, 17)
        Me.Label3.TabIndex = 38
        Me.Label3.Text = "Configurar Finance 2.3"
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Location = New System.Drawing.Point(209, 244)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(149, 25)
        Me.Label4.TabIndex = 31
        Me.Label4.Text = "Cadena de Conexión"
        Me.Label4.Visible = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.Controls.Add(Me.btnCancelar)
        Me.Panel1.Controls.Add(Me.btnCrear)
        Me.Panel1.Location = New System.Drawing.Point(407, 305)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(200, 26)
        Me.Panel1.TabIndex = 42
        '
        'btnCancelar
        '
        Me.btnCancelar.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnCancelar.Location = New System.Drawing.Point(0, 0)
        Me.btnCancelar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(100, 26)
        Me.btnCancelar.TabIndex = 7
        Me.btnCancelar.Text = "&Cancelar"
        Me.btnCancelar.UseVisualStyleBackColor = True
        '
        'btnCrear
        '
        Me.btnCrear.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnCrear.Location = New System.Drawing.Point(100, 0)
        Me.btnCrear.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnCrear.Name = "btnCrear"
        Me.btnCrear.Size = New System.Drawing.Size(100, 26)
        Me.btnCrear.TabIndex = 6
        Me.btnCrear.Text = "&Aceptar"
        Me.btnCrear.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Location = New System.Drawing.Point(209, 20)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(392, 66)
        Me.Label1.TabIndex = 44
        Me.Label1.Text = "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Copyright 1997-2016" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Amadeus Colombia se reserva todos los derechos"
        '
        'chkManeja
        '
        Me.chkManeja.AutoSize = True
        Me.chkManeja.BackColor = System.Drawing.Color.Transparent
        Me.chkManeja.Location = New System.Drawing.Point(213, 244)
        Me.chkManeja.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkManeja.Name = "chkManeja"
        Me.chkManeja.Size = New System.Drawing.Size(196, 21)
        Me.chkManeja.TabIndex = 5
        Me.chkManeja.Text = "¿Maneja Sucursal Online?"
        Me.chkManeja.UseVisualStyleBackColor = False
        '
        'lblMensaje
        '
        Me.lblMensaje.AutoSize = True
        Me.lblMensaje.BackColor = System.Drawing.Color.Transparent
        Me.lblMensaje.Location = New System.Drawing.Point(213, 127)
        Me.lblMensaje.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblMensaje.Name = "lblMensaje"
        Me.lblMensaje.Size = New System.Drawing.Size(0, 17)
        Me.lblMensaje.TabIndex = 46
        '
        'btncargar
        '
        Me.btncargar.Location = New System.Drawing.Point(577, 140)
        Me.btncargar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btncargar.Name = "btncargar"
        Me.btncargar.Size = New System.Drawing.Size(31, 28)
        Me.btncargar.TabIndex = 1
        Me.btncargar.Text = "..."
        Me.btncargar.UseVisualStyleBackColor = True
        '
        'frmConex
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.IntegraConfiguration.My.Resources.Resources.imagen_lili_3
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(627, 345)
        Me.Controls.Add(Me.btncargar)
        Me.Controls.Add(Me.lblMensaje)
        Me.Controls.Add(Me.chkManeja)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.pgbAct)
        Me.Controls.Add(Me.cboServer)
        Me.Controls.Add(Me.chkEnblanco)
        Me.Controls.Add(Me.txtPwd)
        Me.Controls.Add(Me.txtUser)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblContraseña)
        Me.Controls.Add(Me.lblUSer)
        Me.Controls.Add(Me.lblServidor)
        Me.Controls.Add(Me.Label1)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.MaximumSize = New System.Drawing.Size(627, 346)
        Me.MinimumSize = New System.Drawing.Size(613, 309)
        Me.Name = "frmConex"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Configurar AITM 2.3 Paso 1/2"
        CType(Me.errSQL,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel1.ResumeLayout(false)
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub
    Friend WithEvents chkEnblanco As System.Windows.Forms.CheckBox
    Friend WithEvents txtPwd As System.Windows.Forms.TextBox
    Friend WithEvents txtUser As System.Windows.Forms.TextBox
    Friend WithEvents lblContraseña As System.Windows.Forms.Label
    Friend WithEvents lblUSer As System.Windows.Forms.Label
    Friend WithEvents lblServidor As System.Windows.Forms.Label
    Friend WithEvents btnCrear As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents errSQL As System.Windows.Forms.ErrorProvider
    Friend WithEvents cboServer As System.Windows.Forms.ComboBox
    Friend WithEvents pgbAct As System.Windows.Forms.ProgressBar
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btnCancelar As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents chkManeja As System.Windows.Forms.CheckBox
    Friend WithEvents lblMensaje As System.Windows.Forms.Label
    Friend WithEvents btncargar As IntegraMenuUserC.uscIntegraBoton

End Class
