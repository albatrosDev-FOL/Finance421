Namespace Backoffice
    Public Class UserControlThirdPartyBasicData
        Inherits System.Windows.Forms.UserControl

#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()

            'This call is required by the Windows Form Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

        End Sub

        'UserControl overrides dispose to clean up the component list.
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
        Friend WithEvents lblDocumentType As System.Windows.Forms.Label
        Friend WithEvents lstDocumentType As System.Windows.Forms.ComboBox
        Friend WithEvents lblTaxPayerType As System.Windows.Forms.Label
        Friend WithEvents lstTaxPayerType As System.Windows.Forms.ComboBox
        Friend WithEvents txtPOBox As System.Windows.Forms.TextBox
        Friend WithEvents lblPOBox As System.Windows.Forms.Label
        Friend WithEvents lblfax As System.Windows.Forms.Label
        Friend WithEvents txtFax As System.Windows.Forms.TextBox
        Friend WithEvents lblPhone As System.Windows.Forms.Label
        Friend WithEvents txtPhone As System.Windows.Forms.TextBox
        Friend WithEvents txtMobile As System.Windows.Forms.TextBox
        Friend WithEvents lblDocumentNumber As System.Windows.Forms.Label
        Friend WithEvents lblAddress As System.Windows.Forms.Label
        Friend WithEvents txtAddress As System.Windows.Forms.TextBox
        Friend WithEvents txtDocumentNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblCity As System.Windows.Forms.Label
        Friend WithEvents lblName As System.Windows.Forms.Label
        Friend WithEvents lblMobile As System.Windows.Forms.Label
        Friend WithEvents lblEmail As System.Windows.Forms.Label
        Friend WithEvents lstCity As System.Windows.Forms.ComboBox
        Friend WithEvents txtEmail As System.Windows.Forms.TextBox
        Friend WithEvents txtFirstName As System.Windows.Forms.TextBox
        Friend WithEvents txtLastName As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents txtCodeDANE As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents lsNaturaleza As System.Windows.Forms.ComboBox
        Friend WithEvents txtActividad As System.Windows.Forms.TextBox
        public WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents cmdSearchActividad As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents lblCodeDANE As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.lblDocumentType = New IntegraMenuUserC.uscLabel()
            Me.lstDocumentType = New System.Windows.Forms.ComboBox()
            Me.lblTaxPayerType = New IntegraMenuUserC.uscLabel()
            Me.lstTaxPayerType = New System.Windows.Forms.ComboBox()
            Me.txtPOBox = New System.Windows.Forms.TextBox()
            Me.lblPOBox = New IntegraMenuUserC.uscLabel()
            Me.lblfax = New IntegraMenuUserC.uscLabel()
            Me.txtFax = New System.Windows.Forms.TextBox()
            Me.lblPhone = New IntegraMenuUserC.uscLabel()
            Me.txtPhone = New System.Windows.Forms.TextBox()
            Me.txtFirstName = New System.Windows.Forms.TextBox()
            Me.txtMobile = New System.Windows.Forms.TextBox()
            Me.lblDocumentNumber = New IntegraMenuUserC.uscLabel()
            Me.lblAddress = New IntegraMenuUserC.uscLabel()
            Me.txtAddress = New System.Windows.Forms.TextBox()
            Me.txtDocumentNumber = New System.Windows.Forms.TextBox()
            Me.lblCity = New IntegraMenuUserC.uscLabel()
            Me.lblName = New IntegraMenuUserC.uscLabel()
            Me.lblMobile = New IntegraMenuUserC.uscLabel()
            Me.lblEmail = New IntegraMenuUserC.uscLabel()
            Me.lstCity = New System.Windows.Forms.ComboBox()
            Me.txtEmail = New System.Windows.Forms.TextBox()
            Me.txtLastName = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtCodeDANE = New System.Windows.Forms.TextBox()
            Me.lblCodeDANE = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.lsNaturaleza = New System.Windows.Forms.ComboBox()
            Me.txtActividad = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.cmdSearchActividad = New IntegraMenuUserC.uscIntegraBoton()
            Me.SuspendLayout()
            '
            'lblDocumentType
            '
            Me.lblDocumentType.AutoSize = True
            Me.lblDocumentType.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDocumentType.Location = New System.Drawing.Point(8, 3)
            Me.lblDocumentType.Name = "lblDocumentType"
            Me.lblDocumentType.Size = New System.Drawing.Size(104, 13)
            Me.lblDocumentType.TabIndex = 111
            Me.lblDocumentType.Text = "Tipo de Documento:"
            Me.lblDocumentType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lstDocumentType
            '
            Me.lstDocumentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.lstDocumentType.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lstDocumentType.Location = New System.Drawing.Point(173, 3)
            Me.lstDocumentType.Name = "lstDocumentType"
            Me.lstDocumentType.Size = New System.Drawing.Size(152, 21)
            Me.lstDocumentType.TabIndex = 0
            '
            'lblTaxPayerType
            '
            Me.lblTaxPayerType.AutoSize = True
            Me.lblTaxPayerType.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTaxPayerType.Location = New System.Drawing.Point(9, 319)
            Me.lblTaxPayerType.Name = "lblTaxPayerType"
            Me.lblTaxPayerType.Size = New System.Drawing.Size(114, 13)
            Me.lblTaxPayerType.TabIndex = 109
            Me.lblTaxPayerType.Text = "Tipo de Contribuyente:"
            Me.lblTaxPayerType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lstTaxPayerType
            '
            Me.lstTaxPayerType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.lstTaxPayerType.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lstTaxPayerType.Location = New System.Drawing.Point(174, 319)
            Me.lstTaxPayerType.Name = "lstTaxPayerType"
            Me.lstTaxPayerType.Size = New System.Drawing.Size(152, 21)
            Me.lstTaxPayerType.TabIndex = 12
            '
            'txtPOBox
            '
            Me.txtPOBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtPOBox.Location = New System.Drawing.Point(174, 290)
            Me.txtPOBox.Name = "txtPOBox"
            Me.txtPOBox.Size = New System.Drawing.Size(152, 20)
            Me.txtPOBox.TabIndex = 10
            '
            'lblPOBox
            '
            Me.lblPOBox.AutoSize = True
            Me.lblPOBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPOBox.Location = New System.Drawing.Point(9, 290)
            Me.lblPOBox.Name = "lblPOBox"
            Me.lblPOBox.Size = New System.Drawing.Size(85, 13)
            Me.lblPOBox.TabIndex = 107
            Me.lblPOBox.Text = "Apartado Postal:"
            Me.lblPOBox.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblfax
            '
            Me.lblfax.AutoSize = True
            Me.lblfax.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblfax.Location = New System.Drawing.Point(12, 178)
            Me.lblfax.Name = "lblfax"
            Me.lblfax.Size = New System.Drawing.Size(27, 13)
            Me.lblfax.TabIndex = 106
            Me.lblfax.Text = "Fax:"
            Me.lblfax.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'txtFax
            '
            Me.txtFax.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtFax.Location = New System.Drawing.Point(174, 178)
            Me.txtFax.Name = "txtFax"
            Me.txtFax.Size = New System.Drawing.Size(152, 20)
            Me.txtFax.TabIndex = 6
            '
            'lblPhone
            '
            Me.lblPhone.AutoSize = True
            Me.lblPhone.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPhone.Location = New System.Drawing.Point(9, 145)
            Me.lblPhone.Name = "lblPhone"
            Me.lblPhone.Size = New System.Drawing.Size(52, 13)
            Me.lblPhone.TabIndex = 91
            Me.lblPhone.Text = "Teléfono:"
            Me.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'txtPhone
            '
            Me.txtPhone.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtPhone.Location = New System.Drawing.Point(174, 149)
            Me.txtPhone.Name = "txtPhone"
            Me.txtPhone.Size = New System.Drawing.Size(152, 20)
            Me.txtPhone.TabIndex = 5
            '
            'txtFirstName
            '
            Me.txtFirstName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtFirstName.Location = New System.Drawing.Point(173, 61)
            Me.txtFirstName.Name = "txtFirstName"
            Me.txtFirstName.Size = New System.Drawing.Size(208, 20)
            Me.txtFirstName.TabIndex = 2
            '
            'txtMobile
            '
            Me.txtMobile.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtMobile.Location = New System.Drawing.Point(174, 234)
            Me.txtMobile.Name = "txtMobile"
            Me.txtMobile.Size = New System.Drawing.Size(152, 20)
            Me.txtMobile.TabIndex = 8
            '
            'lblDocumentNumber
            '
            Me.lblDocumentNumber.AutoSize = True
            Me.lblDocumentNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDocumentNumber.Location = New System.Drawing.Point(8, 33)
            Me.lblDocumentNumber.Name = "lblDocumentNumber"
            Me.lblDocumentNumber.Size = New System.Drawing.Size(120, 13)
            Me.lblDocumentNumber.TabIndex = 90
            Me.lblDocumentNumber.Text = "Número de Documento:"
            Me.lblDocumentNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblAddress
            '
            Me.lblAddress.AutoSize = True
            Me.lblAddress.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblAddress.Location = New System.Drawing.Point(9, 206)
            Me.lblAddress.Name = "lblAddress"
            Me.lblAddress.Size = New System.Drawing.Size(55, 13)
            Me.lblAddress.TabIndex = 100
            Me.lblAddress.Text = "Dirección:"
            Me.lblAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'txtAddress
            '
            Me.txtAddress.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtAddress.Location = New System.Drawing.Point(174, 206)
            Me.txtAddress.Name = "txtAddress"
            Me.txtAddress.Size = New System.Drawing.Size(152, 20)
            Me.txtAddress.TabIndex = 7
            '
            'txtDocumentNumber
            '
            Me.txtDocumentNumber.Enabled = False
            Me.txtDocumentNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtDocumentNumber.Location = New System.Drawing.Point(173, 33)
            Me.txtDocumentNumber.MaxLength = 15
            Me.txtDocumentNumber.Name = "txtDocumentNumber"
            Me.txtDocumentNumber.Size = New System.Drawing.Size(152, 20)
            Me.txtDocumentNumber.TabIndex = 1
            '
            'lblCity
            '
            Me.lblCity.AutoSize = True
            Me.lblCity.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblCity.Location = New System.Drawing.Point(9, 117)
            Me.lblCity.Name = "lblCity"
            Me.lblCity.Size = New System.Drawing.Size(43, 13)
            Me.lblCity.TabIndex = 92
            Me.lblCity.Text = "Ciudad:"
            Me.lblCity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblName
            '
            Me.lblName.AutoSize = True
            Me.lblName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblName.Location = New System.Drawing.Point(8, 61)
            Me.lblName.Name = "lblName"
            Me.lblName.Size = New System.Drawing.Size(47, 13)
            Me.lblName.TabIndex = 93
            Me.lblName.Text = "Nombre:"
            Me.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblMobile
            '
            Me.lblMobile.AutoSize = True
            Me.lblMobile.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblMobile.Location = New System.Drawing.Point(9, 234)
            Me.lblMobile.Name = "lblMobile"
            Me.lblMobile.Size = New System.Drawing.Size(76, 13)
            Me.lblMobile.TabIndex = 102
            Me.lblMobile.Text = "Teléfono móvil"
            Me.lblMobile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblEmail
            '
            Me.lblEmail.AutoSize = True
            Me.lblEmail.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblEmail.Location = New System.Drawing.Point(9, 262)
            Me.lblEmail.Name = "lblEmail"
            Me.lblEmail.Size = New System.Drawing.Size(38, 13)
            Me.lblEmail.TabIndex = 104
            Me.lblEmail.Text = "E-mail:"
            Me.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lstCity
            '
            Me.lstCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.lstCity.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lstCity.Location = New System.Drawing.Point(174, 117)
            Me.lstCity.Name = "lstCity"
            Me.lstCity.Size = New System.Drawing.Size(152, 21)
            Me.lstCity.TabIndex = 4
            '
            'txtEmail
            '
            Me.txtEmail.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtEmail.Location = New System.Drawing.Point(174, 262)
            Me.txtEmail.Name = "txtEmail"
            Me.txtEmail.Size = New System.Drawing.Size(152, 20)
            Me.txtEmail.TabIndex = 9
            '
            'txtLastName
            '
            Me.txtLastName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtLastName.Location = New System.Drawing.Point(173, 89)
            Me.txtLastName.Name = "txtLastName"
            Me.txtLastName.Size = New System.Drawing.Size(208, 20)
            Me.txtLastName.TabIndex = 3
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label1.Location = New System.Drawing.Point(8, 89)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(47, 13)
            Me.Label1.TabIndex = 113
            Me.Label1.Text = "Apellido:"
            Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'txtCodeDANE
            '
            Me.txtCodeDANE.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtCodeDANE.Location = New System.Drawing.Point(174, 347)
            Me.txtCodeDANE.Name = "txtCodeDANE"
            Me.txtCodeDANE.Size = New System.Drawing.Size(152, 20)
            Me.txtCodeDANE.TabIndex = 11
            '
            'lblCodeDANE
            '
            Me.lblCodeDANE.AutoSize = True
            Me.lblCodeDANE.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblCodeDANE.Location = New System.Drawing.Point(9, 347)
            Me.lblCodeDANE.Name = "lblCodeDANE"
            Me.lblCodeDANE.Size = New System.Drawing.Size(120, 13)
            Me.lblCodeDANE.TabIndex = 115
            Me.lblCodeDANE.Text = "Código Dpto. Municipio:"
            Me.lblCodeDANE.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label2.Location = New System.Drawing.Point(9, 378)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(102, 13)
            Me.Label2.TabIndex = 117
            Me.Label2.Text = "Naturaleza Jurídica:"
            Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lsNaturaleza
            '
            Me.lsNaturaleza.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.lsNaturaleza.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lsNaturaleza.ItemHeight = 13
            Me.lsNaturaleza.Items.AddRange(New Object() {"Jurídica", "Natural"})
            Me.lsNaturaleza.Location = New System.Drawing.Point(176, 376)
            Me.lsNaturaleza.Name = "lsNaturaleza"
            Me.lsNaturaleza.Size = New System.Drawing.Size(152, 21)
            Me.lsNaturaleza.TabIndex = 116
            '
            'txtActividad
            '
            Me.txtActividad.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtActividad.Location = New System.Drawing.Point(177, 407)
            Me.txtActividad.Name = "txtActividad"
            Me.txtActividad.Size = New System.Drawing.Size(150, 20)
            Me.txtActividad.TabIndex = 13
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label3.Location = New System.Drawing.Point(9, 407)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(110, 13)
            Me.Label3.TabIndex = 119
            Me.Label3.Text = "Actividad Económica:"
            Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'cmdSearchActividad
            '
            Me.cmdSearchActividad.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdSearchActividad.Location = New System.Drawing.Point(338, 402)
            Me.cmdSearchActividad.Name = "cmdSearchActividad"
            Me.cmdSearchActividad.Size = New System.Drawing.Size(24, 23)
            Me.cmdSearchActividad.TabIndex = 14
            Me.cmdSearchActividad.Text = "..."
            '
            'UserControlThirdPartyBasicData
            '
            Me.Controls.Add(Me.cmdSearchActividad)
            Me.Controls.Add(Me.txtActividad)
            Me.Controls.Add(Me.Label3)
            Me.Controls.Add(Me.Label2)
            Me.Controls.Add(Me.lsNaturaleza)
            Me.Controls.Add(Me.txtCodeDANE)
            Me.Controls.Add(Me.lblCodeDANE)
            Me.Controls.Add(Me.txtLastName)
            Me.Controls.Add(Me.Label1)
            Me.Controls.Add(Me.lblDocumentType)
            Me.Controls.Add(Me.lstDocumentType)
            Me.Controls.Add(Me.lblTaxPayerType)
            Me.Controls.Add(Me.lstTaxPayerType)
            Me.Controls.Add(Me.txtPOBox)
            Me.Controls.Add(Me.lblPOBox)
            Me.Controls.Add(Me.lblfax)
            Me.Controls.Add(Me.txtFax)
            Me.Controls.Add(Me.lblPhone)
            Me.Controls.Add(Me.txtPhone)
            Me.Controls.Add(Me.txtFirstName)
            Me.Controls.Add(Me.txtMobile)
            Me.Controls.Add(Me.lblDocumentNumber)
            Me.Controls.Add(Me.lblAddress)
            Me.Controls.Add(Me.txtAddress)
            Me.Controls.Add(Me.txtDocumentNumber)
            Me.Controls.Add(Me.lblCity)
            Me.Controls.Add(Me.lblName)
            Me.Controls.Add(Me.lblMobile)
            Me.Controls.Add(Me.lblEmail)
            Me.Controls.Add(Me.lstCity)
            Me.Controls.Add(Me.txtEmail)
            Me.Name = "UserControlThirdPartyBasicData"
            Me.Size = New System.Drawing.Size(402, 455)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Public Event txtDocumentNumberLeave(ByVal sender As System.Object, ByVal e As System.EventArgs)

        Private Sub txtDocumentNumber_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDocumentNumber.Leave
            RaiseEvent txtDocumentNumberLeave(sender, e)
        End Sub


        Private Sub txtDocumentNumber_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDocumentNumber.LostFocus
            'txtDocumentNumber.Text = Format(Val(txtDocumentNumber.Text), "############")
        End Sub

        Private Sub txtDocumentNumber_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtDocumentNumber.TextChanged

        End Sub



        Private Sub UserControlThirdPartyBasicData_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        End Sub
    End Class
End Namespace

