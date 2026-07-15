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
        Me.btnCrear = New IntegraMenuUserC.uscIntegraBoton()
        Me.errSQL = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.pgbAct = New System.Windows.Forms.ProgressBar()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.btnCancelar = New IntegraMenuUserC.uscIntegraBoton()
        Me.btnCargarServidores = New IntegraMenuUserC.uscIntegraBoton()
        Me.cboServer = New System.Windows.Forms.ComboBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.errSQL, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'chkEnblanco
        '
        Me.chkEnblanco.AutoSize = True
        Me.chkEnblanco.BackColor = System.Drawing.Color.Transparent
        Me.chkEnblanco.Location = New System.Drawing.Point(330, 174)
        Me.chkEnblanco.Name = "chkEnblanco"
        Me.chkEnblanco.Size = New System.Drawing.Size(130, 17)
        Me.chkEnblanco.TabIndex = 32
        Me.chkEnblanco.Text = "Contraseña en blanco"
        Me.chkEnblanco.UseVisualStyleBackColor = False
        '
        'txtPwd
        '
        Me.txtPwd.Location = New System.Drawing.Point(228, 171)
        Me.txtPwd.Name = "txtPwd"
        Me.txtPwd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPwd.Size = New System.Drawing.Size(88, 20)
        Me.txtPwd.TabIndex = 29
        '
        'txtUser
        '
        Me.txtUser.Location = New System.Drawing.Point(228, 147)
        Me.txtUser.Name = "txtUser"
        Me.txtUser.Size = New System.Drawing.Size(88, 20)
        Me.txtUser.TabIndex = 28
        Me.txtUser.Text = "sa"
        '
        'lblContraseña
        '
        Me.lblContraseña.AutoSize = True
        Me.lblContraseña.BackColor = System.Drawing.Color.Transparent
        Me.lblContraseña.Location = New System.Drawing.Point(167, 171)
        Me.lblContraseña.Name = "lblContraseña"
        Me.lblContraseña.Size = New System.Drawing.Size(61, 13)
        Me.lblContraseña.TabIndex = 31
        Me.lblContraseña.Text = "Contraseña"
        '
        'lblUSer
        '
        Me.lblUSer.AutoSize = True
        Me.lblUSer.BackColor = System.Drawing.Color.Transparent
        Me.lblUSer.Location = New System.Drawing.Point(167, 147)
        Me.lblUSer.Name = "lblUSer"
        Me.lblUSer.Size = New System.Drawing.Size(43, 13)
        Me.lblUSer.TabIndex = 30
        Me.lblUSer.Text = "Usuario"
        '
        'lblServidor
        '
        Me.lblServidor.AutoSize = True
        Me.lblServidor.BackColor = System.Drawing.Color.Transparent
        Me.lblServidor.Location = New System.Drawing.Point(167, 123)
        Me.lblServidor.Name = "lblServidor"
        Me.lblServidor.Size = New System.Drawing.Size(46, 13)
        Me.lblServidor.TabIndex = 26
        Me.lblServidor.Text = "Servidor"
        '
        'btnCrear
        '
        Me.btnCrear.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCrear.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
        Me.btnCrear.Location = New System.Drawing.Point(304, 224)
        Me.btnCrear.Name = "btnCrear"
        Me.btnCrear.Size = New System.Drawing.Size(75, 23)
        Me.btnCrear.TabIndex = 33
        Me.btnCrear.Text = "&Aceptar"
        Me.btnCrear.UseVisualStyleBackColor = True
        '
        'errSQL
        '
        Me.errSQL.ContainerControl = Me
        '
        'pgbAct
        '
        Me.pgbAct.Location = New System.Drawing.Point(169, 199)
        Me.pgbAct.Maximum = 17
        Me.pgbAct.Name = "pgbAct"
        Me.pgbAct.Size = New System.Drawing.Size(291, 19)
        Me.pgbAct.TabIndex = 35
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(166, 15)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(165, 13)
        Me.Label2.TabIndex = 37
        Me.Label2.Text = "ATIG - Finance  Versión 4.2"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Location = New System.Drawing.Point(166, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(176, 39)
        Me.Label1.TabIndex = 36
        Me.Label1.Text = "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Copyright 1997-2016 " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "ATIG se reserva todos los derechos"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(167, 98)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(205, 13)
        Me.Label3.TabIndex = 38
        Me.Label3.Text = "Configurar Conexiones Finance 4.2.1"
        '
        'btnCancelar
        '
        Me.btnCancelar.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
        Me.btnCancelar.Location = New System.Drawing.Point(385, 224)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(75, 23)
        Me.btnCancelar.TabIndex = 39
        Me.btnCancelar.Text = "&Cancelar"
        Me.btnCancelar.UseVisualStyleBackColor = True
        '
        'btnCargarServidores
        '
        Me.btnCargarServidores.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
        Me.btnCargarServidores.Location = New System.Drawing.Point(434, 120)
        Me.btnCargarServidores.Name = "btnCargarServidores"
        Me.btnCargarServidores.Size = New System.Drawing.Size(26, 21)
        Me.btnCargarServidores.TabIndex = 42
        Me.btnCargarServidores.Text = "..."
        Me.btnCargarServidores.UseVisualStyleBackColor = True
        '
        'cboServer
        '
        Me.cboServer.DropDownHeight = 180
        Me.cboServer.DropDownWidth = 200
        Me.cboServer.FormattingEnabled = True
        Me.cboServer.IntegralHeight = False
        Me.cboServer.Location = New System.Drawing.Point(228, 121)
        Me.cboServer.Name = "cboServer"
        Me.cboServer.Size = New System.Drawing.Size(200, 21)
        Me.cboServer.TabIndex = 41
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.PUser.My.Resources.Resources.logoAITM
        Me.PictureBox1.Location = New System.Drawing.Point(2, 36)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(164, 157)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 43
        Me.PictureBox1.TabStop = False
        '
        'frmConex
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(471, 251)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.btnCargarServidores)
        Me.Controls.Add(Me.cboServer)
        Me.Controls.Add(Me.btnCancelar)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.pgbAct)
        Me.Controls.Add(Me.btnCrear)
        Me.Controls.Add(Me.chkEnblanco)
        Me.Controls.Add(Me.txtPwd)
        Me.Controls.Add(Me.txtUser)
        Me.Controls.Add(Me.lblContraseña)
        Me.Controls.Add(Me.lblUSer)
        Me.Controls.Add(Me.lblServidor)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MaximumSize = New System.Drawing.Size(490, 251)
        Me.MinimumSize = New System.Drawing.Size(460, 251)
        Me.Name = "frmConex"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Configurar ATIG  15.9.28307.770 built by: D15.9 Paso 1/2"
        CType(Me.errSQL, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout

End Sub
    Friend WithEvents chkEnblanco As System.Windows.Forms.CheckBox
    Friend WithEvents txtPwd As System.Windows.Forms.TextBox
    Friend WithEvents txtUser As System.Windows.Forms.TextBox
    Friend WithEvents btnCrear As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents errSQL As System.Windows.Forms.ErrorProvider
    Friend WithEvents pgbAct As System.Windows.Forms.ProgressBar
    Friend WithEvents btnCancelar As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents btnCargarServidores As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents cboServer As System.Windows.Forms.ComboBox
    Friend WithEvents lblContraseña As IntegraMenuUserC.uscLabel
    Friend WithEvents lblUSer As IntegraMenuUserC.uscLabel
    Friend WithEvents lblServidor As IntegraMenuUserC.uscLabel
    Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
    Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
    Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
    Friend WithEvents PictureBox1 As Windows.Forms.PictureBox
End Class
