Imports CrystalDecisions.CrystalReports.Engine
Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Namespace Treasury_IO
    Public Class frmCustomerDepositDevolution
        ' Inherits IntegraMenuUserC.IntegraForm
        Inherits IntegraMenuUserC.ucIntegraBase


        Public Event Desechar(ByVal TagID As Integer)

#Region " Windows Form Designer generated code "

        Public Sub New()
            MyBase.New()

            'This call is required by the Windows Form Designer.
            InitializeComponent()

            'Add any initialization after the InitializeComponent() call

        End Sub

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
        Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
        Friend WithEvents grbDevolutionPayment As System.Windows.Forms.GroupBox
        Friend WithEvents txtValorDescuento As System.Windows.Forms.TextBox
        Friend WithEvents Label10 As System.Windows.Forms.Label
        Friend WithEvents cboListaDescuentos As System.Windows.Forms.ComboBox
        Friend WithEvents Label9 As System.Windows.Forms.Label
        Friend WithEvents txtValorEgreso As System.Windows.Forms.TextBox
        Friend WithEvents Label8 As System.Windows.Forms.Label
        Friend WithEvents lblTRM As System.Windows.Forms.Label
        Friend WithEvents txtTRM As System.Windows.Forms.TextBox
        Friend WithEvents optCheck As System.Windows.Forms.RadioButton
        Friend WithEvents optChash As System.Windows.Forms.RadioButton
        Friend WithEvents cboListTreasuryAccounts As System.Windows.Forms.ComboBox
        Friend WithEvents cboListStockCheck As System.Windows.Forms.ComboBox
        Friend WithEvents Label5 As System.Windows.Forms.Label
        Friend WithEvents lblTreasuryAccount As System.Windows.Forms.Label
        Friend WithEvents lblCustomerName As System.Windows.Forms.Label
        Friend WithEvents Label2 As System.Windows.Forms.Label
        Friend WithEvents cmdSearchCustomer As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
        Friend WithEvents lblCustomer As System.Windows.Forms.Label
        Friend WithEvents cmdDelete As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdAdd As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdCargar As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents cmdClose As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents grdGrilla As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents grdGrilla1 As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdOK As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtBeneficiary As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Label3 As System.Windows.Forms.Label
        Friend WithEvents ObservationText As System.Windows.Forms.TextBox
        Friend WithEvents Label6 As System.Windows.Forms.Label
        Friend WithEvents cboListCoins As System.Windows.Forms.ComboBox
        Friend WithEvents lblMonedaCuenta As System.Windows.Forms.Label
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCustomerDepositDevolution))
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.Label6 = New IntegraMenuUserC.uscLabel()
            Me.cboListCoins = New System.Windows.Forms.ComboBox()
            Me.cmdCargar = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.lblCustomerName = New IntegraMenuUserC.uscLabel()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.cmdSearchCustomer = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.txtIdentification = New System.Windows.Forms.TextBox()
            Me.lblCustomer = New IntegraMenuUserC.uscLabel()
            Me.GroupBox2 = New System.Windows.Forms.GroupBox()
            Me.cmdDelete = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.cmdAdd = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.grdGrilla1 = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grdGrilla = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.grbDevolutionPayment = New System.Windows.Forms.GroupBox()
            Me.ObservationText = New System.Windows.Forms.TextBox()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtBeneficiary = New System.Windows.Forms.TextBox()
            Me.txtValorDescuento = New System.Windows.Forms.TextBox()
            Me.Label10 = New IntegraMenuUserC.uscLabel()
            Me.cboListaDescuentos = New System.Windows.Forms.ComboBox()
            Me.Label9 = New IntegraMenuUserC.uscLabel()
            Me.txtValorEgreso = New System.Windows.Forms.TextBox()
            Me.Label8 = New IntegraMenuUserC.uscLabel()
            Me.lblTRM = New IntegraMenuUserC.uscLabel()
            Me.txtTRM = New System.Windows.Forms.TextBox()
            Me.optCheck = New System.Windows.Forms.RadioButton()
            Me.optChash = New System.Windows.Forms.RadioButton()
            Me.cboListTreasuryAccounts = New System.Windows.Forms.ComboBox()
            Me.cboListStockCheck = New System.Windows.Forms.ComboBox()
            Me.Label5 = New IntegraMenuUserC.uscLabel()
            Me.lblTreasuryAccount = New IntegraMenuUserC.uscLabel()
            Me.cmdOK = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.cmdClose = New IntegraMenuUserC.uscIntegraBoton(true)
            Me.lblMonedaCuenta = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1.SuspendLayout()
            Me.GroupBox2.SuspendLayout()
            CType(Me.grdGrilla1, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.grdGrilla, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.grbDevolutionPayment.SuspendLayout()
            Me.SuspendLayout()
            '
            'imageList1
            '
            Me.imageList1.ImageStream = CType(resources.GetObject("imageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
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
            Me.GroupBox1.Controls.Add(Me.Label6)
            Me.GroupBox1.Controls.Add(Me.cboListCoins)
            Me.GroupBox1.Controls.Add(Me.cmdCargar)
            Me.GroupBox1.Controls.Add(Me.lblCustomerName)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.cmdSearchCustomer)
            Me.GroupBox1.Controls.Add(Me.txtIdentification)
            Me.GroupBox1.Controls.Add(Me.lblCustomer)
            Me.GroupBox1.Location = New System.Drawing.Point(11, 62)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(636, 72)
            Me.GroupBox1.TabIndex = 0
            Me.GroupBox1.TabStop = False
            '
            'Label6
            '
            Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.Label6.AutoSize = True
            Me.Label6.Location = New System.Drawing.Point(303, 30)
            Me.Label6.Name = "Label6"
            Me.Label6.Size = New System.Drawing.Size(46, 13)
            Me.Label6.TabIndex = 5000009
            Me.Label6.Text = "Moneda"
            '
            'cboListCoins
            '
            Me.cboListCoins.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.cboListCoins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListCoins.Location = New System.Drawing.Point(355, 27)
            Me.cboListCoins.Name = "cboListCoins"
            Me.cboListCoins.Size = New System.Drawing.Size(114, 21)
            Me.cboListCoins.TabIndex = 5000008
            '
            'cmdCargar
            '
            Me.cmdCargar.Location = New System.Drawing.Point(507, 26)
            Me.cmdCargar.Name = "cmdCargar"
            Me.cmdCargar.Size = New System.Drawing.Size(75, 20)
            Me.cmdCargar.TabIndex = 5000007
            Me.cmdCargar.Text = "Cargar"
            '
            'lblCustomerName
            '
            Me.lblCustomerName.AutoSize = True
            Me.lblCustomerName.Location = New System.Drawing.Point(66, 55)
            Me.lblCustomerName.Name = "lblCustomerName"
            Me.lblCustomerName.Size = New System.Drawing.Size(0, 13)
            Me.lblCustomerName.TabIndex = 5000006
            '
            'Label2
            '
            Me.Label2.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(13, 55)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(47, 13)
            Me.Label2.TabIndex = 5000005
            Me.Label2.Text = "Nombre:"
            '
            'cmdSearchCustomer
            '
            Me.cmdSearchCustomer.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.cmdSearchCustomer.Location = New System.Drawing.Point(243, 25)
            Me.cmdSearchCustomer.Name = "cmdSearchCustomer"
            Me.cmdSearchCustomer.Size = New System.Drawing.Size(24, 20)
            Me.cmdSearchCustomer.TabIndex = 5000004
            Me.cmdSearchCustomer.Text = "..."
            '
            'txtIdentification
            '
            Me.txtIdentification.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.txtIdentification.Location = New System.Drawing.Point(56, 27)
            Me.txtIdentification.Name = "txtIdentification"
            Me.txtIdentification.Size = New System.Drawing.Size(181, 20)
            Me.txtIdentification.TabIndex = 5000003
            '
            'lblCustomer
            '
            Me.lblCustomer.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblCustomer.AutoSize = True
            Me.lblCustomer.Location = New System.Drawing.Point(13, 30)
            Me.lblCustomer.Name = "lblCustomer"
            Me.lblCustomer.Size = New System.Drawing.Size(42, 13)
            Me.lblCustomer.TabIndex = 5000002
            Me.lblCustomer.Text = "Cliente:"
            '
            'GroupBox2
            '
            Me.GroupBox2.Controls.Add(Me.cmdDelete)
            Me.GroupBox2.Controls.Add(Me.cmdAdd)
            Me.GroupBox2.Controls.Add(Me.grdGrilla1)
            Me.GroupBox2.Controls.Add(Me.grdGrilla)
            Me.GroupBox2.Location = New System.Drawing.Point(11, 148)
            Me.GroupBox2.Name = "GroupBox2"
            Me.GroupBox2.Size = New System.Drawing.Size(636, 179)
            Me.GroupBox2.TabIndex = 1
            Me.GroupBox2.TabStop = False
            Me.GroupBox2.Text = "Depósitos"
            '
            'cmdDelete
            '
            Me.cmdDelete.Location = New System.Drawing.Point(294, 97)
            Me.cmdDelete.Name = "cmdDelete"
            Me.cmdDelete.Size = New System.Drawing.Size(33, 30)
            Me.cmdDelete.TabIndex = 3
            Me.cmdDelete.Text = "<<"
            '
            'cmdAdd
            '
            Me.cmdAdd.Location = New System.Drawing.Point(294, 60)
            Me.cmdAdd.Name = "cmdAdd"
            Me.cmdAdd.Size = New System.Drawing.Size(33, 31)
            Me.cmdAdd.TabIndex = 2
            Me.cmdAdd.Text = ">>"
            '
            'grdGrilla1
            '
            Me.grdGrilla1.DataMember = ""
            Me.grdGrilla1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdGrilla1.Location = New System.Drawing.Point(333, 20)
            Me.grdGrilla1.Name = "grdGrilla1"
            Me.grdGrilla1.ReadOnly = True
            Me.grdGrilla1.Size = New System.Drawing.Size(296, 151)
            Me.grdGrilla1.TabIndex = 1
            Me.grdGrilla1.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
            '
            'DataGridTableStyle2
            '
            Me.DataGridTableStyle2.DataGrid = Me.grdGrilla1
            Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12})
            Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.Width = 0
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Documento"
            Me.DataGridTextBoxColumn8.Width = 75
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Inicial"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn10.Width = 75
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.Width = 0
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "Estado"
            Me.DataGridTextBoxColumn12.Width = 75
            '
            'grdGrilla
            '
            Me.grdGrilla.DataMember = ""
            Me.grdGrilla.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdGrilla.Location = New System.Drawing.Point(8, 22)
            Me.grdGrilla.Name = "grdGrilla"
            Me.grdGrilla.ReadOnly = True
            Me.grdGrilla.Size = New System.Drawing.Size(280, 163)
            Me.grdGrilla.TabIndex = 0
            Me.grdGrilla.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdGrilla
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6})
            Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn1
            '
            Me.DataGridTextBoxColumn1.Format = ""
            Me.DataGridTextBoxColumn1.FormatInfo = Nothing
            Me.DataGridTextBoxColumn1.Width = 0
            '
            'DataGridTextBoxColumn2
            '
            Me.DataGridTextBoxColumn2.Format = ""
            Me.DataGridTextBoxColumn2.FormatInfo = Nothing
            Me.DataGridTextBoxColumn2.HeaderText = "Numero"
            Me.DataGridTextBoxColumn2.Width = 75
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.HeaderText = "Inicial"
            Me.DataGridTextBoxColumn3.Width = 75
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "Saldo"
            Me.DataGridTextBoxColumn4.Width = 75
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = ""
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Estado"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'grbDevolutionPayment
            '
            Me.grbDevolutionPayment.Controls.Add(Me.ObservationText)
            Me.grbDevolutionPayment.Controls.Add(Me.Label3)
            Me.grbDevolutionPayment.Controls.Add(Me.Label1)
            Me.grbDevolutionPayment.Controls.Add(Me.txtBeneficiary)
            Me.grbDevolutionPayment.Controls.Add(Me.txtValorDescuento)
            Me.grbDevolutionPayment.Controls.Add(Me.Label10)
            Me.grbDevolutionPayment.Controls.Add(Me.cboListaDescuentos)
            Me.grbDevolutionPayment.Controls.Add(Me.Label9)
            Me.grbDevolutionPayment.Controls.Add(Me.txtValorEgreso)
            Me.grbDevolutionPayment.Controls.Add(Me.Label8)
            Me.grbDevolutionPayment.Controls.Add(Me.lblTRM)
            Me.grbDevolutionPayment.Controls.Add(Me.txtTRM)
            Me.grbDevolutionPayment.Controls.Add(Me.optCheck)
            Me.grbDevolutionPayment.Controls.Add(Me.optChash)
            Me.grbDevolutionPayment.Controls.Add(Me.cboListTreasuryAccounts)
            Me.grbDevolutionPayment.Controls.Add(Me.cboListStockCheck)
            Me.grbDevolutionPayment.Controls.Add(Me.Label5)
            Me.grbDevolutionPayment.Controls.Add(Me.lblTreasuryAccount)
            Me.grbDevolutionPayment.Location = New System.Drawing.Point(11, 333)
            Me.grbDevolutionPayment.Name = "grbDevolutionPayment"
            Me.grbDevolutionPayment.Size = New System.Drawing.Size(656, 163)
            Me.grbDevolutionPayment.TabIndex = 2
            Me.grbDevolutionPayment.TabStop = False
            '
            'ObservationText
            '
            Me.ObservationText.Location = New System.Drawing.Point(128, 134)
            Me.ObservationText.Name = "ObservationText"
            Me.ObservationText.Size = New System.Drawing.Size(520, 20)
            Me.ObservationText.TabIndex = 2224
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(18, 134)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(78, 13)
            Me.Label3.TabIndex = 2223
            Me.Label3.Text = "Observaciones"
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(328, 22)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(62, 13)
            Me.Label1.TabIndex = 2222
            Me.Label1.Text = "Beneficiario"
            '
            'txtBeneficiary
            '
            Me.txtBeneficiary.Location = New System.Drawing.Point(432, 19)
            Me.txtBeneficiary.Name = "txtBeneficiary"
            Me.txtBeneficiary.Size = New System.Drawing.Size(216, 20)
            Me.txtBeneficiary.TabIndex = 2221
            '
            'txtValorDescuento
            '
            Me.txtValorDescuento.Location = New System.Drawing.Point(432, 102)
            Me.txtValorDescuento.Name = "txtValorDescuento"
            Me.txtValorDescuento.Size = New System.Drawing.Size(216, 20)
            Me.txtValorDescuento.TabIndex = 2220
            Me.txtValorDescuento.Text = "0"
            Me.txtValorDescuento.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label10
            '
            Me.Label10.AutoSize = True
            Me.Label10.Location = New System.Drawing.Point(328, 104)
            Me.Label10.Name = "Label10"
            Me.Label10.Size = New System.Drawing.Size(86, 13)
            Me.Label10.TabIndex = 2219
            Me.Label10.Text = "Valor Descuento"
            '
            'cboListaDescuentos
            '
            Me.cboListaDescuentos.DropDownWidth = 270
            Me.cboListaDescuentos.Location = New System.Drawing.Point(432, 74)
            Me.cboListaDescuentos.Name = "cboListaDescuentos"
            Me.cboListaDescuentos.Size = New System.Drawing.Size(216, 21)
            Me.cboListaDescuentos.TabIndex = 2218
            '
            'Label9
            '
            Me.Label9.AutoSize = True
            Me.Label9.Location = New System.Drawing.Point(328, 76)
            Me.Label9.Name = "Label9"
            Me.Label9.Size = New System.Drawing.Size(64, 13)
            Me.Label9.TabIndex = 2217
            Me.Label9.Text = "Descuentos"
            '
            'txtValorEgreso
            '
            Me.txtValorEgreso.Enabled = False
            Me.txtValorEgreso.Location = New System.Drawing.Point(432, 45)
            Me.txtValorEgreso.Name = "txtValorEgreso"
            Me.txtValorEgreso.Size = New System.Drawing.Size(216, 20)
            Me.txtValorEgreso.TabIndex = 2216
            Me.txtValorEgreso.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label8
            '
            Me.Label8.AutoSize = True
            Me.Label8.Location = New System.Drawing.Point(328, 47)
            Me.Label8.Name = "Label8"
            Me.Label8.Size = New System.Drawing.Size(71, 13)
            Me.Label8.TabIndex = 2215
            Me.Label8.Text = "Valor Cheque"
            '
            'lblTRM
            '
            Me.lblTRM.AutoSize = True
            Me.lblTRM.Location = New System.Drawing.Point(16, 104)
            Me.lblTRM.Name = "lblTRM"
            Me.lblTRM.Size = New System.Drawing.Size(34, 13)
            Me.lblTRM.TabIndex = 2214
            Me.lblTRM.Text = "TRM:"
            '
            'txtTRM
            '
            Me.txtTRM.Location = New System.Drawing.Point(126, 102)
            Me.txtTRM.MaxLength = 12
            Me.txtTRM.Name = "txtTRM"
            Me.txtTRM.Size = New System.Drawing.Size(194, 20)
            Me.txtTRM.TabIndex = 2213
            Me.txtTRM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'optCheck
            '
            Me.optCheck.Location = New System.Drawing.Point(32, 18)
            Me.optCheck.Name = "optCheck"
            Me.optCheck.Size = New System.Drawing.Size(104, 22)
            Me.optCheck.TabIndex = 2211
            Me.optCheck.Text = "Cheque"
            '
            'optChash
            '
            Me.optChash.Location = New System.Drawing.Point(176, 17)
            Me.optChash.Name = "optChash"
            Me.optChash.Size = New System.Drawing.Size(104, 22)
            Me.optChash.TabIndex = 2212
            Me.optChash.Text = "Efectivo"
            '
            'cboListTreasuryAccounts
            '
            Me.cboListTreasuryAccounts.DropDownWidth = 300
            Me.cboListTreasuryAccounts.Location = New System.Drawing.Point(127, 45)
            Me.cboListTreasuryAccounts.Name = "cboListTreasuryAccounts"
            Me.cboListTreasuryAccounts.Size = New System.Drawing.Size(194, 21)
            Me.cboListTreasuryAccounts.TabIndex = 2210
            '
            'cboListStockCheck
            '
            Me.cboListStockCheck.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboListStockCheck.Location = New System.Drawing.Point(128, 74)
            Me.cboListStockCheck.Name = "cboListStockCheck"
            Me.cboListStockCheck.Size = New System.Drawing.Size(192, 21)
            Me.cboListStockCheck.TabIndex = 2209
            '
            'Label5
            '
            Me.Label5.AutoSize = True
            Me.Label5.Location = New System.Drawing.Point(17, 76)
            Me.Label5.Name = "Label5"
            Me.Label5.Size = New System.Drawing.Size(102, 13)
            Me.Label5.TabIndex = 2208
            Me.Label5.Text = "Número de Cheque:"
            '
            'lblTreasuryAccount
            '
            Me.lblTreasuryAccount.AutoSize = True
            Me.lblTreasuryAccount.Location = New System.Drawing.Point(16, 46)
            Me.lblTreasuryAccount.Name = "lblTreasuryAccount"
            Me.lblTreasuryAccount.Size = New System.Drawing.Size(44, 13)
            Me.lblTreasuryAccount.TabIndex = 2205
            Me.lblTreasuryAccount.Text = "Cuenta:"
            '
            'cmdOK
            '
            Me.cmdOK.Location = New System.Drawing.Point(491, 504)
            Me.cmdOK.Name = "cmdOK"
            Me.cmdOK.Size = New System.Drawing.Size(75, 21)
            Me.cmdOK.TabIndex = 3
            Me.cmdOK.Text = "Aceptar"
            '
            'cmdClose
            '
            Me.cmdClose.Location = New System.Drawing.Point(579, 504)
            Me.cmdClose.Name = "cmdClose"
            Me.cmdClose.Size = New System.Drawing.Size(75, 21)
            Me.cmdClose.TabIndex = 4
            Me.cmdClose.Text = "Cancelar"
            '
            'lblMonedaCuenta
            '
            Me.lblMonedaCuenta.AutoSize = True
            Me.lblMonedaCuenta.Location = New System.Drawing.Point(107, 504)
            Me.lblMonedaCuenta.Name = "lblMonedaCuenta"
            Me.lblMonedaCuenta.Size = New System.Drawing.Size(0, 13)
            Me.lblMonedaCuenta.TabIndex = 5
            Me.lblMonedaCuenta.Visible = False
            '
            'frmCustomerDepositDevolution
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.lblMonedaCuenta)
            Me.Controls.Add(Me.cmdClose)
            Me.Controls.Add(Me.cmdOK)
            Me.Controls.Add(Me.grbDevolutionPayment)
            Me.Controls.Add(Me.GroupBox2)
            Me.Controls.Add(Me.GroupBox1)
            Me.Name = "frmCustomerDepositDevolution"
            Me.Size = New System.Drawing.Size(672, 528)
            Me.Controls.SetChildIndex(Me.GroupBox1, 0)
            Me.Controls.SetChildIndex(Me.GroupBox2, 0)
            Me.Controls.SetChildIndex(Me.grbDevolutionPayment, 0)
            Me.Controls.SetChildIndex(Me.cmdOK, 0)
            Me.Controls.SetChildIndex(Me.cmdClose, 0)
            Me.Controls.SetChildIndex(Me.lblMonedaCuenta, 0)
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.GroupBox2.ResumeLayout(False)
            CType(Me.grdGrilla1, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.grdGrilla, System.ComponentModel.ISupportInitialize).EndInit()
            Me.grbDevolutionPayment.ResumeLayout(False)
            Me.grbDevolutionPayment.PerformLayout()
            Me.ResumeLayout(False)
            Me.PerformLayout()

        End Sub

