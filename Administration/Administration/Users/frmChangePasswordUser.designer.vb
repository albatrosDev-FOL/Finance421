Namespace Administration
  <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
  Partial Class frmChangePasswordUser
        Inherits IntegraMenuUserC.ucIntegraBase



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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChangePasswordUser))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lblQuestion3 = New IntegraMenuUserC.uscLabel()
        Me.lblQuestion2 = New IntegraMenuUserC.uscLabel()
        Me.lblQuestion1 = New IntegraMenuUserC.uscLabel()
        Me.txtAnswer3 = New System.Windows.Forms.TextBox()
        Me.txtAnswer2 = New System.Windows.Forms.TextBox()
        Me.txtAnswer1 = New System.Windows.Forms.TextBox()
        Me.txtPassOld = New System.Windows.Forms.TextBox()
        Me.txtPassNewC = New System.Windows.Forms.TextBox()
        Me.LblPassNewC = New IntegraMenuUserC.uscLabel()
        Me.pnlBotones = New System.Windows.Forms.Panel()
        Me.pnlOk = New System.Windows.Forms.Panel()
        Me.cmdok = New IntegraMenuUserC.uscIntegraBoton()
        Me.lblPassOld = New IntegraMenuUserC.uscLabel()
        Me.lblPassNew = New IntegraMenuUserC.uscLabel()
        Me.txtPassNew = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout
        Me.pnlBotones.SuspendLayout
        Me.pnlOk.SuspendLayout
        Me.SuspendLayout
        '
        'imageList1
        '
        Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"),System.Windows.Forms.ImageListStreamer)
        Me.imageList1.Images.SetKeyName(0, "add.png")
        Me.imageList1.Images.SetKeyName(1, "back.png")
        Me.imageList1.Images.SetKeyName(2, "cancel.png")
        Me.imageList1.Images.SetKeyName(3, "delete.png")
        Me.imageList1.Images.SetKeyName(4, "edit.png")
        Me.imageList1.Images.SetKeyName(5, "i.png")
        Me.imageList1.Images.SetKeyName(6, "next.png")
        Me.imageList1.Images.SetKeyName(7, "play.png")
        Me.imageList1.Images.SetKeyName(8, "save.png")
        Me.imageList1.Images.SetKeyName(9, "search.png")
        Me.imageList1.Images.SetKeyName(10, "settings.png")
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox1.Controls.Add(Me.lblQuestion3)
        Me.GroupBox1.Controls.Add(Me.lblQuestion2)
        Me.GroupBox1.Controls.Add(Me.lblQuestion1)
        Me.GroupBox1.Controls.Add(Me.txtAnswer3)
        Me.GroupBox1.Controls.Add(Me.txtAnswer2)
        Me.GroupBox1.Controls.Add(Me.txtAnswer1)
        Me.GroupBox1.Controls.Add(Me.txtPassOld)
        Me.GroupBox1.Controls.Add(Me.txtPassNewC)
        Me.GroupBox1.Controls.Add(Me.LblPassNewC)
        Me.GroupBox1.Controls.Add(Me.pnlBotones)
        Me.GroupBox1.Controls.Add(Me.lblPassOld)
        Me.GroupBox1.Controls.Add(Me.lblPassNew)
        Me.GroupBox1.Controls.Add(Me.txtPassNew)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Location = New System.Drawing.Point(0, 59)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.GroupBox1.Size = New System.Drawing.Size(1014, 701)
        Me.GroupBox1.TabIndex = 101
        Me.GroupBox1.TabStop = false
        '
        'lblQuestion3
        '
        Me.lblQuestion3.AutoSize = true
        Me.lblQuestion3.Location = New System.Drawing.Point(17, 426)
        Me.lblQuestion3.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblQuestion3.Name = "lblQuestion3"
        Me.lblQuestion3.Size = New System.Drawing.Size(100, 26)
        Me.lblQuestion3.TabIndex = 100
        Me.lblQuestion3.Text = "Pregunta"
        '
        'lblQuestion2
        '
        Me.lblQuestion2.AutoSize = true
        Me.lblQuestion2.Location = New System.Drawing.Point(17, 328)
        Me.lblQuestion2.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblQuestion2.Name = "lblQuestion2"
        Me.lblQuestion2.Size = New System.Drawing.Size(100, 26)
        Me.lblQuestion2.TabIndex = 100
        Me.lblQuestion2.Text = "Pregunta"
        '
        'lblQuestion1
        '
        Me.lblQuestion1.AutoSize = true
        Me.lblQuestion1.Location = New System.Drawing.Point(13, 210)
        Me.lblQuestion1.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblQuestion1.Name = "lblQuestion1"
        Me.lblQuestion1.Size = New System.Drawing.Size(100, 26)
        Me.lblQuestion1.TabIndex = 100
        Me.lblQuestion1.Text = "Pregunta"
        '
        'txtAnswer3
        '
        Me.txtAnswer3.Location = New System.Drawing.Point(13, 478)
        Me.txtAnswer3.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtAnswer3.MaxLength = 50
        Me.txtAnswer3.Name = "txtAnswer3"
        Me.txtAnswer3.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtAnswer3.Size = New System.Drawing.Size(923, 32)
        Me.txtAnswer3.TabIndex = 6
        '
        'txtAnswer2
        '
        Me.txtAnswer2.Location = New System.Drawing.Point(17, 386)
        Me.txtAnswer2.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtAnswer2.MaxLength = 50
        Me.txtAnswer2.Name = "txtAnswer2"
        Me.txtAnswer2.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtAnswer2.Size = New System.Drawing.Size(923, 32)
        Me.txtAnswer2.TabIndex = 5
        '
        'txtAnswer1
        '
        Me.txtAnswer1.Location = New System.Drawing.Point(13, 262)
        Me.txtAnswer1.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtAnswer1.MaxLength = 50
        Me.txtAnswer1.Name = "txtAnswer1"
        Me.txtAnswer1.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtAnswer1.Size = New System.Drawing.Size(923, 32)
        Me.txtAnswer1.TabIndex = 4
        '
        'txtPassOld
        '
        Me.txtPassOld.Location = New System.Drawing.Point(511, 34)
        Me.txtPassOld.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtPassOld.MaxLength = 50
        Me.txtPassOld.Name = "txtPassOld"
        Me.txtPassOld.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassOld.Size = New System.Drawing.Size(431, 32)
        Me.txtPassOld.TabIndex = 1
        '
        'txtPassNewC
        '
        Me.txtPassNewC.Location = New System.Drawing.Point(511, 144)
        Me.txtPassNewC.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtPassNewC.MaxLength = 50
        Me.txtPassNewC.Name = "txtPassNewC"
        Me.txtPassNewC.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassNewC.Size = New System.Drawing.Size(431, 32)
        Me.txtPassNewC.TabIndex = 3
        '
        'LblPassNewC
        '
        Me.LblPassNewC.AutoSize = true
        Me.LblPassNewC.Location = New System.Drawing.Point(13, 148)
        Me.LblPassNewC.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.LblPassNewC.Name = "LblPassNewC"
        Me.LblPassNewC.Size = New System.Drawing.Size(265, 26)
        Me.LblPassNewC.TabIndex = 100
        Me.LblPassNewC.Text = "Confirmacion Contraseña:"
        '
        'pnlBotones
        '
        Me.pnlBotones.Controls.Add(Me.pnlOk)
        Me.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBotones.Location = New System.Drawing.Point(7, 637)
        Me.pnlBotones.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.pnlBotones.Name = "pnlBotones"
        Me.pnlBotones.Size = New System.Drawing.Size(1000, 58)
        Me.pnlBotones.TabIndex = 7
        '
        'pnlOk
        '
        Me.pnlOk.Controls.Add(Me.cmdok)
        Me.pnlOk.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlOk.Location = New System.Drawing.Point(855, 0)
        Me.pnlOk.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.pnlOk.Name = "pnlOk"
        Me.pnlOk.Size = New System.Drawing.Size(145, 58)
        Me.pnlOk.TabIndex = 5
        '
        'cmdok
        '
        Me.cmdok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmdok.Location = New System.Drawing.Point(0, 0)
        Me.cmdok.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.cmdok.Name = "cmdok"
        Me.cmdok.Size = New System.Drawing.Size(145, 58)
        Me.cmdok.TabIndex = 7
        Me.cmdok.Text = "&Aceptar"
        '
        'lblPassOld
        '
        Me.lblPassOld.AutoSize = true
        Me.lblPassOld.Location = New System.Drawing.Point(13, 34)
        Me.lblPassOld.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblPassOld.Name = "lblPassOld"
        Me.lblPassOld.Size = New System.Drawing.Size(212, 26)
        Me.lblPassOld.TabIndex = 100
        Me.lblPassOld.Text = "Contraseña Anterior:"
        '
        'lblPassNew
        '
        Me.lblPassNew.AutoSize = true
        Me.lblPassNew.Location = New System.Drawing.Point(13, 92)
        Me.lblPassNew.Margin = New System.Windows.Forms.Padding(7, 0, 7, 0)
        Me.lblPassNew.Name = "lblPassNew"
        Me.lblPassNew.Size = New System.Drawing.Size(199, 26)
        Me.lblPassNew.TabIndex = 100
        Me.lblPassNew.Text = "Contraseña Nueva:"
        '
        'txtPassNew
        '
        Me.txtPassNew.Location = New System.Drawing.Point(511, 92)
        Me.txtPassNew.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.txtPassNew.MaxLength = 50
        Me.txtPassNew.Name = "txtPassNew"
        Me.txtPassNew.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassNew.Size = New System.Drawing.Size(431, 32)
        Me.txtPassNew.TabIndex = 2
        '
        'frmChangePasswordUser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.GroupBox1)
        Me.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.Name = "frmChangePasswordUser"
        Me.Size = New System.Drawing.Size(1014, 760)
        Me.Controls.SetChildIndex(Me.GroupBox1, 0)
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.pnlBotones.ResumeLayout(false)
        Me.pnlOk.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub

        Friend WithEvents GroupBox1 As Windows.Forms.GroupBox
        Friend WithEvents txtAnswer3 As Windows.Forms.TextBox
        Friend WithEvents txtAnswer2 As Windows.Forms.TextBox
        Friend WithEvents txtAnswer1 As Windows.Forms.TextBox
        Friend WithEvents txtPassOld As Windows.Forms.TextBox
        Friend WithEvents txtPassNewC As Windows.Forms.TextBox
        Friend WithEvents pnlBotones As Windows.Forms.Panel
        Friend WithEvents pnlOk As Windows.Forms.Panel
        Friend WithEvents cmdok As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtPassNew As Windows.Forms.TextBox
        Friend WithEvents lblQuestion3 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblQuestion2 As IntegraMenuUserC.uscLabel
        Friend WithEvents lblQuestion1 As IntegraMenuUserC.uscLabel
        Friend WithEvents LblPassNewC As IntegraMenuUserC.uscLabel
        Friend WithEvents lblPassOld As IntegraMenuUserC.uscLabel
        Friend WithEvents lblPassNew As IntegraMenuUserC.uscLabel
    End Class
End Namespace

