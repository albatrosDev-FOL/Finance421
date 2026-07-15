Imports System.Configuration
Imports System.Linq
Imports System.Text.RegularExpressions
Imports AmadeusApi
Imports DB_Component_V2
Namespace Backoffice
    Public Class UserControlThirdPartyBasicDataCustomer
        Inherits System.Windows.Forms.UserControl

        Private objParameters As Collection
        Private isCustomer As Boolean = False
        Public WithEvents LabelTypeSupp As IntegraMenuUserC.uscLabel
        Public WithEvents ComboBoxTypeSupplier As ComboBox
        Private isSupplier As Boolean = False
        Public WithEvents UscLabelTypeReg As IntegraMenuUserC.uscLabel
        Public WithEvents ComboBoxTypeReg As ComboBox
        Public WithEvents TextBoxContact As TextBox
        Public WithEvents UscLabelContact As IntegraMenuUserC.uscLabel
        Public WithEvents lblSubCliente As IntegraMenuUserC.uscLabel
        Public WithEvents txtCodigoSubCliente As TextBox
        Private SupplierHidden As Boolean = False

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
        Public WithEvents lblDocumentType As IntegraMenuUserC.uscLabel
        Public WithEvents lstDocumentType As System.Windows.Forms.ComboBox
        Public WithEvents lblTaxPayerType As IntegraMenuUserC.uscLabel
        Public WithEvents lstTaxPayerType As System.Windows.Forms.ComboBox
        Public WithEvents txtPOBox As System.Windows.Forms.TextBox
        Public WithEvents lblPOBox As IntegraMenuUserC.uscLabel
        Public WithEvents lblfax As IntegraMenuUserC.uscLabel
        Public WithEvents txtFax As System.Windows.Forms.TextBox
        Public WithEvents lblPhone As IntegraMenuUserC.uscLabel
        Public WithEvents txtPhone As System.Windows.Forms.TextBox
        Public WithEvents txtMobile As System.Windows.Forms.TextBox
        Public WithEvents lblDocumentNumber As IntegraMenuUserC.uscLabel
        Public WithEvents lblAddress As IntegraMenuUserC.uscLabel
        Public WithEvents txtAddress As System.Windows.Forms.TextBox
        Public WithEvents txtDocumentNumber As System.Windows.Forms.TextBox
        Public WithEvents lblCity As IntegraMenuUserC.uscLabel
        Public WithEvents lblName As IntegraMenuUserC.uscLabel
        Public WithEvents lblMobile As IntegraMenuUserC.uscLabel
        Public WithEvents lblEmail As IntegraMenuUserC.uscLabel
        Public WithEvents lstCity As System.Windows.Forms.ComboBox
        Public WithEvents txtEmail As System.Windows.Forms.TextBox
        Public WithEvents txtFirstName As System.Windows.Forms.TextBox
        Public WithEvents txtLastName As System.Windows.Forms.TextBox
        Public WithEvents LabelLastName As IntegraMenuUserC.uscLabel
        Public WithEvents txtCodeDANE As System.Windows.Forms.TextBox
        Public WithEvents lstCountry As System.Windows.Forms.ComboBox
        Public WithEvents lblCountry As IntegraMenuUserC.uscLabel
        Public WithEvents cmdSearchActividad As IntegraMenuUserC.uscIntegraBoton
        Public WithEvents txtActividad As System.Windows.Forms.TextBox
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents LabelNat As IntegraMenuUserC.uscLabel
        Public WithEvents lsNaturaleza As System.Windows.Forms.ComboBox
        Friend WithEvents LabelDV As IntegraMenuUserC.uscLabel
        Public WithEvents TextBoxDV As TextBox
        Public WithEvents LabelFE As IntegraMenuUserC.uscLabel
        Public WithEvents ComboBoxElectronicBill As ComboBox
        Public WithEvents LblMailAlt As IntegraMenuUserC.uscLabel
        Public WithEvents TextBoxEmailAlt As TextBox
        Public WithEvents lblCodeDANE As IntegraMenuUserC.uscLabel

        Public Property IsCustomer1 As Boolean
            Get
                Return isCustomer
            End Get
            Set(value As Boolean)
                isCustomer = value
            End Set
        End Property

        Public Property IsSupplier1 As Boolean
            Get
                Return isSupplier
            End Get
            Set(value As Boolean)
                isSupplier = value
            End Set
        End Property

        Public Property SupplierHidden1 As Boolean
            Get
                Return SupplierHidden
            End Get
            Set(value As Boolean)
                SupplierHidden = value
            End Set
        End Property

        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Me.lstDocumentType = New System.Windows.Forms.ComboBox()
            Me.lstTaxPayerType = New System.Windows.Forms.ComboBox()
            Me.txtPOBox = New System.Windows.Forms.TextBox()
            Me.txtFax = New System.Windows.Forms.TextBox()
            Me.txtPhone = New System.Windows.Forms.TextBox()
            Me.txtFirstName = New System.Windows.Forms.TextBox()
            Me.txtMobile = New System.Windows.Forms.TextBox()
            Me.txtAddress = New System.Windows.Forms.TextBox()
            Me.txtDocumentNumber = New System.Windows.Forms.TextBox()
            Me.lstCity = New System.Windows.Forms.ComboBox()
            Me.txtEmail = New System.Windows.Forms.TextBox()
            Me.txtLastName = New System.Windows.Forms.TextBox()
            Me.txtCodeDANE = New System.Windows.Forms.TextBox()
            Me.lstCountry = New System.Windows.Forms.ComboBox()
            Me.txtActividad = New System.Windows.Forms.TextBox()
            Me.lsNaturaleza = New System.Windows.Forms.ComboBox()
            Me.TextBoxDV = New System.Windows.Forms.TextBox()
            Me.ComboBoxElectronicBill = New System.Windows.Forms.ComboBox()
            Me.TextBoxEmailAlt = New System.Windows.Forms.TextBox()
            Me.ComboBoxTypeSupplier = New System.Windows.Forms.ComboBox()
            Me.ComboBoxTypeReg = New System.Windows.Forms.ComboBox()
            Me.TextBoxContact = New System.Windows.Forms.TextBox()
            Me.txtCodigoSubCliente = New System.Windows.Forms.TextBox()
            Me.lblSubCliente = New IntegraMenuUserC.uscLabel()
            Me.UscLabelContact = New IntegraMenuUserC.uscLabel()
            Me.UscLabelTypeReg = New IntegraMenuUserC.uscLabel()
            Me.LabelTypeSupp = New IntegraMenuUserC.uscLabel()
            Me.LblMailAlt = New IntegraMenuUserC.uscLabel()
            Me.LabelFE = New IntegraMenuUserC.uscLabel()
            Me.LabelDV = New IntegraMenuUserC.uscLabel()
            Me.cmdSearchActividad = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.LabelNat = New IntegraMenuUserC.uscLabel()
            Me.lblCountry = New IntegraMenuUserC.uscLabel()
            Me.lblCodeDANE = New IntegraMenuUserC.uscLabel()
            Me.LabelLastName = New IntegraMenuUserC.uscLabel()
            Me.lblDocumentType = New IntegraMenuUserC.uscLabel()
            Me.lblTaxPayerType = New IntegraMenuUserC.uscLabel()
            Me.lblPOBox = New IntegraMenuUserC.uscLabel()
            Me.lblfax = New IntegraMenuUserC.uscLabel()
            Me.lblPhone = New IntegraMenuUserC.uscLabel()
            Me.lblDocumentNumber = New IntegraMenuUserC.uscLabel()
            Me.lblAddress = New IntegraMenuUserC.uscLabel()
            Me.lblCity = New IntegraMenuUserC.uscLabel()
            Me.lblName = New IntegraMenuUserC.uscLabel()
            Me.lblMobile = New IntegraMenuUserC.uscLabel()
            Me.lblEmail = New IntegraMenuUserC.uscLabel()
            Me.SuspendLayout()
            '
            'lstDocumentType
            '
            Me.lstDocumentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.lstDocumentType.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lstDocumentType.Location = New System.Drawing.Point(146, 67)
            Me.lstDocumentType.Name = "lstDocumentType"
            Me.lstDocumentType.Size = New System.Drawing.Size(376, 21)
            Me.lstDocumentType.TabIndex = 3
            '
            'lstTaxPayerType
            '
            Me.lstTaxPayerType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.lstTaxPayerType.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lstTaxPayerType.ItemHeight = 13
            Me.lstTaxPayerType.Location = New System.Drawing.Point(146, 372)
            Me.lstTaxPayerType.Name = "lstTaxPayerType"
            Me.lstTaxPayerType.Size = New System.Drawing.Size(376, 21)
            Me.lstTaxPayerType.TabIndex = 14
            '
            'txtPOBox
            '
            Me.txtPOBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtPOBox.Location = New System.Drawing.Point(146, 347)
            Me.txtPOBox.Name = "txtPOBox"
            Me.txtPOBox.Size = New System.Drawing.Size(380, 20)
            Me.txtPOBox.TabIndex = 13
            '
            'txtFax
            '
            Me.txtFax.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtFax.Location = New System.Drawing.Point(146, 221)
            Me.txtFax.Name = "txtFax"
            Me.txtFax.Size = New System.Drawing.Size(380, 20)
            Me.txtFax.TabIndex = 8
            '
            'txtPhone
            '
            Me.txtPhone.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtPhone.Location = New System.Drawing.Point(146, 196)
            Me.txtPhone.Name = "txtPhone"
            Me.txtPhone.Size = New System.Drawing.Size(380, 20)
            Me.txtPhone.TabIndex = 7
            '
            'txtFirstName
            '
            Me.txtFirstName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtFirstName.Location = New System.Drawing.Point(146, 144)
            Me.txtFirstName.Name = "txtFirstName"
            Me.txtFirstName.Size = New System.Drawing.Size(380, 20)
            Me.txtFirstName.TabIndex = 5
            '
            'txtMobile
            '
            Me.txtMobile.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtMobile.Location = New System.Drawing.Point(146, 272)
            Me.txtMobile.Name = "txtMobile"
            Me.txtMobile.Size = New System.Drawing.Size(380, 20)
            Me.txtMobile.TabIndex = 10
            '
            'txtAddress
            '
            Me.txtAddress.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtAddress.Location = New System.Drawing.Point(146, 246)
            Me.txtAddress.Name = "txtAddress"
            Me.txtAddress.Size = New System.Drawing.Size(380, 20)
            Me.txtAddress.TabIndex = 9
            '
            'txtDocumentNumber
            '
            Me.txtDocumentNumber.Enabled = False
            Me.txtDocumentNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtDocumentNumber.Location = New System.Drawing.Point(146, 94)
            Me.txtDocumentNumber.MaxLength = 15
            Me.txtDocumentNumber.Name = "txtDocumentNumber"
            Me.txtDocumentNumber.Size = New System.Drawing.Size(155, 20)
            Me.txtDocumentNumber.TabIndex = 4
            '
            'lstCity
            '
            Me.lstCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.lstCity.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lstCity.Location = New System.Drawing.Point(146, 424)
            Me.lstCity.Name = "lstCity"
            Me.lstCity.Size = New System.Drawing.Size(376, 21)
            Me.lstCity.TabIndex = 16
            '
            'txtEmail
            '
            Me.txtEmail.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtEmail.Location = New System.Drawing.Point(146, 297)
            Me.txtEmail.Name = "txtEmail"
            Me.txtEmail.Size = New System.Drawing.Size(380, 20)
            Me.txtEmail.TabIndex = 11
            '
            'txtLastName
            '
            Me.txtLastName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtLastName.Location = New System.Drawing.Point(146, 170)
            Me.txtLastName.Name = "txtLastName"
            Me.txtLastName.Size = New System.Drawing.Size(380, 20)
            Me.txtLastName.TabIndex = 6
            '
            'txtCodeDANE
            '
            Me.txtCodeDANE.Enabled = False
            Me.txtCodeDANE.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtCodeDANE.Location = New System.Drawing.Point(146, 451)
            Me.txtCodeDANE.MaxLength = 5
            Me.txtCodeDANE.Name = "txtCodeDANE"
            Me.txtCodeDANE.Size = New System.Drawing.Size(235, 20)
            Me.txtCodeDANE.TabIndex = 17
            '
            'lstCountry
            '
            Me.lstCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.lstCountry.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lstCountry.FormattingEnabled = True
            Me.lstCountry.ItemHeight = 13
            Me.lstCountry.Location = New System.Drawing.Point(146, 398)
            Me.lstCountry.Name = "lstCountry"
            Me.lstCountry.Size = New System.Drawing.Size(376, 21)
            Me.lstCountry.TabIndex = 15
            '
            'txtActividad
            '
            Me.txtActividad.Enabled = False
            Me.txtActividad.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtActividad.Location = New System.Drawing.Point(146, 476)
            Me.txtActividad.Name = "txtActividad"
            Me.txtActividad.Size = New System.Drawing.Size(336, 20)
            Me.txtActividad.TabIndex = 18
            '
            'lsNaturaleza
            '
            Me.lsNaturaleza.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.lsNaturaleza.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lsNaturaleza.ItemHeight = 13
            Me.lsNaturaleza.Items.AddRange(New Object() {"Jurídica", "Natural"})
            Me.lsNaturaleza.Location = New System.Drawing.Point(146, 40)
            Me.lsNaturaleza.Name = "lsNaturaleza"
            Me.lsNaturaleza.Size = New System.Drawing.Size(376, 21)
            Me.lsNaturaleza.TabIndex = 2
            '
            'TextBoxDV
            '
            Me.TextBoxDV.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.TextBoxDV.Location = New System.Drawing.Point(331, 94)
            Me.TextBoxDV.Name = "TextBoxDV"
            Me.TextBoxDV.Size = New System.Drawing.Size(34, 20)
            Me.TextBoxDV.TabIndex = 3
            '
            'ComboBoxElectronicBill
            '
            Me.ComboBoxElectronicBill.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxElectronicBill.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.ComboBoxElectronicBill.ItemHeight = 13
            Me.ComboBoxElectronicBill.Location = New System.Drawing.Point(146, 508)
            Me.ComboBoxElectronicBill.Name = "ComboBoxElectronicBill"
            Me.ComboBoxElectronicBill.Size = New System.Drawing.Size(376, 21)
            Me.ComboBoxElectronicBill.TabIndex = 20
            '
            'TextBoxEmailAlt
            '
            Me.TextBoxEmailAlt.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.TextBoxEmailAlt.Location = New System.Drawing.Point(146, 322)
            Me.TextBoxEmailAlt.Name = "TextBoxEmailAlt"
            Me.TextBoxEmailAlt.Size = New System.Drawing.Size(380, 20)
            Me.TextBoxEmailAlt.TabIndex = 12
            '
            'ComboBoxTypeSupplier
            '
            Me.ComboBoxTypeSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxTypeSupplier.Enabled = False
            Me.ComboBoxTypeSupplier.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!)
            Me.ComboBoxTypeSupplier.FormattingEnabled = True
            Me.ComboBoxTypeSupplier.Location = New System.Drawing.Point(146, 12)
            Me.ComboBoxTypeSupplier.Name = "ComboBoxTypeSupplier"
            Me.ComboBoxTypeSupplier.Size = New System.Drawing.Size(376, 21)
            Me.ComboBoxTypeSupplier.TabIndex = 1
            Me.ComboBoxTypeSupplier.Visible = False
            '
            'ComboBoxTypeReg
            '
            Me.ComboBoxTypeReg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBoxTypeReg.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.ComboBoxTypeReg.ItemHeight = 13
            Me.ComboBoxTypeReg.Location = New System.Drawing.Point(146, 535)
            Me.ComboBoxTypeReg.Name = "ComboBoxTypeReg"
            Me.ComboBoxTypeReg.Size = New System.Drawing.Size(376, 21)
            Me.ComboBoxTypeReg.TabIndex = 132
            '
            'TextBoxContact
            '
            Me.TextBoxContact.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.TextBoxContact.Location = New System.Drawing.Point(146, 562)
            Me.TextBoxContact.Name = "TextBoxContact"
            Me.TextBoxContact.Size = New System.Drawing.Size(380, 20)
            Me.TextBoxContact.TabIndex = 134
            '
            'txtCodigoSubCliente
            '
            Me.txtCodigoSubCliente.Enabled = False
            Me.txtCodigoSubCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.txtCodigoSubCliente.Location = New System.Drawing.Point(146, 119)
            Me.txtCodigoSubCliente.MaxLength = 3
            Me.txtCodigoSubCliente.Name = "txtCodigoSubCliente"
            Me.txtCodigoSubCliente.Size = New System.Drawing.Size(380, 20)
            Me.txtCodigoSubCliente.TabIndex = 137
            '
            'lblSubCliente
            '
            Me.lblSubCliente.AutoSize = True
            Me.lblSubCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblSubCliente.Location = New System.Drawing.Point(12, 122)
            Me.lblSubCliente.Name = "lblSubCliente"
            Me.lblSubCliente.Size = New System.Drawing.Size(96, 13)
            Me.lblSubCliente.TabIndex = 136
            Me.lblSubCliente.Text = "Código Subcliente:"
            Me.lblSubCliente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'UscLabelContact
            '
            Me.UscLabelContact.AutoSize = True
            Me.UscLabelContact.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.UscLabelContact.Location = New System.Drawing.Point(12, 562)
            Me.UscLabelContact.Name = "UscLabelContact"
            Me.UscLabelContact.Size = New System.Drawing.Size(53, 13)
            Me.UscLabelContact.TabIndex = 135
            Me.UscLabelContact.Text = "Contacto:"
            Me.UscLabelContact.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'UscLabelTypeReg
            '
            Me.UscLabelTypeReg.AutoSize = True
            Me.UscLabelTypeReg.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.UscLabelTypeReg.Location = New System.Drawing.Point(12, 538)
            Me.UscLabelTypeReg.Name = "UscLabelTypeReg"
            Me.UscLabelTypeReg.Size = New System.Drawing.Size(91, 13)
            Me.UscLabelTypeReg.TabIndex = 133
            Me.UscLabelTypeReg.Text = "Tipo de Regimen:"
            Me.UscLabelTypeReg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'LabelTypeSupp
            '
            Me.LabelTypeSupp.AutoSize = True
            Me.LabelTypeSupp.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!)
            Me.LabelTypeSupp.Location = New System.Drawing.Point(12, 15)
            Me.LabelTypeSupp.Name = "LabelTypeSupp"
            Me.LabelTypeSupp.Size = New System.Drawing.Size(80, 13)
            Me.LabelTypeSupp.TabIndex = 131
            Me.LabelTypeSupp.Text = "Tipo Proveedor"
            Me.LabelTypeSupp.Visible = False
            '
            'LblMailAlt
            '
            Me.LblMailAlt.AutoSize = True
            Me.LblMailAlt.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.LblMailAlt.Location = New System.Drawing.Point(12, 324)
            Me.LblMailAlt.Name = "LblMailAlt"
            Me.LblMailAlt.Size = New System.Drawing.Size(77, 13)
            Me.LblMailAlt.TabIndex = 130
            Me.LblMailAlt.Text = "Correo Alterno:"
            Me.LblMailAlt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'LabelFE
            '
            Me.LabelFE.AutoSize = True
            Me.LabelFE.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.LabelFE.Location = New System.Drawing.Point(12, 513)
            Me.LabelFE.Name = "LabelFE"
            Me.LabelFE.Size = New System.Drawing.Size(131, 13)
            Me.LabelFE.TabIndex = 127
            Me.LabelFE.Text = "Factura Electrónicamente:"
            Me.LabelFE.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'LabelDV
            '
            Me.LabelDV.AutoSize = True
            Me.LabelDV.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.LabelDV.Location = New System.Drawing.Point(310, 97)
            Me.LabelDV.Name = "LabelDV"
            Me.LabelDV.Size = New System.Drawing.Size(10, 13)
            Me.LabelDV.TabIndex = 125
            Me.LabelDV.Text = "-"
            '
            'cmdSearchActividad
            '
            Me.cmdSearchActividad.BackColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(152, Byte), Integer))
            Me.cmdSearchActividad.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.cmdSearchActividad.Location = New System.Drawing.Point(488, 470)
            Me.cmdSearchActividad.Name = "cmdSearchActividad"
            Me.cmdSearchActividad.Size = New System.Drawing.Size(34, 34)
            Me.cmdSearchActividad.TabIndex = 19
            Me.cmdSearchActividad.Text = "..."
            Me.cmdSearchActividad.UseVisualStyleBackColor = False
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Label3.Location = New System.Drawing.Point(12, 481)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(114, 13)
            Me.Label3.TabIndex = 124
            Me.Label3.Text = "Act. Económica DIAN:"
            Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'LabelNat
            '
            Me.LabelNat.AutoSize = True
            Me.LabelNat.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.LabelNat.Location = New System.Drawing.Point(12, 42)
            Me.LabelNat.Name = "LabelNat"
            Me.LabelNat.Size = New System.Drawing.Size(102, 13)
            Me.LabelNat.TabIndex = 122
            Me.LabelNat.Text = "Naturaleza Jurídica:"
            Me.LabelNat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblCountry
            '
            Me.lblCountry.AutoSize = True
            Me.lblCountry.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblCountry.Location = New System.Drawing.Point(12, 403)
            Me.lblCountry.Name = "lblCountry"
            Me.lblCountry.Size = New System.Drawing.Size(32, 13)
            Me.lblCountry.TabIndex = 117
            Me.lblCountry.Text = "País:"
            Me.lblCountry.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblCodeDANE
            '
            Me.lblCodeDANE.AutoSize = True
            Me.lblCodeDANE.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblCodeDANE.Location = New System.Drawing.Point(12, 454)
            Me.lblCodeDANE.Name = "lblCodeDANE"
            Me.lblCodeDANE.Size = New System.Drawing.Size(120, 13)
            Me.lblCodeDANE.TabIndex = 115
            Me.lblCodeDANE.Text = "Código Dpto. Municipio:"
            Me.lblCodeDANE.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'LabelLastName
            '
            Me.LabelLastName.AutoSize = True
            Me.LabelLastName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.LabelLastName.Location = New System.Drawing.Point(12, 172)
            Me.LabelLastName.Name = "LabelLastName"
            Me.LabelLastName.Size = New System.Drawing.Size(47, 13)
            Me.LabelLastName.TabIndex = 113
            Me.LabelLastName.Text = "Apellido:"
            Me.LabelLastName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblDocumentType
            '
            Me.lblDocumentType.AutoSize = True
            Me.lblDocumentType.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDocumentType.Location = New System.Drawing.Point(12, 69)
            Me.lblDocumentType.Name = "lblDocumentType"
            Me.lblDocumentType.Size = New System.Drawing.Size(104, 13)
            Me.lblDocumentType.TabIndex = 111
            Me.lblDocumentType.Text = "Tipo de Documento:"
            Me.lblDocumentType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblTaxPayerType
            '
            Me.lblTaxPayerType.AutoSize = True
            Me.lblTaxPayerType.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblTaxPayerType.Location = New System.Drawing.Point(12, 376)
            Me.lblTaxPayerType.Name = "lblTaxPayerType"
            Me.lblTaxPayerType.Size = New System.Drawing.Size(114, 13)
            Me.lblTaxPayerType.TabIndex = 109
            Me.lblTaxPayerType.Text = "Tipo de Contribuyente:"
            Me.lblTaxPayerType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblPOBox
            '
            Me.lblPOBox.AutoSize = True
            Me.lblPOBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPOBox.Location = New System.Drawing.Point(12, 349)
            Me.lblPOBox.Name = "lblPOBox"
            Me.lblPOBox.Size = New System.Drawing.Size(75, 13)
            Me.lblPOBox.TabIndex = 107
            Me.lblPOBox.Text = "Código Postal:"
            Me.lblPOBox.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblfax
            '
            Me.lblfax.AutoSize = True
            Me.lblfax.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblfax.Location = New System.Drawing.Point(12, 222)
            Me.lblfax.Name = "lblfax"
            Me.lblfax.Size = New System.Drawing.Size(27, 13)
            Me.lblfax.TabIndex = 106
            Me.lblfax.Text = "Fax:"
            Me.lblfax.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblPhone
            '
            Me.lblPhone.AutoSize = True
            Me.lblPhone.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblPhone.Location = New System.Drawing.Point(12, 198)
            Me.lblPhone.Name = "lblPhone"
            Me.lblPhone.Size = New System.Drawing.Size(52, 13)
            Me.lblPhone.TabIndex = 91
            Me.lblPhone.Text = "Teléfono:"
            Me.lblPhone.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblDocumentNumber
            '
            Me.lblDocumentNumber.AutoSize = True
            Me.lblDocumentNumber.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblDocumentNumber.Location = New System.Drawing.Point(12, 95)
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
            Me.lblAddress.Location = New System.Drawing.Point(12, 247)
            Me.lblAddress.Name = "lblAddress"
            Me.lblAddress.Size = New System.Drawing.Size(55, 13)
            Me.lblAddress.TabIndex = 100
            Me.lblAddress.Text = "Dirección:"
            Me.lblAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblCity
            '
            Me.lblCity.AutoSize = True
            Me.lblCity.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblCity.Location = New System.Drawing.Point(12, 428)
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
            Me.lblName.Location = New System.Drawing.Point(12, 144)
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
            Me.lblMobile.Location = New System.Drawing.Point(12, 275)
            Me.lblMobile.Name = "lblMobile"
            Me.lblMobile.Size = New System.Drawing.Size(79, 13)
            Me.lblMobile.TabIndex = 102
            Me.lblMobile.Text = "Teléfono móvil:"
            Me.lblMobile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'lblEmail
            '
            Me.lblEmail.AutoSize = True
            Me.lblEmail.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.lblEmail.Location = New System.Drawing.Point(12, 301)
            Me.lblEmail.Name = "lblEmail"
            Me.lblEmail.Size = New System.Drawing.Size(84, 13)
            Me.lblEmail.TabIndex = 104
            Me.lblEmail.Text = "Correo Principal:"
            Me.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'UserControlThirdPartyBasicDataCustomer
            '
            Me.AutoScroll = True
            Me.Controls.Add(Me.txtCodigoSubCliente)
            Me.Controls.Add(Me.lblSubCliente)
            Me.Controls.Add(Me.TextBoxContact)
            Me.Controls.Add(Me.UscLabelContact)
            Me.Controls.Add(Me.UscLabelTypeReg)
            Me.Controls.Add(Me.ComboBoxTypeReg)
            Me.Controls.Add(Me.ComboBoxTypeSupplier)
            Me.Controls.Add(Me.LabelTypeSupp)
            Me.Controls.Add(Me.TextBoxEmailAlt)
            Me.Controls.Add(Me.LblMailAlt)
            Me.Controls.Add(Me.ComboBoxElectronicBill)
            Me.Controls.Add(Me.LabelFE)
            Me.Controls.Add(Me.TextBoxDV)
            Me.Controls.Add(Me.LabelDV)
            Me.Controls.Add(Me.cmdSearchActividad)
            Me.Controls.Add(Me.txtActividad)
            Me.Controls.Add(Me.Label3)
            Me.Controls.Add(Me.LabelNat)
            Me.Controls.Add(Me.lsNaturaleza)
            Me.Controls.Add(Me.lblCountry)
            Me.Controls.Add(Me.lstCountry)
            Me.Controls.Add(Me.txtCodeDANE)
            Me.Controls.Add(Me.lblCodeDANE)
            Me.Controls.Add(Me.txtLastName)
            Me.Controls.Add(Me.LabelLastName)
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
            Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.Name = "UserControlThirdPartyBasicDataCustomer"
            Me.Size = New System.Drawing.Size(535, 605)
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region
        Public Event txtDocumentNumberLeave(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Public Event CheckBoxObligationsCheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Public Event txtEmail_TextChange(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Private Sub txtDocumentNumber_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDocumentNumber.Leave
            RaiseEvent txtDocumentNumberLeave(sender, e)
        End Sub

        Private Sub txtDocumentNumber_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDocumentNumber.LostFocus
            'txtDocumentNumber.Text = Format(Val(txtDocumentNumber.Text), "############")
        End Sub

        Private Sub LastName_Lostfocus(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLastName.LostFocus
            If Not isSupplier And Not lsNaturaleza.SelectedItem.ToString() = "Jurídica" Then
                TextBoxContact.Text = txtFirstName.Text & " " & txtLastName.Text
            End If
        End Sub


        Private Sub UserControlThirdPartyBasicData_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Dim difference As Integer
            Dim reference As Integer
            Dim api As New clsAmadeusApi
            If api.ExistTag("alkosto", "1") Then
                txtPOBox.ReadOnly = True

            Else
                TextBoxContact.Visible = False
                UscLabelContact.Visible = False
                UscLabelTypeReg.Visible = False
                ComboBoxTypeReg.Visible = False
            End If
            TextBoxDV.Enabled = False

            If (isSupplier) Then

                lblSubCliente.Text = "Código SubProveedor"
                'txtDocumentNumber.Size = lstDocumentType.Size
                ComboBoxTypeSupplier.Visible = True
                ComboBoxTypeSupplier.Enabled = True
                LabelTypeSupp.Visible = True
                LblMailAlt.Visible = False
                LblMailAlt.Enabled = False
                TextBoxEmailAlt.Visible = False
                TextBoxEmailAlt.Enabled = False
                ComboBoxElectronicBill.Visible = False
                ComboBoxElectronicBill.Enabled = False
                LabelFE.Visible = False
                'difference = lblPOBox.Location.Y - LblMailAlt.Location.Y
                'reference = LblMailAlt.Location.Y
                'moveControls(difference, reference)
                If (SupplierHidden1) Then
                    ComboBoxTypeSupplier.Enabled = False
                    ComboBoxTypeSupplier.Visible = False
                    LabelTypeSupp.Visible = False
                End If

                UscLabelTypeReg.Visible = False
                TextBoxContact.Visible = False
                UscLabelContact.Visible = False
                ComboBoxTypeReg.Visible = False
                ComboBoxTypeReg.Visible = False

            ElseIf (isCustomer) Then
                ComboBoxTypeSupplier.Visible = False
                ComboBoxTypeSupplier.Enabled = False
                LabelTypeSupp.Visible = False
                difference = LabelNat.Location.Y - LabelTypeSupp.Location.Y
                reference = LabelTypeSupp.Location.Y
                ' moveControls(difference, reference)

                If (ConfigurationManager.AppSettings.AllKeys.Contains("alkosto")) Then
                    If ConfigurationManager.AppSettings("alkosto").ToString().Equals("1") Then
                        UscLabelTypeReg.Visible = True
                        ComboBoxTypeReg.Visible = True

                    End If
                End If
                LoadTypeReg()

            Else

                lblSubCliente.Visible = False
                txtCodigoSubCliente.Visible = False

                LblMailAlt.Visible = False
                LblMailAlt.Enabled = False
                TextBoxEmailAlt.Visible = False
                TextBoxEmailAlt.Enabled = False
                ComboBoxElectronicBill.Visible = False
                ComboBoxElectronicBill.Enabled = False
                LabelFE.Visible = False
                difference = lblPOBox.Location.Y - LblMailAlt.Location.Y
                reference = LblMailAlt.Location.Y
                'moveControls(difference, reference)
                difference = LabelNat.Location.Y - LabelTypeSupp.Location.Y
                reference = LabelTypeSupp.Location.Y
                ' moveControls(difference, reference)



            End If


        End Sub

        Public Sub loadSupplierTypes(dataset As DataSet)
            Dim dr As DataRow

            dr = dataset.Tables(0).NewRow()
            dr("name") = "Seleccione..."
            dr("id") = 0
            dataset.Tables(0).Rows.InsertAt(dr, 0)
            Me.ComboBoxTypeSupplier.DataSource = dataset.Tables(0)
            Me.ComboBoxTypeSupplier.DisplayMember = "Name"
            Me.ComboBoxTypeSupplier.ValueMember = "ID"
            Me.ComboBoxTypeSupplier.SelectedValue = 0

        End Sub

        Private Sub moveControls(difference As Integer, reference As Integer)
            For Each co As Control In Me.Controls
                If (co.Location.Y > reference) Then
                    moveComponent(co, difference)
                End If
            Next
        End Sub

        Private Sub moveComponent(component As Control, diff As Integer)
            Dim locate As Point

            locate = New Point(component.Location.X, component.Location.Y - diff)
            component.Location = locate
            'End If



        End Sub


        Public Sub lstCountry_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstCountry.SelectedIndexChanged
            If lstCountry.SelectedValue > 0 Then
                If lstCountry.SelectedValue <> 35 Then
                    Me.txtCodeDANE.Text = ""
                    'Me.txtCodeDANE.Enabled = False
                Else
                    Me.txtCodeDANE.Text = ""
                    'Me.txtCodeDANE.Enabled = True
                End If
                Call LoadCitiesByCountry()
            Else
                Me.lstCity.DataSource = Nothing
                Me.txtCodeDANE.Text = ""
            End If
        End Sub

        Private Sub LoadCitiesByCountry()
            Dim objCities As Cities.clsCities
            Dim objDataSet As DataSet

            Try
                objCities = New Cities.clsCities
                objCities.UdlFileName = gstrBackOfficeUDLName
                objCities.CountryID = lstCountry.SelectedValue
                objDataSet = objCities.ListByCountry
                'RemoveHandler Me.lstCity.SelectedIndexChanged, AddressOf Me.lstCity_SelectedIndexChanged
                Me.lstCity.DataSource = objDataSet.Tables(0)
                Me.lstCity.DisplayMember = "Name"
                Me.lstCity.ValueMember = "IATACode"
                'AddHandler Me.lstCity.SelectedIndexChanged, AddressOf Me.lstCity_SelectedIndexChanged
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            End Try
        End Sub
        Public Sub LoadTypeReg()
            Dim ds As New DataSet()
            Dim dr As DataRow
            ds = gListBasicTable("TypeRef")
            dr = ds.Tables(0).NewRow()
            dr("name") = "Seleccione..."
            dr("id") = 0
            ds.Tables(0).Rows.InsertAt(dr, 0)
            ComboBoxTypeReg.DataSource = ds.Tables(0)
            ComboBoxTypeReg.DisplayMember = "Name"
            ComboBoxTypeReg.ValueMember = "Id"

        End Sub

        Private Function gListBasicTable(ByVal strTableName As String) As DataSet
            Dim objBasicTables As New BasicTables.clsBasicTable
            Dim dsThirdParty As New DataSet

            objBasicTables.UdlFileName = gstrBackOfficeUDLName
            objBasicTables.TableName = strTableName
            objBasicTables.Name = ""

            dsThirdParty = objBasicTables.List
            Return dsThirdParty

            objBasicTables = Nothing
        End Function

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter
            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Public Sub lstCity_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lstCity.SelectedIndexChanged
            If lstCity.SelectedIndex > -1 Then
                Call LoadCodeDANE()
            Else
                Me.lstCity.DataSource = Nothing
            End If
        End Sub

        Private Sub LoadCodeDANE()
            Dim objDANE As Cities.clsCities
            Dim strCodeDANE As String

            Try
                objDANE = New Cities.clsCities
                objDANE.UdlFileName = gstrBackOfficeUDLName
                objDANE.IataCode = lstCity.SelectedValue
                strCodeDANE = objDANE.LoadCodeDANE
                Me.txtCodeDANE.Text = strCodeDANE
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            End Try
        End Sub

        Private Sub cmdSearchActividad_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchActividad.Click

            Dim objForm As New ActivitySearch
            objForm.txtValue.Text = Me.txtActividad.Text
            objForm.ShowDialog()

            If objForm.OK = True Then

                Me.txtActividad.Text = objForm.strCodigo
                Me.txtActividad.Tag = objForm.intIdAc

            Else

                Me.txtActividad.Text = ""
                Me.txtActividad.Tag = 0

            End If

            objForm = Nothing

        End Sub

        Public Sub lstDocumentType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstDocumentType.SelectedIndexChanged



            If ((isCustomer Or isSupplier) AndAlso (Not IsNothing(lstDocumentType.SelectedValue)) AndAlso (Not IsNothing(lsNaturaleza.SelectedItem))) Then

                Dim cb As ComboBox = CType(sender, ComboBox)

                If (cb.Focused AndAlso lstDocumentType.SelectedValue.ToString = "4" AndAlso Not txtDocumentNumber.Text.Equals("") AndAlso txtDocumentNumber.Text.Length < 11) Then

                    TextBoxDV.Text = calculateVD(txtDocumentNumber.Text)
                ElseIf txtDocumentNumber.Enabled = True Then

                    TextBoxDV.Text = ""
                End If



                If (lstDocumentType.SelectedValue.ToString = "4" And lsNaturaleza.SelectedItem.ToString() = "Jurídica") Then


                    lblName.Text = "Razón Social:"
                    LabelLastName.Text = "Nombre Comercial:"
                    txtDocumentNumber.MaxLength = 9
                Else
                    If (lstDocumentType.SelectedValue.ToString = "4" AndAlso LabelLastName.Location.Y > lblName.Location.Y) Then

                        lblName.Text = "Nombres y Apellidos:"
                        LabelLastName.Visible = False
                        txtLastName.Visible = False
                        txtLastName.Enabled = False
                        txtDocumentNumber.MaxLength = 10
                        'moveControls(LabelLastName.Location.Y - lblName.Location.Y, lblName.Location.Y)
                    Else

                        If (LabelLastName.Location.Y = lblName.Location.Y AndAlso Not lstDocumentType.SelectedValue.ToString = "4") Then
                            lblName.Text = "Nombre:"
                            LabelLastName.Text = "Apellido:"
                            moveControlsPlus(lblPhone.Location.Y - lblName.Location.Y, lblName.Location.Y)
                            LabelLastName.Visible = True
                            txtLastName.Visible = True
                            txtLastName.Enabled = True
                        End If


                        If (lstDocumentType.SelectedValue.ToString = "1") Then

                            txtDocumentNumber.MaxLength = 10
                        ElseIf (lstDocumentType.SelectedValue.ToString <> "4") Then
                            txtDocumentNumber.MaxLength = 20
                        End If
                    End If

                End If

            End If
        End Sub

        Private Sub moveControlsPlus(difference As Integer, reference As Integer)
            Dim locate As Point
            For Each co As Control In Me.Controls
                If (co.Location.Y >= reference AndAlso Not co.Name.Equals("lblName") AndAlso Not co.Name.Equals("txtFirstName")) Then
                    locate = New Point(co.Location.X, co.Location.Y + difference)
                    co.Location = locate
                End If
            Next
        End Sub

        Public Sub lstDocumentType_SelectedValueChanged(sender As Object, e As EventArgs) Handles lstDocumentType.SelectedValueChanged

        End Sub

        Private Sub txtEmail_Leave(sender As Object, e As EventArgs) Handles txtEmail.Leave
            RaiseEvent txtEmail_TextChange(sender, e)
        End Sub
        Public Function IsValidEmail(ByVal email As String) As Boolean
            Return Regex.IsMatch(email, "^([a-zA-Z0-9_\-\.]+)@([a-zA-Z0-9_\-\.]+)\.([a-zA-Z]{2,10})$") 'Regex.IsMatch(email, "^[a-zA-Z][\w\.-_]*[a-zA-Z0-9]@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$")
        End Function

        Private Sub TextBox2_Leave(sender As Object, e As EventArgs) Handles TextBoxEmailAlt.Leave

        End Sub

        Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs)

        End Sub

        Private Sub txtEmail_TextChanged(sender As Object, e As EventArgs) Handles txtEmail.TextChanged


        End Sub
        Public Function calculateVD(ByVal Nit As String) As String
            Dim Temp As String
            Dim Contador As Integer
            Dim Residuo As Integer
            Dim Acumulador As Integer
            Dim Vector As Integer() = New Integer(14) {}
            Vector(0) = 3
            Vector(1) = 7
            Vector(2) = 13
            Vector(3) = 17
            Vector(4) = 19
            Vector(5) = 23
            Vector(6) = 29
            Vector(7) = 37
            Vector(8) = 41
            Vector(9) = 43
            Vector(10) = 47
            Vector(11) = 53
            Vector(12) = 59
            Vector(13) = 67
            Vector(14) = 71
            Acumulador = 0
            Residuo = 0
            For Contador = 0 To Nit.Length - 1
                Temp = Nit((Nit.Length - 1) - Contador).ToString()
                Acumulador = Acumulador + (Convert.ToInt32(Temp) * Vector(Contador))
            Next

            Residuo = Acumulador Mod 11
            If Residuo > 1 Then Return Convert.ToString(11 - Residuo)
            Return Residuo.ToString()
        End Function
        Public Function validateDocumentNumber() As Boolean
            Dim res As Boolean = True
            If (lstDocumentType.SelectedValue.ToString = "4" And lsNaturaleza.SelectedItem.ToString = "Jurídica" AndAlso Trim(LTrim(RTrim(txtDocumentNumber.Text))).Length < 9) Then
                MessageBox.Show("El número de identificacion debe ser de nueve (9) digitos.", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                res = False
            End If
            If (lstDocumentType.SelectedValue.ToString = "4" And lsNaturaleza.SelectedItem.ToString = "Natural" AndAlso Trim(LTrim(RTrim(txtDocumentNumber.Text))).Length < 5) Then
                MessageBox.Show("El número de identificacion debe ser mayor o igual a cinco (5) digitos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                res = False
            End If
            If (lstDocumentType.SelectedValue.ToString = "1" AndAlso (Trim(LTrim(RTrim(txtDocumentNumber.Text))).Length < 5 Or Trim(LTrim(RTrim(txtDocumentNumber.Text))).Length > 10)) Then
                MessageBox.Show("El número de identificacion debe tener de cinco (5) a diez (10) digitos", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                res = False
            End If
            If (lstDocumentType.SelectedValue.ToString = "1" Or lstDocumentType.SelectedValue.ToString = "4") Then
                If (System.Text.RegularExpressions.Regex.IsMatch(txtDocumentNumber.Text, "[^0-9]")) Then
                    MessageBox.Show("Para el número de documento por favor ingrese solo números.", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    txtDocumentNumber.Text = ""
                    res = False
                    Exit Function
                End If
            End If

            If lstDocumentType.SelectedValue.ToString = "4" And lsNaturaleza.SelectedItem.ToString = "Jurídica" Then
                TextBoxDV.Text = calculateVD(txtDocumentNumber.Text)
            End If

            Return res
        End Function

        Public Sub lsNaturaleza_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lsNaturaleza.SelectedIndexChanged


            If ((isCustomer Or isSupplier) AndAlso (Not IsNothing(lstDocumentType.SelectedValue)) AndAlso Not IsNothing(lsNaturaleza.SelectedItem)) Then
                If (lsNaturaleza.SelectedItem.ToString = "Natural" AndAlso lstDocumentType.SelectedValue.ToString = "4" AndAlso LabelLastName.Location.Y > lblName.Location.Y) Then
                    lblName.Text = "Nombres y Apellidos:"
                    LabelLastName.Visible = False
                    txtLastName.Visible = False
                    txtLastName.Enabled = False
                    txtDocumentNumber.MaxLength = 10
                    'moveControls(LabelLastName.Location.Y - lblName.Location.Y, lblName.Location.Y)
                ElseIf (Not LabelLastName.Visible AndAlso Not lsNaturaleza.SelectedItem.ToString = "Natural" AndAlso LabelLastName.Location.Y = lblName.Location.Y) Then
                    moveControlsPlus(lblPhone.Location.Y - lblName.Location.Y, lblName.Location.Y)
                    If (lstDocumentType.SelectedValue.ToString = "4") Then
                        lblName.Text = "Razón Social:"
                        LabelLastName.Text = "Nombre Comercial:"
                        txtDocumentNumber.MaxLength = 9
                    Else
                        lblName.Text = "Nombre:"
                        LabelLastName.Text = "Apellido:"
                        If (lstDocumentType.SelectedValue.ToString = "1") Then
                            txtDocumentNumber.MaxLength = 10
                        ElseIf (lstDocumentType.SelectedValue.ToString <> "4") Then
                            txtDocumentNumber.MaxLength = 50
                        End If
                    End If
                    txtLastName.Enabled = True
                    LabelLastName.Visible = True
                    txtLastName.Visible = True
                End If



            End If
        End Sub

        Private Sub txtCodigoSubCliente_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCodigoSubCliente.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub
    End Class

End Namespace