#End Region

#Region "Variables"
        Private mintCustomerID As Integer
        Private mintThirdpartyID As Integer
        Private mstrLocalCoin As String
        Private objParameters As Collection
        Private mblnNumeroManual As Boolean = False
        Private mdsConcepts As DataSet
        Private mdsDeposit As DataSet
        Private mdsDepositAll As DataSet
        Private mintDocumentNumber As Integer
        Private mintDocumentId As Integer
        Private mintAccountingDocumentID As Integer

        '*******ARRAY CHEQUES SELECCIONADOS*******
        Private mArrCheckNumber(1) As Object
        Private mintInitialCheck As Integer = 0
        Private mintFinalCheck As Integer = 0

        '******TOTALES*****
        Private mdecTotalDevolucion As Decimal
        Private dsCuenta As DataSet
        Private dsCheques As DataSet
#End Region

        Private Sub frmCustomerDepositDevolution_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)

            Call gTlbSaveToolBarState(Me.Name)

            Call CreateConceptDataset()
            Call CreateDepositDataset()
            mArrCheckNumber(0) = 0
            mArrCheckNumber(1) = 1
            mstrLocalCoin = LoadLocalCoin()
            Me.optChash.Checked = True
            Me.cboListStockCheck.Enabled = False
            Me.txtTRM.Text = "0.00"
            Me.txtValorEgreso.Text = "0.00"
            Me.txtValorDescuento.Text = "0.00"
            Call ListAccountNumber()
            Call LoadInitialConcepts()
            Call LoadCoins()
            Call LoadTRM("USD")
        End Sub

        Private Sub cmdSearchCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchCustomer.Click
            Dim objSearch As New frmCustomerForDepositsSearch
            Try
                objSearch.ThirdPartyTypeID = 1
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    mintCustomerID = objSearch.CustomerID
                    objSearch.Customer.ID = mintCustomerID
                    objSearch.Customer.ThirdParty.DocumentNumber = ""
                    objSearch.Customer.Load()
                    mintThirdpartyID = objSearch.Customer.ThirdPartyID
                    Me.txtIdentification.Text = objSearch.Customer.ThirdParty.DocumentNumber
                    Me.lblCustomerName.Text = objSearch.Customer.ThirdParty.FirstName + Space(2) + objSearch.Customer.ThirdParty.LastName
                    Me.lblCustomerName.Visible = True
                Else
                    mintCustomerID = 0
                    Me.txtIdentification.Text = ""
                    Exit Sub
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Function LoadCoins() As DataSet
            Dim objCoins As New Coins.ClsCoins
            Dim dsCoins As New DataSet

            Try
                objCoins.UdlFileName = gstrBackOfficeUDLName
                dsCoins = objCoins.List
                Me.cboListCoins.DataSource = dsCoins.Tables(0)
                'Me.cboListCoins.DisplayMember = "Name"
                Me.cboListCoins.DisplayMember = "IATACODE"
                Me.cboListCoins.ValueMember = "IATACODE"

                Me.cboListCoins.SelectedValue = mstrLocalCoin

                Return dsCoins
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCoins = Nothing
            End Try
        End Function

        Private Sub txtIdentification_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIdentification.Leave
            Dim intoldTP As Integer = 0
            intoldTP = mintThirdpartyID

            Dim objThridParty As New ThirdParties.clsThirdParties

            If Len(txtIdentification.Text) > 0 Then
                Try
                    With objThridParty
                        .UdlFileName = gstrBackOfficeUDLName
                        .DocumentNumber = txtIdentification.Text
                        .DocumentTypeID = 0
                        .LoadByDocumentNumber()

                        mintThirdpartyID = .ID
                        Me.lblCustomerName.Text = .FirstName & " " & .LastName
                        Me.txtIdentification.Text = .DocumentNumber

                        If mintThirdpartyID = 0 Then
                            MsgBox("No se encontro el cliente con documento: " & Me.txtIdentification.Text)
                        End If
                    End With

                Catch ex As Exception
                    MessageBox.Show("Tercero no encontrado")
                Finally
                    objThridParty = Nothing
                End Try
            End If
        End Sub

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                Case 1 'Anterior
                Case 2 'Siguiente
                Case 3 'Ultimo
                Case 4 'Buscar 
                Case 5 'Nuevo        
                Case 6 'Editar
                Case 7 'Grabar        
                Case 8 'Deshacer
                Case 9 'Delete
                Case 10 'Salir
                    CloseForm()
            End Select
        End Sub

        Private Sub CloseForm()
            Call gTlbActivateNavigation()
            Call gTlbSaveToolBarState(Me.Name)
            RaiseEvent Desechar(Me.tagID)
            Me.Dispose()
        End Sub

        'Private Sub frmCustomerDepositDevolution_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        'Private Sub frmCustomerDepositDevolution_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        Private Sub CreateConceptDataset()
            Dim objConcepts As New Treasury.clsCreateTreassuryDatasets
            mdsConcepts = objConcepts.ConceptsDataset
            objConcepts = Nothing
        End Sub

        Private Sub CreateDepositDataset()
            Dim objConcepts As New Treasury.clsCreateTreassuryDatasets
            mdsDeposit = objConcepts.DepositDataset
            objConcepts = Nothing
        End Sub

        Private Function LoadLocalCoin() As String
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.LoadLocalCoin()

                Return objTreasury.CoinIATACode

            Catch ex As Exception
                MsgBox(ex.Message) '"!No se pudo cargar la moneda local¡"
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function ListAccountNumber()
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                ' con el 7 tomo todas, El segundo campo corresponde a traer solo cuentas activas
                dsCuenta = objTreasury.GetCuentaXt(7, True)

                If IsNothing(dsCuenta) = False Then
                    If dsCuenta.Tables(0).Rows.Count > 0 Then
                        ' cboAccountNumber.Items.Clear()
                        RemoveHandler cboListTreasuryAccounts.SelectedIndexChanged, AddressOf cboListTreasuryAccounts_SelectedIndexChanged

                        Me.cboListTreasuryAccounts.DataSource = dsCuenta.Tables(0)
                        Me.cboListTreasuryAccounts.DisplayMember = "cuenta"
                        Me.cboListTreasuryAccounts.ValueMember = "llave"

                        AddHandler cboListTreasuryAccounts.SelectedIndexChanged, AddressOf cboListTreasuryAccounts_SelectedIndexChanged
                    Else
                        MessageBox.Show("¡No hay cuentas bancarias creadas!")
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try

            Dim oo As Object
            Dim ii As System.EventArgs

            cboListTreasuryAccounts_SelectedIndexChanged(oo, ii)
        End Function

        Public Function LoadInitialConcepts()
            'If Me.Concepts.Tables(0).Rows.Count = 0 Then
            Dim objConcepts As New Treasury.clsConcepts
            Try
                objConcepts.UdlFileName = gstrBackOfficeUDLName
                objConcepts.AccountDocumentID = 5
                objConcepts.Description = ""
                Me.cboListaDescuentos.DataSource = objConcepts.ListForWithDrawals.Tables(0)

                Me.cboListaDescuentos.DisplayMember = "Description"
                Me.cboListaDescuentos.ValueMember = "ConceptID"
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objConcepts = Nothing
            End Try
        End Function

        Private Sub cboListTreasuryAccounts_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboListTreasuryAccounts.SelectedIndexChanged
            If dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("BankAccountTypeId") = 2 Then
                Me.optChash.Enabled = False
                Me.optCheck.Enabled = True
                Me.optCheck.Checked = True
            ElseIf dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("BankAccountTypeId") = 3 Or dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("BankAccountTypeId") = 4 Or dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("BankAccountTypeId") = 6 Then
                Me.optChash.Enabled = True
                Me.optChash.Checked = True
                Me.optCheck.Checked = False
                Me.optCheck.Enabled = False
            Else
                Me.optChash.Enabled = True
                Me.optChash.Checked = True
                Me.optCheck.Checked = False
                Me.optCheck.Enabled = False
            End If

            If Me.optCheck.Checked Then
                Me.cboListStockCheck.Enabled = True
                Me.LoadCheque()
            Else
                Me.cboListStockCheck.Enabled = False
            End If

            Me.LoadTRM()
        End Sub

        Private Sub mLoadStock(ByVal strTreasuryAccounts As String, _
                               ByVal intBanckID As Integer)
            Dim objStockCheck As New Checks.clsCheckStock
            Dim dsStockCheck As DataSet

            Try
                With objStockCheck
                    .UdlFileName = gstrBackOfficeUDLName
                    .AccountNumber = strTreasuryAccounts
                    .BankID = intBanckID
                    .AgencyBranchID = gintTravelAgencyBranchID
                    dsStockCheck = .ListChecksToIssue()
                End With

                If dsStockCheck.Tables(0).Rows.Count = 0 Then
                    Me.cboListStockCheck.Enabled = False
                    Exit Sub
                Else

                    RemoveHandler cboListStockCheck.SelectedIndexChanged, AddressOf cboListStockCheck_SelectedIndexChanged

                    Me.cboListStockCheck.DataSource = Nothing
                    Me.cboListStockCheck.Items.Clear()
                    Me.cboListStockCheck.DataSource = dsStockCheck.Tables(0)
                    Me.cboListStockCheck.Refresh()
                    Me.cboListStockCheck.DisplayMember = "CheckNumber"
                    Me.cboListStockCheck.ValueMember = "ID"

                    AddHandler cboListStockCheck.SelectedIndexChanged, AddressOf cboListStockCheck_SelectedIndexChanged

                    Me.cboListStockCheck.Enabled = True
                    Me.cboListStockCheck.SelectedIndex = 1
                    Me.cboListStockCheck.SelectedIndex = 0

                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objStockCheck = Nothing
                dsStockCheck = Nothing
            End Try
        End Sub

        Private Sub LoadCheque()

            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
            objParameters = New Collection

            AddParameter("@intAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)

            AddParameter("@strAccountNumber", DbType.String, _
                ReturnAccountNumber(Me.cboListTreasuryAccounts.Text), ParameterDirection.Input)

            AddParameter("@intBankID", DbType.Int32, ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue), ParameterDirection.Input)
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objDatabase.SPName = "SP_ListChecksToIssue"

            If objDatabase.ExecuteSP(objParameters) Then

                dsCheques = objDatabase.Dataset

                RemoveHandler cboListStockCheck.SelectedIndexChanged, AddressOf cboListStockCheck_SelectedIndexChanged
                Me.cboListStockCheck.DataSource = dsCheques.Tables(0)
                Me.cboListStockCheck.DisplayMember = "CheckNumber"
                Me.cboListStockCheck.ValueMember = "ID"
                AddHandler cboListStockCheck.SelectedIndexChanged, AddressOf cboListStockCheck_SelectedIndexChanged

            Else

                MsgBox("Error " & _
                       objDatabase.ErrorNumber.ToString & _
                       objDatabase.ErrorDescription)

            End If

            objDatabase = Nothing

        End Sub

        Private Sub LoadTRM()
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim strCoinIATACode As String
            Me.txtTRM.Enabled = False
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)
                objTreasury.Number = ReturnAccountNumber(Me.cboListTreasuryAccounts.SelectedValue)
                objTreasury.LoadAccountCoin()
                strCoinIATACode = objTreasury.CoinIATACode

            Catch ex As Exception
                MsgBox("!No se pudo cargar la moneda de la cuenta¡")
            End Try

            Me.lblMonedaCuenta.Text = strCoinIATACode

            If mstrLocalCoin = strCoinIATACode Then
                Me.txtTRM.Enabled = False
                Me.txtTRM.Text = 0.0
            Else
                Try
                    Me.txtTRM.Enabled = True
                    objTreasury.UdlFileName = gstrBackOfficeUDLName
                    objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                    objTreasury.CoinIATACode = strCoinIATACode
                    objTreasury.LoadTRM()

                    If (objTreasury.TRM) > 0 Then
                        Me.txtTRM.Text = Format(objTreasury.TRM, "###,###,###.00")
                    Else
                        Me.txtTRM.Text = 0.0
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message) '"!No se pudo cargar el TRM para hoy¡"
                Finally
                    objTreasury = Nothing
                End Try
            End If
        End Sub

        Function ReturnBankID(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, 1, intPos - 1)
            Return strBankID
        End Function

        Function ReturnAccountNumber(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intPos + 1, intLen - intPos)
            Return strBankID
        End Function

        Private Sub txtValorDescuento_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValorDescuento.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtValorDescuento_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValorDescuento.LostFocus
            Me.txtValorDescuento.Text = FormatCurrency(CDec(Me.txtValorDescuento.Text), , TriState.UseDefault, TriState.UseDefault, TriState.UseDefault)
            Me.txtValorEgreso.Text = mdecTotalDevolucion
            Me.txtValorEgreso.Text = FormatCurrency(CDec(Me.txtValorEgreso.Text) - CDec(Me.txtValorDescuento.Text))
        End Sub

        Private Sub txtValorEgreso_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValorEgreso.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub cmdClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdClose.Click
            Call CloseForm()
        End Sub

        Private Sub cmdCargar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdCargar.Click
            Dim objDeposits As New Treasury.Treasury.clsDeposits
            If mintThirdpartyID > 0 Then
                Try
                    objDeposits.UdlFileName = gstrBackOfficeUDLName
                    objDeposits.ThirdPartyID = mintThirdpartyID
                    objDeposits.TravelAgencyBranchID = gintTravelAgencyBranchID
                    objDeposits.DepositCoinIATACode = Me.cboListCoins.SelectedValue
                    mdsDepositAll = objDeposits.ListRCDepositBalanceDevolution

                    StylesDeposits(mdsDepositAll)

                Catch ex As Exception
                    MessageBox.Show(ex.Message, Me.Text)
                Finally
                    objDeposits = Nothing
                End Try
            End If
        End Sub

        Private Function StylesDeposits(ByVal dsDataSetDeposits As DataSet)
            Me.grdGrilla.Refresh()

            Me.grdGrilla.DataSource = dsDataSetDeposits.Tables(0)
            Me.grdGrilla.TableStyles(0).MappingName = dsDataSetDeposits.Tables(0).TableName
            Me.grdGrilla.TableStyles(0).GridColumnStyles(0).MappingName = "ID"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(2).MappingName = "Amount"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(3).MappingName = "Saldo"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(4).MappingName = "TravelAgencyBranchID"
            Me.grdGrilla.TableStyles(0).GridColumnStyles(5).MappingName = "State"
        End Function

        Private Sub cboListStockCheck_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboListStockCheck.SelectedIndexChanged
            If Me.cboListStockCheck.Enabled = True Then
                If Me.cboListStockCheck.SelectedValue > 0 Then
                    Call CheckStates()
                End If
            End If
        End Sub

        Private Sub CheckStates()
            mArrCheckNumber(0) = mArrCheckNumber(1)
            mArrCheckNumber(1) = Me.cboListStockCheck.SelectedValue

            If mArrCheckNumber(0) > 0 Then
                Call UpDateCheckState(mArrCheckNumber(0), 1)
            End If

            Call UpDateCheckState(Me.cboListStockCheck.SelectedValue, 4)
        End Sub

        Private Sub UpDateCheckState(ByVal intID As Integer, ByVal intStateID As Integer)
            Dim objStockCheck As New Checks.clsCheckStock
            Dim dsStockCheck As DataSet

            Try
                With objStockCheck
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = intID
                    .StateID = intStateID
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .UpDateCheckState()
                End With
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End Sub

        Private Sub cmdAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAdd.Click
            Dim drDeposit As DataRow
            Dim decValorEgreso As Decimal
            Dim document As String

            If Not Me.grdGrilla.DataSource Is Nothing Then
                If Me.grdGrilla.DataSource.rows.count > 0 Then
                    drDeposit = mdsDeposit.Tables(0).NewRow
                    drDeposit.Item("DepositID") = Me.grdGrilla.Item(Me.grdGrilla.CurrentCell.RowNumber, 0)
                    drDeposit.Item("DocumentNumber") = Me.grdGrilla.Item(Me.grdGrilla.CurrentCell.RowNumber, 1)
                    document = Me.grdGrilla.Item(Me.grdGrilla.CurrentCell.RowNumber, 1)
                    drDeposit.Item("Amount") = Me.grdGrilla.Item(Me.grdGrilla.CurrentCell.RowNumber, 2)
                    drDeposit.Item("Saldo") = Me.grdGrilla.Item(Me.grdGrilla.CurrentCell.RowNumber, 3)
                    drDeposit.Item("TravelAgencyBranchID") = Me.grdGrilla.Item(Me.grdGrilla.CurrentCell.RowNumber, 4)
                    drDeposit.Item("State") = Me.grdGrilla.Item(Me.grdGrilla.CurrentCell.RowNumber, 5)

                    decValorEgreso = CDec(Me.txtValorEgreso.Text) + Me.grdGrilla.Item(Me.grdGrilla.CurrentCell.RowNumber, 3)
                    mdecTotalDevolucion = CDec(Me.txtValorEgreso.Text) + Me.grdGrilla.Item(Me.grdGrilla.CurrentCell.RowNumber, 3)

                    Me.txtValorEgreso.Text = Format(decValorEgreso, "###,###,###,###.00")

                    mdsDeposit.Tables("Deposit").Rows.Add(drDeposit)
                    mdsDepositAll.Tables(0).Rows.Remove(ToRemoveFromInvoicewithBalance)

                    StyleGridInvoice()
                    UpdateObservation(document, 1)
                End If
            End If
        End Sub

        Private Function UpdateObservation(ByVal Document As String, ByVal Operation As Integer)
            Dim FindPosition
            'To add document to observation send 1 in Operation Parameter, to remo ve send other num
            If Operation = 1 Then
                'validate the defult text "Aplicacion de deposito"
                If InStr(Me.ObservationText.Text, "Devolución Depósito: ", CompareMethod.Text) > 0 Then
                    Me.ObservationText.Text = Me.ObservationText.Text & "/" & Document
                Else
                    Me.ObservationText.Text = "Devolución Depósito: " & Document
                End If
            Else
                FindPosition = InStr(Me.ObservationText.Text, Document, CompareMethod.Text)
                If Me.ObservationText.Text.Length = FindPosition And FindPosition <> 22 Then
                    Me.ObservationText.Text = Me.ObservationText.Text.Substring(0, FindPosition - Document.Length - 1)
                ElseIf Me.ObservationText.Text.Length = FindPosition And FindPosition = 22 Then
                    Me.ObservationText.Text = ""

                Else
                    If Len(Me.ObservationText.Text) >= FindPosition + Document.Length Then
                        Me.ObservationText.Text = Me.ObservationText.Text.Substring(0, FindPosition - 1) & _
                                                  Me.ObservationText.Text.Substring(FindPosition + Document.Length)
                    End If
                End If
            End If
        End Function
        Private Function ToRemoveFromInvoicewithBalance() As DataRow
            Dim dtRow() As DataRow
            dtRow = mdsDepositAll.Tables(0).Select("ID='" & Me.grdGrilla.Item(Me.grdGrilla.CurrentCell.RowNumber, 0) & "'")
            Return dtRow(0)
        End Function

        Private Sub StyleGridInvoice()
            Me.grdGrilla1.DataSource = mdsDeposit.Tables(0)
            Me.grdGrilla1.TableStyles(0).MappingName = mdsDeposit.Tables(0).TableName
            Me.grdGrilla1.TableStyles(0).GridColumnStyles(0).MappingName = "DepositID"
            Me.grdGrilla1.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
            Me.grdGrilla1.TableStyles(0).GridColumnStyles(2).MappingName = "Amount"
            Me.grdGrilla1.TableStyles(0).GridColumnStyles(3).MappingName = "Saldo"
            Me.grdGrilla1.TableStyles(0).GridColumnStyles(4).MappingName = "TravelAgencyBranchID"
            Me.grdGrilla1.TableStyles(0).GridColumnStyles(5).MappingName = "State"
        End Sub

        Private Sub cmdDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdDelete.Click
            Dim drDeposit As DataRow
            Dim decValorEgreso As Decimal
            Dim Document As String

            If Not Me.grdGrilla1.DataSource Is Nothing Then
                If Me.grdGrilla1.DataSource.rows.count > 0 Then
                    drDeposit = mdsDepositAll.Tables(0).NewRow
                    drDeposit.Item("ID") = Me.grdGrilla1.Item(Me.grdGrilla1.CurrentCell.RowNumber, 0)
                    drDeposit.Item("DocumentNumber") = Me.grdGrilla1.Item(Me.grdGrilla1.CurrentCell.RowNumber, 1)
                    Document = Me.grdGrilla1.Item(Me.grdGrilla1.CurrentCell.RowNumber, 1)
                    drDeposit.Item("Amount") = Me.grdGrilla1.Item(Me.grdGrilla1.CurrentCell.RowNumber, 2)
                    drDeposit.Item("Saldo") = Me.grdGrilla1.Item(Me.grdGrilla1.CurrentCell.RowNumber, 3)
                    drDeposit.Item("TravelAgencyBranchID") = Me.grdGrilla1.Item(Me.grdGrilla1.CurrentCell.RowNumber, 4)
                    drDeposit.Item("State") = Me.grdGrilla1.Item(Me.grdGrilla1.CurrentCell.RowNumber, 5)

                    decValorEgreso = CDec(Me.txtValorEgreso.Text) - Me.grdGrilla1.Item(Me.grdGrilla1.CurrentCell.RowNumber, 3)

                    If decValorEgreso <= 0 Then
                        decValorEgreso = 0
                    End If

                    Me.txtValorEgreso.Text = Format(decValorEgreso, "###,###,###,###.00")

                    mdsDepositAll.Tables(0).Rows.Add(drDeposit)
                    mdsDeposit.Tables(0).Rows.Remove(ToRemoveFromInvoicewithBalance1)

                    StylesDeposits(mdsDepositAll)
                    UpdateObservation(Document, 0)
                End If
            End If
        End Sub

        Private Function ToRemoveFromInvoicewithBalance1() As DataRow
            Dim dtRow() As DataRow
            dtRow = mdsDeposit.Tables(0).Select("DepositID='" & Me.grdGrilla1.Item(Me.grdGrilla1.CurrentCell.RowNumber, 0) & "'")
            Return dtRow(0)
        End Function

        Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOK.Click
            If ValidateSave() = True Then
                Call SaveItem()
            End If
        End Sub

        Private Function ValidateSave() As Boolean
            If Me.optCheck.Checked = True And Me.cboListStockCheck.Enabled = False Then
                MsgBox("!La cuenta no tiene cheques", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If Me.optCheck.Checked = True And Me.cboListStockCheck.Enabled = True And Me.cboListStockCheck.SelectedValue = Nothing Then
                MsgBox("!La cuenta no tiene cheques", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If CDec(Me.txtValorEgreso.Text) < 0 Then
                MsgBox("!No puede realizar devoluciones negativas!", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If CDec(Me.txtValorEgreso.Text) <= 0 Then
                MsgBox("!No existe saldo a devolver!", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If Me.grdGrilla1.DataSource Is Nothing Then
                MsgBox("!No a selecionado Depósitos a Devolver!", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If Len(Me.txtBeneficiary.Text) = 0 Then
                MsgBox("¡Debe digitar un beneficiario!")
                Return False
                Exit Function
            End If

            'If Me.lblMonedaCuenta.Text <> Me.cboListCoins.Text Then
            If Me.lblMonedaCuenta.Text <> Me.cboListCoins.SelectedValue Then
                MsgBox("¡Debe selecionar una cuenta de la misma moneda que los depositos!")
                Return False
                Exit Function
            End If

            If Me.txtTRM.Enabled = True Then
                If Not IsNumeric(Me.txtTRM.Text) Then
                    MsgBox("!Debe ingresar una Tasa de Cambio Valida!", MsgBoxStyle.Exclamation)
                    Return False
                    Exit Function
                ElseIf CDec(Me.txtTRM.Text) <= 0 Then
                    MsgBox("!Debe ingresar una Tasa de Cambio Valida!", MsgBoxStyle.Exclamation)
                    Return False
                    Exit Function
                End If
            End If

            If Not VerifyIfDateClosed() Then
                MsgBox("No se puede realizar la devolución" & ". ¡Ya existe cierre de caja!", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            If Not VerifyConceptOK() Then
                MsgBox("No se puede realizar la devolución" & ". ¡Revise la configuración del concepto seleccionado en el campo Descuentos!", MsgBoxStyle.Exclamation)
                Return False
                Exit Function
            End If

            Return True
        End Function

        Private Function VerifyIfDateClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Dim intID As Integer
            Dim intIdexfOfSelectedItem As DataRowView = Me.cboListTreasuryAccounts.SelectedItem
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = ReturnAccountNumber(Me.cboListTreasuryAccounts.SelectedValue)
                    .DateIssue = New Date(Now.Year, Now.Month, Now.Day)
                    intID = CInt(intIdexfOfSelectedItem.Item("TreasuryAccountsID"))
                    .TreasuryAccountsID = intID
                End With

                Return objTreasury.VerifyIFClosedNew

            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function VerifyConceptOK() As Boolean
            Dim objTreasury As New Treasury.clsClosing

            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .ConceptId = cboListaDescuentos.SelectedValue
                End With

                Return objTreasury.VerifyDiscountConceptOK

            Catch ex As Exception
                'MsgBox(ex.Message)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub SaveItem()
            Dim objWithdrawals As New Treasury.TreasuryWithdrawal
            Call UpDatetConcept()
            Try
                If ClosingCOntable(Now) = True Then
                    Dim strNumeroMan As String
                    strNumeroMan = NumeraciónManual()

                    While strNumeroMan Is Nothing
                        strNumeroMan = NumeraciónManual()
                    End While

                    If strNumeroMan = "NO" Then

                        MessageBox.Show("Problemas con su consecutivo manual", _
                            "Depositos", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If

                    If Len(strNumeroMan) = 0 Then
                        strNumeroMan = "0"
                    End If

                    With objWithdrawals
                        .UdlFileName = gstrBackOfficeUDLName
                        .TravelAgencyBranchID = gintTravelAgencyBranchID
                        .AccountNumber = ReturnAccountNumber(Me.cboListTreasuryAccounts.Text)
                        .BankID = ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue)
                       
                        .Beneficiary = Me.txtBeneficiary.Text
                        .Observation = Me.ObservationText.Text
                        .CheckStockID = Me.cboListStockCheck.SelectedValue
                        .ThirdPartyID = mintThirdpartyID
                        .AccountingDocumentID = 5
                        .TreasuryTransactionTypeID = 1 '**Egreso Cheque
                        .TRM = CDec(Me.txtTRM.Text)
                        .ValueChechk = CDec(Me.txtValorEgreso.Text)
                        .DocumId=Convert.ToInt32(mdsDeposit.Tables(0).Rows(0)("DepositID"))
                        If Me.cboListStockCheck.Enabled = True Then
                            .CheckID = Me.cboListStockCheck.SelectedValue
                            .CheckNumber = CType(Me.cboListStockCheck.Text, Integer)
                        Else
                            .CheckID = 0
                            .CheckNumber = 0
                        End If

                        'Datasets
                        .ConceptDataset = Nothing
                        .ConceptDataset = mdsConcepts
                        .dsDeposit = Nothing
                        .dsDeposit = mdsDeposit
                        '*************************

                        ''''Numeración manual
                        .DocumentNumber = strNumeroMan
                
                        If Me.optCheck.Checked = True Then
                            If objWithdrawals.VerifyIfCheckInStock() > 0 Then
                                If objWithdrawals.VerifyIfTreasuryBalance >= CType(Me.txtValorEgreso.Text, Decimal) Then
                                    .SaveDepositDevolution1(gstrUsuario, 1)  ' ****Cheque
                                    mintDocumentNumber = .DocumentNumber
                                    mintDocumentId = .DocumId
                                    If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                        Call OpenPrintOutcome(.BankID, .AccountNumber, .ValueChechk)
                                    End If
                                Else
                                    .SaveDepositDevolution1(gstrUsuario, 2)
                                    mintDocumentNumber = .DocumentNumber
                                    mintDocumentId = .DocumId
                                    If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                        OpenPrintOutcome(.BankID, .AccountNumber, .ValueChechk)
                                    End If

                                End If
                            Else
                                MsgBox("!Ese stock no contiene más cheques¡")
                                Exit Sub
                            End If
                        End If

                        If Me.optChash.Checked = True Then
                            If VerifyBankAccountType(objWithdrawals.AccountNumber, objWithdrawals.BankID) <> 2 Then
                                If objWithdrawals.VerifyIfTreasuryBalance < CType(Me.txtValorEgreso.Text, Decimal) Then
                                    MsgBox("¡En este tipo de Cuenta no se puede hacer sobre giros!")
                                    Exit Sub
                                Else
                                    .SaveDepositDevolution1(gstrUsuario, 2)
                                    mintDocumentNumber = .DocumentNumber
                                    mintDocumentId = .DocumId
                                    If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                        OpenPrintOutcome(.BankID, .AccountNumber, .ValueChechk)
                                    End If
                                End If
                            Else
                                .SaveDepositDevolution1(gstrUsuario, 2)
                                mintDocumentNumber = .DocumentNumber
                                mintDocumentId = .DocumId
                                If MsgBox("¡El egreso número:" & " " & mintDocumentNumber.ToString & " " & "ha sido Guardado!, ¿desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                    OpenPrintOutcome(.BankID, .AccountNumber, .ValueChechk)
                                End If
                            End If

                            mintDocumentNumber = .DocumentNumber
                            mdsConcepts = Nothing
                        End If
                    End With

                    Call CloseForm()
                Else
                    MessageBox.Show("Fecha de Devolución Depósito menor a la fecha de Cierre Contable", "Depósitos Cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objWithdrawals = Nothing
            End Try
        End Sub

        Private Function NumeraciónManual() As String
            Dim strNumero As String = ""
            'verificamos si la numeración es manual
            Dim blnNumeroManual As Boolean

            'cboListTreasuryAccounts
            ' validamos si el consecutivo es el número del cheque
            If dsCuenta.Tables(0).Rows(cboListTreasuryAccounts.SelectedIndex).Item("bitConseCheque") = True _
                And Me.optCheck.Checked Then

                strNumero = Me.cboListStockCheck.Text

            Else

                Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments

                objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
                objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
                objAccountingDocuments.AccountingDocumentID = 5   '(Egreso)
                objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

                Try

                    objAccountingDocuments.Load()
                    blnNumeroManual = objAccountingDocuments.Manual

                    If blnNumeroManual Then

                        strNumero = "0"

                        Dim message, title, defaultValue As String

                        message = "Entre el número del Egreso"
                        title = "Número"
                        defaultValue = ""
                        strNumero = InputBox(message, title, defaultValue)

                    End If

                Catch ex As Exception

                    MessageBox.Show("Imposible validar el documento", "Egreso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Function

                End Try

            End If      ' fin del consecutivo del cheque


            ' es del cheque
            If blnNumeroManual = False And strNumero <> "" Then

                If Len(strNumero) = 0 Or Len(strNumero) > 10 Then
                    MsgBox("Número de Egreso no válido" & Chr(13) & "Mín 1 caracter, Máx 10")
                    strNumero = "NO"
                    Exit Function
                End If


                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_getNumeroCta"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                AddParameter("@intDocumento", DbType.Int32, 5, ParameterDirection.Input)
                AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)
                AddParameter("@BankID", DbType.Int32, ReturnBankID(Me.cboListTreasuryAccounts.SelectedValue), ParameterDirection.Input)
                AddParameter("@AccountNumber", DbType.String, ReturnAccountNumber(Me.cboListTreasuryAccounts.Text), ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim intEsta As Integer

                    intEsta = objParameters.Item(4).value()

                    If intEsta = 1 Then

                        MessageBox.Show("El número del egreso ya existe", _
                            "CXP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        strNumero = "NO"
                        Return strNumero
                        Exit Function
                    End If
                End If
            End If

            ' validaciones
            If blnNumeroManual Then

                If Not IsNumeric(strNumero) Then  'que sea numerico
                    MsgBox("El número del egreso no puede contener caracteres")
                    strNumero = "NO"
                    strNumero = NumeraciónManual()
                    Exit Function
                End If

                If Len(strNumero) = 0 Or Len(strNumero) > 10 Then
                    MsgBox("Número de Egreso no válido" & Chr(13) & "Mín 1 caracter, Máx 10")
                    strNumero = "NO"
                    strNumero = NumeraciónManual()
                    Exit Function
                End If

                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_getNumero"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                objParameters = New Collection

                AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                AddParameter("@intDocumento", DbType.Int32, 5, ParameterDirection.Input)
                AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)

                If objDatabase.ExecuteSP(objParameters) Then

                    Dim intEsta As Integer

                    intEsta = objParameters.Item(4).value()

                    If intEsta = 1 Then

                        MessageBox.Show("El número del egreso ya existe", _
                            "Depositos", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        strNumero = "NO"
                        strNumero = NumeraciónManual()
                        Exit Function

                    End If

                End If

                'objTreasury.DocumentNumber = Val(strNumero)

            End If

            ''''''''''''''''''''''''''''''''''''''''''
            Return strNumero

        End Function

        Private Function UpDatetConcept()
            Dim intIndex As Integer
            Dim dtDataTable As DataTable
            Dim dcDataColumn As DataColumn
            Dim objRow As DataRow
            Dim decValorDevolucion As Decimal

            mdsConcepts.Tables(0).Rows.Clear()

            decValorDevolucion = 0

            For intIndex = 0 To mdsDeposit.Tables(0).Rows.Count - 1
                decValorDevolucion = decValorDevolucion + mdsDeposit.Tables(0).Rows(intIndex).Item("Saldo")
            Next

            objRow = mdsConcepts.Tables(0).NewRow
            objRow("ConceptID") = 20
            objRow("Description") = "Devolución de Deposito"
            objRow("Amount") = decValorDevolucion
            mdsConcepts.Tables(0).Rows.Add(objRow)


            If CDec(Me.txtValorDescuento.Text) > 0 Then
                objRow = mdsConcepts.Tables(0).NewRow
                objRow("ConceptID") = Me.cboListaDescuentos.SelectedValue
                objRow("Description") = Me.cboListaDescuentos.SelectedText
                objRow("Amount") = CDec(Me.txtValorDescuento.Text)
                mdsConcepts.Tables(0).Rows.Add(objRow)
            End If
        End Function

        Private Function ClosingCOntable(ByVal dtDate As DateTime) As Boolean
            Dim objDateOfClosing As CountableMovement.clDateOfClosing
            Dim datClosingDate As DateTime

            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Try
                objDateOfClosing.Load()
                datClosingDate = New Date(objDateOfClosing.Year, objDateOfClosing.Month, objDateOfClosing.Day)
                If DateDiff(DateInterval.Day, datClosingDate, dtDate) <= 0 Then
                    Return False
                Else
                    Return True
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible traer fecha de Cierre", "Facturacion", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Finally
                objDateOfClosing = Nothing
            End Try
        End Function

        Private Function NumeracionManual() As Integer
            'verificamos si la numeración es manual

            Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments

            objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
            objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
            objAccountingDocuments.AccountingDocumentID = 5   '(Egreso)
            objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

            Try

                objAccountingDocuments.Load()
                mblnNumeroManual = objAccountingDocuments.Manual

            Catch ex As Exception

                MessageBox.Show("Imposible validar el documento", "Egreso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function

            End Try

            If mblnNumeroManual Then

                ' objTreasury.Manual = 1
            Else
                'objTreasury.Manual = 0

            End If

            Dim strNumero As String = ""
            If mblnNumeroManual Then

                Dim message, title, defaultValue As String

                message = "Entre el número del Egreso"
                title = "Número"
                defaultValue = ""

                strNumero = InputBox(message, title, defaultValue)

                If Not IsNumeric(strNumero) Then  'que sea numerico
                    MsgBox("El número del egreso no puede contener caracteres")
                    Exit Function
                End If

                If Len(strNumero) = 0 Then
                    MsgBox("Debe digitar el número del Egreso")
                    Exit Function

                Else

                    Dim objDatabase As New DataBaseCompV2.clsDbOperation
                    objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                    objDatabase.SPName = "sp_getNumero"
                    objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                    objParameters = New Collection

                    AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                    AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                    AddParameter("@intDocumento", DbType.Int32, 5, ParameterDirection.Input)
                    AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)

                    If objDatabase.ExecuteSP(objParameters) Then

                        Dim intEsta As Integer

                        intEsta = objParameters.Item(4).value()

                        If intEsta = 1 Then

                            MsgBox("El número del egreso ya existe")
                            Exit Function

                        End If

                    End If

                    'objTreasury.DocumentNumber = Val(strNumero)

                End If
            End If

            Dim intDN As Integer = 0
            If Len(strNumero) > 0 Then
                intDN = CInt(strNumero)
            Else
                intDN = 0
            End If

            Return intDN
        End Function

        Private Sub OpenPrintOutcome(ByVal intBankID As Integer, ByVal strAccountNumber As String, ByVal decValue As Decimal)
            Dim objForm As New frmPrintOutcome
            objForm.DocumentNumber = mintDocumentNumber
            objForm.DocumentId = mintDocumentId.ToString
            objForm.AccountNumber = strAccountNumber
            objForm.Value = decValue
            objForm.BankID = intBankID
            objForm.EnableOnlyPdf = True
            'objForm.MdiParent = Me.MdiParent

            If Me.optCheck.Checked = True Then
                objForm.ReportType = 1
            Else
                objForm.ReportType = 2
            End If

            objForm.ShowDialog()
            'objForm.Show()
            '        objForm = Nothing
        End Sub

        Private Function VerifyBankAccountType(ByVal strAccount As String, ByVal IntBankID As Integer) As Integer
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try

                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.Number = strAccount
                objTreasury.BankID = IntBankID
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.VerifyBankAccountType()
                Return objTreasury.ID()

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub txtTRM_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTRM.Leave
            If IsNumeric(Me.txtTRM.Text) Then
                Me.txtTRM.Text = Format(CDec(Me.txtTRM.Text), "###,###,###,###.00")
            End If
        End Sub

        Private Sub loadTRM(ByVal CoinIataCode As String)
            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparam1 As SqlClient.SqlParameter

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objParameters = New Collection

            AddParameter("@trmDate", DbType.DateTime, Now.ToShortDateString, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@CoinIATACode", DbType.String, CoinIataCode, ParameterDirection.Input)
            AddParameter("@TRMVALUE", DbType.Double, 0, ParameterDirection.InputOutput)

            objDatabase.SPName = "sp_LOADTRMAdmin"

            If objDatabase.ExecuteSP(objParameters) Then
                ' objparam1 = objParameters.Item(objParameters.Count)
                Me.txtTRM.Text = objParameters.Item(objParameters.Count).Value
                txtTRM.Text = Format(CDec(txtTRM.Text), "###,###.00")
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Sub
    End Class

End Namespace
