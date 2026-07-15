<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChangePassword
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
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.errP = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.pnlBotones = New System.Windows.Forms.Panel()
        Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
        Me.pnlOk = New System.Windows.Forms.Panel()
        Me.btnCancel = New IntegraMenuUserC.uscIntegraBoton()
        Me.lblPassOld = New IntegraMenuUserC.uscLabel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblRestore = New IntegraMenuUserC.uscLabel()
        Me.lblQuestion3 = New IntegraMenuUserC.uscLabel()
        Me.lblQuestion2 = New IntegraMenuUserC.uscLabel()
        Me.lblQuestion1 = New IntegraMenuUserC.uscLabel()
        Me.txtAnswer3 = New System.Windows.Forms.TextBox()
        Me.txtAnswer2 = New System.Windows.Forms.TextBox()
        Me.txtAnswer1 = New System.Windows.Forms.TextBox()
        Me.txtPassOld = New System.Windows.Forms.TextBox()
        Me.txtPassNewC = New System.Windows.Forms.TextBox()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.LblPassNewC = New IntegraMenuUserC.uscLabel()
        Me.lblPassNew = New IntegraMenuUserC.uscLabel()
        Me.txtPassNew = New System.Windows.Forms.TextBox()
        Me.pcbPowered = New System.Windows.Forms.PictureBox()
        Me.lblChange = New IntegraMenuUserC.uscLabel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.errP, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBotones.SuspendLayout()
        Me.pnlOk.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.pcbPowered, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(259, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(165, 13)
        Me.Label2.TabIndex = 100
        Me.Label2.Text = "ATIG - Finance  Versión 4.2"
        '
        'errP
        '
        Me.errP.ContainerControl = Me
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Location = New System.Drawing.Point(265, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(326, 26)
        Me.Label1.TabIndex = 100
        Me.Label1.Text = "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Copyright 1997-2016  ATIG Colombia se reserva todos los derechos"
        '
        'pnlBotones
        '
        Me.pnlBotones.Controls.Add(Me.cmdok)
        Me.pnlBotones.Controls.Add(Me.pnlOk)
        Me.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBotones.Location = New System.Drawing.Point(3, 315)
        Me.pnlBotones.Name = "pnlBotones"
        Me.pnlBotones.Size = New System.Drawing.Size(363, 29)
        Me.pnlBotones.TabIndex = 7
        '
        'cmdok
        '
        Me.cmdok.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
        Me.cmdok.Location = New System.Drawing.Point(227, 0)
        Me.cmdok.Name = "cmdok"
        Me.cmdok.Size = New System.Drawing.Size(67, 29)
        Me.cmdok.TabIndex = 7
        Me.cmdok.Text = "&Aceptar"
        Me.cmdok.UseVisualStyleBackColor = False
        '
        'pnlOk
        '
        Me.pnlOk.Controls.Add(Me.btnCancel)
        Me.pnlOk.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlOk.Location = New System.Drawing.Point(296, 0)
        Me.pnlOk.Name = "pnlOk"
        Me.pnlOk.Size = New System.Drawing.Size(67, 29)
        Me.pnlOk.TabIndex = 5
        '
        'btnCancel
        '
        Me.btnCancel.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
        Me.btnCancel.Location = New System.Drawing.Point(0, 0)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(67, 29)
        Me.btnCancel.TabIndex = 8
        Me.btnCancel.Text = "&Cancelar"
        Me.btnCancel.UseVisualStyleBackColor = False
        '
        'lblPassOld
        '
        Me.lblPassOld.AutoSize = True
        Me.lblPassOld.Location = New System.Drawing.Point(6, 17)
        Me.lblPassOld.Name = "lblPassOld"
        Me.lblPassOld.Size = New System.Drawing.Size(103, 13)
        Me.lblPassOld.TabIndex = 100
        Me.lblPassOld.Text = "Contraseña Anterior:"
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox1.Controls.Add(Me.lblRestore)
        Me.GroupBox1.Controls.Add(Me.lblQuestion3)
        Me.GroupBox1.Controls.Add(Me.lblQuestion2)
        Me.GroupBox1.Controls.Add(Me.lblQuestion1)
        Me.GroupBox1.Controls.Add(Me.txtAnswer3)
        Me.GroupBox1.Controls.Add(Me.txtAnswer2)
        Me.GroupBox1.Controls.Add(Me.txtAnswer1)
        Me.GroupBox1.Controls.Add(Me.txtPassOld)
        Me.GroupBox1.Controls.Add(Me.txtPassNewC)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.LblPassNewC)
        Me.GroupBox1.Controls.Add(Me.pnlBotones)
        Me.GroupBox1.Controls.Add(Me.lblPassOld)
        Me.GroupBox1.Controls.Add(Me.lblPassNew)
        Me.GroupBox1.Controls.Add(Me.txtPassNew)
        Me.GroupBox1.Location = New System.Drawing.Point(218, 93)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(369, 347)
        Me.GroupBox1.TabIndex = 100
        Me.GroupBox1.TabStop = False
        '
        'lblRestore
        '
        Me.lblRestore.AutoSize = True
        Me.lblRestore.BackColor = System.Drawing.Color.Transparent
        Me.lblRestore.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRestore.Location = New System.Drawing.Point(6, 16)
        Me.lblRestore.Name = "lblRestore"
        Me.lblRestore.Size = New System.Drawing.Size(134, 13)
        Me.lblRestore.TabIndex = 101
        Me.lblRestore.Text = "Restaurar Contraseña:"
        '
        'lblQuestion3
        '
        Me.lblQuestion3.AutoSize = True
        Me.lblQuestion3.Location = New System.Drawing.Point(7, 238)
        Me.lblQuestion3.Name = "lblQuestion3"
        Me.lblQuestion3.Size = New System.Drawing.Size(50, 13)
        Me.lblQuestion3.TabIndex = 100
        Me.lblQuestion3.Text = "Pregunta"
        '
        'lblQuestion2
        '
        Me.lblQuestion2.AutoSize = True
        Me.lblQuestion2.Location = New System.Drawing.Point(6, 166)
        Me.lblQuestion2.Name = "lblQuestion2"
        Me.lblQuestion2.Size = New System.Drawing.Size(50, 13)
        Me.lblQuestion2.TabIndex = 100
        Me.lblQuestion2.Text = "Pregunta"
        '
        'lblQuestion1
        '
        Me.lblQuestion1.AutoSize = True
        Me.lblQuestion1.Location = New System.Drawing.Point(6, 101)
        Me.lblQuestion1.Name = "lblQuestion1"
        Me.lblQuestion1.Size = New System.Drawing.Size(50, 13)
        Me.lblQuestion1.TabIndex = 100
        Me.lblQuestion1.Text = "Pregunta"
        '
        'txtAnswer3
        '
        Me.txtAnswer3.Location = New System.Drawing.Point(6, 279)
        Me.txtAnswer3.MaxLength = 50
        Me.txtAnswer3.Name = "txtAnswer3"
        Me.txtAnswer3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtAnswer3.Size = New System.Drawing.Size(345, 20)
        Me.txtAnswer3.TabIndex = 6
        '
        'txtAnswer2
        '
        Me.txtAnswer2.Location = New System.Drawing.Point(7, 205)
        Me.txtAnswer2.MaxLength = 50
        Me.txtAnswer2.Name = "txtAnswer2"
        Me.txtAnswer2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtAnswer2.Size = New System.Drawing.Size(347, 20)
        Me.txtAnswer2.TabIndex = 5
        '
        'txtAnswer1
        '
        Me.txtAnswer1.Location = New System.Drawing.Point(9, 138)
        Me.txtAnswer1.MaxLength = 50
        Me.txtAnswer1.Name = "txtAnswer1"
        Me.txtAnswer1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtAnswer1.Size = New System.Drawing.Size(345, 20)
        Me.txtAnswer1.TabIndex = 4
        '
        'txtPassOld
        '
        Me.txtPassOld.Location = New System.Drawing.Point(156, 14)
        Me.txtPassOld.MaxLength = 50
        Me.txtPassOld.Name = "txtPassOld"
        Me.txtPassOld.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassOld.Size = New System.Drawing.Size(201, 20)
        Me.txtPassOld.TabIndex = 1
        '
        'txtPassNewC
        '
        Me.txtPassNewC.Location = New System.Drawing.Point(157, 78)
        Me.txtPassNewC.MaxLength = 50
        Me.txtPassNewC.Name = "txtPassNewC"
        Me.txtPassNewC.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassNewC.Size = New System.Drawing.Size(201, 20)
        Me.txtPassNewC.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(7, 78)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(128, 13)
        Me.Label3.TabIndex = 100
        Me.Label3.Text = "Confirmacion Contraseña:"
        '
        'LblPassNewC
        '
        Me.LblPassNewC.AutoSize = True
        Me.LblPassNewC.Location = New System.Drawing.Point(7, 78)
        Me.LblPassNewC.Name = "LblPassNewC"
        Me.LblPassNewC.Size = New System.Drawing.Size(128, 13)
        Me.LblPassNewC.TabIndex = 100
        Me.LblPassNewC.Text = "Confirmacion Contraseña:"
        '
        'lblPassNew
        '
        Me.lblPassNew.AutoSize = True
        Me.lblPassNew.Location = New System.Drawing.Point(6, 52)
        Me.lblPassNew.Name = "lblPassNew"
        Me.lblPassNew.Size = New System.Drawing.Size(99, 13)
        Me.lblPassNew.TabIndex = 100
        Me.lblPassNew.Text = "Contraseña Nueva:"
        '
        'txtPassNew
        '
        Me.txtPassNew.Location = New System.Drawing.Point(156, 49)
        Me.txtPassNew.MaxLength = 50
        Me.txtPassNew.Name = "txtPassNew"
        Me.txtPassNew.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassNew.Size = New System.Drawing.Size(201, 20)
        Me.txtPassNew.TabIndex = 2
        '
        'pcbPowered
        '
        Me.pcbPowered.Image = Global.PUser.My.Resources.Resources.PoweredbyAmadeusWhite11
        Me.pcbPowered.Location = New System.Drawing.Point(467, 446)
        Me.pcbPowered.Name = "pcbPowered"
        Me.pcbPowered.Size = New System.Drawing.Size(141, 11)
        Me.pcbPowered.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbPowered.TabIndex = 30
        Me.pcbPowered.TabStop = False
        '
        'lblChange
        '
        Me.lblChange.AutoSize = True
        Me.lblChange.BackColor = System.Drawing.Color.Transparent
        Me.lblChange.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblChange.Location = New System.Drawing.Point(220, 75)
        Me.lblChange.Name = "lblChange"
        Me.lblChange.Size = New System.Drawing.Size(237, 13)
        Me.lblChange.TabIndex = 100
        Me.lblChange.Text = "Es necesario que cambie su contraseña."
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.PUser.My.Resources.Resources.logoAITM
        Me.PictureBox1.Location = New System.Drawing.Point(1, 129)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(217, 189)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 101
        Me.PictureBox1.TabStop = False
        '
        'frmChangePassword
        '
        Me.AccessibleRole = System.Windows.Forms.AccessibleRole.None
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(620, 469)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblChange)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.pcbPowered)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "frmChangePassword"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show
        Me.Text = "frmChangePassword"
        CType(Me.errP, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBotones.ResumeLayout(False)
        Me.pnlOk.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.pcbPowered, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout

End Sub
    Friend WithEvents errP As System.Windows.Forms.ErrorProvider
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents pnlBotones As System.Windows.Forms.Panel
    Friend WithEvents pnlOk As System.Windows.Forms.Panel
    Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents txtPassNew As System.Windows.Forms.TextBox
    Friend WithEvents pcbPowered As System.Windows.Forms.PictureBox
    Friend WithEvents txtPassOld As System.Windows.Forms.TextBox
    Friend WithEvents txtPassNewC As System.Windows.Forms.TextBox
    Friend WithEvents txtAnswer2 As Windows.Forms.TextBox
    Friend WithEvents txtAnswer1 As Windows.Forms.TextBox
    Friend WithEvents txtAnswer3 As Windows.Forms.TextBox
    Friend WithEvents btnCancel As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
    Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
    Friend WithEvents lblPassOld As IntegraMenuUserC.uscLabel
    Friend WithEvents lblPassNew As IntegraMenuUserC.uscLabel
    Friend WithEvents LblPassNewC As IntegraMenuUserC.uscLabel
    Friend WithEvents lblChange As IntegraMenuUserC.uscLabel
    Friend WithEvents lblQuestion3 As IntegraMenuUserC.uscLabel
    Friend WithEvents lblQuestion2 As IntegraMenuUserC.uscLabel
    Friend WithEvents lblQuestion1 As IntegraMenuUserC.uscLabel
    Friend WithEvents lblRestore As IntegraMenuUserC.uscLabel
    Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
    Friend WithEvents PictureBox1 As Windows.Forms.PictureBox
End Class
