<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPaso2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPaso2))
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.txtMail = New System.Windows.Forms.TextBox()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.Label7 = New IntegraMenuUserC.uscLabel()
        Me.Label8 = New IntegraMenuUserC.uscLabel()
        Me.Label9 = New IntegraMenuUserC.uscLabel()
        Me.cboCiudad = New System.Windows.Forms.ComboBox()
        Me.Label10 = New IntegraMenuUserC.uscLabel()
        Me.txtOfficeID = New System.Windows.Forms.TextBox()
        Me.cmdAceptar = New IntegraMenuUserC.uscIntegraBoton(true)
        Me.txtWeb = New System.Windows.Forms.TextBox()
        Me.Label11 = New IntegraMenuUserC.uscLabel()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.txtIATA = New System.Windows.Forms.MaskedTextBox()
        Me.txtNIT = New System.Windows.Forms.MaskedTextBox()
        Me.txtMovil = New System.Windows.Forms.MaskedTextBox()
        Me.txtDireccion = New System.Windows.Forms.TextBox()
        Me.txtPostal = New System.Windows.Forms.MaskedTextBox()
        Me.Label12 = New IntegraMenuUserC.uscLabel()
        Me.rdbFEEsi = New System.Windows.Forms.RadioButton()
        Me.rdbFEEno = New System.Windows.Forms.RadioButton()
        Me.ChkOtraCiudad = New System.Windows.Forms.CheckBox()
        Me.Label13 = New IntegraMenuUserC.uscLabel()
        Me.Label14 = New IntegraMenuUserC.uscLabel()
        Me.txtCiudad = New System.Windows.Forms.TextBox()
        Me.txtCodDane = New System.Windows.Forms.TextBox()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.Button1 = New IntegraMenuUserC.uscIntegraBoton(true)
        Me.txtTelefono = New System.Windows.Forms.MaskedTextBox()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold)
        Me.Label1.Location = New System.Drawing.Point(209, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(187, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Nombre Oficial de la Compañía:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(211, 51)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(28, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "NIT:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(211, 74)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(55, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Dirección:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(211, 100)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(52, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Teléfono:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(211, 129)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(35, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Movil:"
        '
        'txtMail
        '
        Me.txtMail.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ErrorProvider1.SetError(Me.txtMail, "Dato Obligatorio")
        Me.txtMail.Location = New System.Drawing.Point(343, 164)
        Me.txtMail.MaxLength = 50
        Me.txtMail.Name = "txtMail"
        Me.txtMail.Size = New System.Drawing.Size(232, 20)
        Me.txtMail.TabIndex = 6
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(211, 161)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(36, 13)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "EMail:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(211, 192)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(75, 13)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "Código Postal:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(211, 314)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(70, 13)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Código IATA:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(211, 251)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(43, 13)
        Me.Label9.TabIndex = 16
        Me.Label9.Text = "Ciudad:"
        '
        'cboCiudad
        '
        Me.cboCiudad.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.cboCiudad.FormattingEnabled = True
        Me.cboCiudad.Location = New System.Drawing.Point(342, 251)
        Me.cboCiudad.Name = "cboCiudad"
        Me.cboCiudad.Size = New System.Drawing.Size(152, 21)
        Me.cboCiudad.TabIndex = 9
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(211, 349)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(105, 13)
        Me.Label10.TabIndex = 18
        Me.Label10.Text = "AMADEUS OfficeID:"
        '
        'txtOfficeID
        '
        Me.txtOfficeID.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ErrorProvider1.SetError(Me.txtOfficeID, "Dato Obligatorio")
        Me.txtOfficeID.Location = New System.Drawing.Point(342, 349)
        Me.txtOfficeID.MaxLength = 9
        Me.txtOfficeID.Name = "txtOfficeID"
        Me.txtOfficeID.Size = New System.Drawing.Size(233, 20)
        Me.txtOfficeID.TabIndex = 14
        '
        'cmdAceptar
        '
        Me.cmdAceptar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.cmdAceptar.Enabled = False
        Me.cmdAceptar.Location = New System.Drawing.Point(406, 393)
        Me.cmdAceptar.Name = "cmdAceptar"
        Me.cmdAceptar.Size = New System.Drawing.Size(75, 22)
        Me.cmdAceptar.TabIndex = 17
        Me.cmdAceptar.Text = "Aceptar"
        Me.cmdAceptar.UseVisualStyleBackColor = False
        Me.cmdAceptar.Visible = False
        '
        'txtWeb
        '
        Me.txtWeb.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.txtWeb.Location = New System.Drawing.Point(341, 226)
        Me.txtWeb.MaxLength = 50
        Me.txtWeb.Name = "txtWeb"
        Me.txtWeb.Size = New System.Drawing.Size(234, 20)
        Me.txtWeb.TabIndex = 8
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(210, 223)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(71, 13)
        Me.Label11.TabIndex = 21
        Me.Label11.Text = "Página WEB:"
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'txtIATA
        '
        Me.txtIATA.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ErrorProvider1.SetError(Me.txtIATA, "Dato Obligatorio")
        Me.txtIATA.Location = New System.Drawing.Point(342, 314)
        Me.txtIATA.Mask = "9999999"
        Me.txtIATA.Name = "txtIATA"
        Me.txtIATA.Size = New System.Drawing.Size(233, 20)
        Me.txtIATA.TabIndex = 13
        '
        'txtNIT
        '
        Me.txtNIT.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ErrorProvider1.SetError(Me.txtNIT, "Dato Obligatorio")
        Me.txtNIT.Location = New System.Drawing.Point(343, 51)
        Me.txtNIT.Mask = "9999999999"
        Me.txtNIT.Name = "txtNIT"
        Me.txtNIT.Size = New System.Drawing.Size(232, 20)
        Me.txtNIT.TabIndex = 2
        '
        'txtMovil
        '
        Me.txtMovil.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ErrorProvider1.SetError(Me.txtMovil, "Dato Obligatorio")
        Me.txtMovil.Location = New System.Drawing.Point(343, 133)
        Me.txtMovil.Mask = "9999999999"
        Me.txtMovil.Name = "txtMovil"
        Me.txtMovil.Size = New System.Drawing.Size(232, 20)
        Me.txtMovil.TabIndex = 5
        '
        'txtDireccion
        '
        Me.txtDireccion.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ErrorProvider1.SetError(Me.txtDireccion, "Dato Obligatorio")
        Me.txtDireccion.Location = New System.Drawing.Point(343, 77)
        Me.txtDireccion.MaxLength = 50
        Me.txtDireccion.Name = "txtDireccion"
        Me.txtDireccion.Size = New System.Drawing.Size(232, 20)
        Me.txtDireccion.TabIndex = 3
        '
        'txtPostal
        '
        Me.txtPostal.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.txtPostal.Location = New System.Drawing.Point(343, 192)
        Me.txtPostal.Mask = "9999999"
        Me.txtPostal.Name = "txtPostal"
        Me.txtPostal.Size = New System.Drawing.Size(232, 20)
        Me.txtPostal.TabIndex = 7
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(211, 375)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(125, 13)
        Me.Label12.TabIndex = 18
        Me.Label12.Text = "Maneja FEE por Agencia"
        '
        'rdbFEEsi
        '
        Me.rdbFEEsi.AutoSize = True
        Me.rdbFEEsi.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.rdbFEEsi.Location = New System.Drawing.Point(343, 370)
        Me.rdbFEEsi.Name = "rdbFEEsi"
        Me.rdbFEEsi.Size = New System.Drawing.Size(36, 17)
        Me.rdbFEEsi.TabIndex = 15
        Me.rdbFEEsi.TabStop = True
        Me.rdbFEEsi.Text = "Sí"
        Me.rdbFEEsi.UseVisualStyleBackColor = False
        '
        'rdbFEEno
        '
        Me.rdbFEEno.AutoSize = True
        Me.rdbFEEno.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.rdbFEEno.Checked = True
        Me.rdbFEEno.Location = New System.Drawing.Point(386, 370)
        Me.rdbFEEno.Name = "rdbFEEno"
        Me.rdbFEEno.Size = New System.Drawing.Size(39, 17)
        Me.rdbFEEno.TabIndex = 16
        Me.rdbFEEno.TabStop = True
        Me.rdbFEEno.Text = "No"
        Me.rdbFEEno.UseVisualStyleBackColor = False
        '
        'ChkOtraCiudad
        '
        Me.ChkOtraCiudad.AutoSize = True
        Me.ChkOtraCiudad.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.ChkOtraCiudad.Location = New System.Drawing.Point(501, 251)
        Me.ChkOtraCiudad.Name = "ChkOtraCiudad"
        Me.ChkOtraCiudad.Size = New System.Drawing.Size(46, 17)
        Me.ChkOtraCiudad.TabIndex = 10
        Me.ChkOtraCiudad.Text = "Otra"
        Me.ChkOtraCiudad.UseVisualStyleBackColor = False
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(211, 280)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(47, 13)
        Me.Label13.TabIndex = 16
        Me.Label13.Text = "Nombre:"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(447, 280)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(59, 13)
        Me.Label14.TabIndex = 16
        Me.Label14.Text = "Cod. IATA:"
        '
        'txtCiudad
        '
        Me.txtCiudad.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.txtCiudad.Enabled = False
        Me.txtCiudad.Location = New System.Drawing.Point(341, 280)
        Me.txtCiudad.Name = "txtCiudad"
        Me.txtCiudad.Size = New System.Drawing.Size(100, 20)
        Me.txtCiudad.TabIndex = 11
        '
        'txtCodDane
        '
        Me.txtCodDane.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.txtCodDane.Enabled = False
        Me.txtCodDane.Location = New System.Drawing.Point(514, 280)
        Me.txtCodDane.Name = "txtCodDane"
        Me.txtCodDane.Size = New System.Drawing.Size(61, 20)
        Me.txtCodDane.TabIndex = 12
        '
        'txtNombre
        '
        Me.ErrorProvider1.SetError(Me.txtNombre, "Dato Obligatorio")
        Me.txtNombre.Location = New System.Drawing.Point(212, 26)
        Me.txtNombre.MaxLength = 100
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.Size = New System.Drawing.Size(363, 20)
        Me.txtNombre.TabIndex = 22
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(487, 392)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 24
        Me.Button1.Text = "Aceptar"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'txtTelefono
        '
        Me.ErrorProvider1.SetError(Me.txtTelefono, "Dato Obligatorio")
        Me.txtTelefono.Location = New System.Drawing.Point(343, 104)
        Me.txtTelefono.Mask = "(999)000-0000"
        Me.txtTelefono.Name = "txtTelefono"
        Me.txtTelefono.Size = New System.Drawing.Size(232, 20)
        Me.txtTelefono.TabIndex = 25
        '
        'frmPaso2
        '
        Me.AcceptButton = Me.cmdAceptar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange
        Me.BackgroundImage = Global.IntegraConfiguration.My.Resources.Resources.welcome1
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(620, 448)
        Me.ControlBox = False
        Me.Controls.Add(Me.txtTelefono)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.txtNombre)
        Me.Controls.Add(Me.txtCodDane)
        Me.Controls.Add(Me.txtCiudad)
        Me.Controls.Add(Me.ChkOtraCiudad)
        Me.Controls.Add(Me.rdbFEEno)
        Me.Controls.Add(Me.rdbFEEsi)
        Me.Controls.Add(Me.txtPostal)
        Me.Controls.Add(Me.txtMovil)
        Me.Controls.Add(Me.txtNIT)
        Me.Controls.Add(Me.txtIATA)
        Me.Controls.Add(Me.txtWeb)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.cmdAceptar)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.txtOfficeID)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.cboCiudad)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtMail)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtDireccion)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPaso2"
        Me.Text = "Configuración Datos Agencia - Paso 2"
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtMail As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents cboCiudad As System.Windows.Forms.ComboBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtOfficeID As System.Windows.Forms.TextBox
    Friend WithEvents cmdAceptar As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents txtWeb As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents ErrorProvider1 As System.Windows.Forms.ErrorProvider
    Friend WithEvents txtIATA As System.Windows.Forms.MaskedTextBox
    Friend WithEvents txtNIT As System.Windows.Forms.MaskedTextBox
    Friend WithEvents txtMovil As System.Windows.Forms.MaskedTextBox
    Friend WithEvents txtPostal As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents ChkOtraCiudad As System.Windows.Forms.CheckBox
    Friend WithEvents rdbFEEno As System.Windows.Forms.RadioButton
    Friend WithEvents rdbFEEsi As System.Windows.Forms.RadioButton
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtDireccion As System.Windows.Forms.TextBox
    Friend WithEvents txtTelefono As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Button1 As IntegraMenuUserC.uscIntegraBoton
    Friend WithEvents txtNombre As System.Windows.Forms.TextBox
    Friend WithEvents txtCodDane As System.Windows.Forms.TextBox
    Friend WithEvents txtCiudad As System.Windows.Forms.TextBox
End Class
