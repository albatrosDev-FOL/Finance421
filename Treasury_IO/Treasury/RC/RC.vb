Imports CrystalDecisions.CrystalReports.Engine
Imports System
Imports DB_Component_V2
Imports System.Drawing.Printing
Imports CrystalDecisions.Shared
Imports BackOffice.Backoffice
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class frmRC
        Inherits IntegraMenuUserC.ucIntegraBase
        Public Event Desechar(ByVal TagID As Integer)
        Private AccountNumber As String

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
        Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
        Friend WithEvents cmdSearchCustomer As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents lblCustomer As IntegraMenuUserC.uscLabel
		Friend WithEvents grbBills As System.Windows.Forms.GroupBox
		Friend WithEvents lblTotal As IntegraMenuUserC.uscLabel
		Friend WithEvents txtTotal As System.Windows.Forms.TextBox
		Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
		Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
		Friend WithEvents txtTotalBills As System.Windows.Forms.TextBox
		Friend WithEvents txtTotalConcepts As System.Windows.Forms.TextBox
		Friend WithEvents Label4 As IntegraMenuUserC.uscLabel
		Friend WithEvents txtIdentification As System.Windows.Forms.TextBox
		Friend WithEvents txtFirstName As System.Windows.Forms.TextBox
		Friend WithEvents Label5 As IntegraMenuUserC.uscLabel
		Friend WithEvents txtLastname As System.Windows.Forms.TextBox
		Friend WithEvents btnConcepts As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
		Friend WithEvents tabDetail As System.Windows.Forms.TabPage
		Friend WithEvents tabList As System.Windows.Forms.TabPage
		Friend WithEvents gbPayments As System.Windows.Forms.GroupBox
		Friend WithEvents lblCards As IntegraMenuUserC.uscLabel
		Friend WithEvents cmdAddPayment As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents lblValue As IntegraMenuUserC.uscLabel
		Friend WithEvents lblPayment As IntegraMenuUserC.uscLabel
		Friend WithEvents grdPayment As System.Windows.Forms.DataGrid
		Friend WithEvents cboPaymentMethodS As System.Windows.Forms.ComboBox
		Friend WithEvents txtValueToPay As System.Windows.Forms.TextBox
		Friend WithEvents lblTotalPaymentAmount As IntegraMenuUserC.uscLabel
		Friend WithEvents txtTotalPaymetMethods As System.Windows.Forms.TextBox
		Friend WithEvents grbDestinationAccounts As System.Windows.Forms.GroupBox
		Friend WithEvents cboTCAccountNumber As System.Windows.Forms.ComboBox
		Friend WithEvents lblTCAccountNumber As IntegraMenuUserC.uscLabel
		Friend WithEvents cboCashAccountNumber As System.Windows.Forms.ComboBox
		Friend WithEvents lblCashTreassuryAccount As IntegraMenuUserC.uscLabel
		Friend WithEvents btnBills As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents dtGridInvoice As System.Windows.Forms.DataGrid
		Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
		Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
		Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
		Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
		Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
		Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
		Friend WithEvents DataGridTableStyle2 As System.Windows.Forms.DataGridTableStyle
		Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
		Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
		Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
		Friend WithEvents lblVoucher As IntegraMenuUserC.uscLabel
		Friend WithEvents txtVoucher As System.Windows.Forms.TextBox
		Friend WithEvents dgrGrid As System.Windows.Forms.DataGrid
		Friend WithEvents A As System.Windows.Forms.DataGridTableStyle
		Friend WithEvents DataGridTableStyle4 As System.Windows.Forms.DataGridTableStyle
		Friend WithEvents DataGridTableStyle5 As System.Windows.Forms.DataGridTableStyle
		Friend WithEvents dgsCustomerPayedRC As System.Windows.Forms.DataGridTableStyle
		Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
		Friend WithEvents DataGridTextBoxColumn21 As System.Windows.Forms.DataGridTextBoxColumn
		Friend WithEvents DataGridTextBoxColumn22 As System.Windows.Forms.DataGridTextBoxColumn
		Friend WithEvents btnAnullateRC As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
		Friend WithEvents btnDelete As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents cboCreditCardClass As System.Windows.Forms.ComboBox
		Friend WithEvents txtCardNumber As System.Windows.Forms.TextBox
		Friend WithEvents txtTRM As System.Windows.Forms.TextBox
		Friend WithEvents lblTRM As IntegraMenuUserC.uscLabel
		Friend WithEvents txtObservation As System.Windows.Forms.TextBox
		Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
		Friend WithEvents lblRCDate As IntegraMenuUserC.uscLabel
		Friend WithEvents dtmDate As System.Windows.Forms.DateTimePicker
		Friend WithEvents Label6 As IntegraMenuUserC.uscLabel
		Friend WithEvents cboListCoins As System.Windows.Forms.ComboBox
		Friend WithEvents cmdPrint As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents chkBox As System.Windows.Forms.CheckBox
        Friend WithEvents dgtcTreasuryDocumentId As System.Windows.Forms.DataGridTextBoxColumn
        Private WithEvents PrintViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
        Friend WithEvents Tabprint As System.Windows.Forms.TabPage
        Friend WithEvents imgListToolBar As System.Windows.Forms.ImageList
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents chkOriginal As System.Windows.Forms.CheckBox
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DsRolOpcion1 As Rol.dsRolOpcion
        Friend WithEvents DsRolOpcion2 As Rol.dsRolOpcion
        Friend WithEvents Panel2 As System.Windows.Forms.Panel
        Friend WithEvents Panel1 As System.Windows.Forms.Panel
        Friend WithEvents UscIntegraBoton1 As IntegraMenuUserC.uscIntegraBoton
		Friend WithEvents pnlGrillaRecibos As Panel
		Friend WithEvents pnlBotones As Panel
		Friend WithEvents btnExportar As IntegraMenuUserC.uscIntegraBoton

		<System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRC))
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Label6 = New IntegraMenuUserC.uscLabel()
        Me.cboListCoins = New System.Windows.Forms.ComboBox()
        Me.lblRCDate = New IntegraMenuUserC.uscLabel()
        Me.dtmDate = New System.Windows.Forms.DateTimePicker()
        Me.Label1 = New IntegraMenuUserC.uscLabel()
        Me.txtObservation = New System.Windows.Forms.TextBox()
        Me.Label5 = New IntegraMenuUserC.uscLabel()
        Me.txtLastname = New System.Windows.Forms.TextBox()
        Me.Label4 = New IntegraMenuUserC.uscLabel()
        Me.txtIdentification = New System.Windows.Forms.TextBox()
        Me.lblCustomer = New IntegraMenuUserC.uscLabel()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.cmdSearchCustomer = New IntegraMenuUserC.uscIntegraBoton()
        Me.cboCashAccountNumber = New System.Windows.Forms.ComboBox()
        Me.grbBills = New System.Windows.Forms.GroupBox()
        Me.dtGridInvoice = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.btnBills = New IntegraMenuUserC.uscIntegraBoton()
        Me.Label3 = New IntegraMenuUserC.uscLabel()
        Me.txtTotalBills = New System.Windows.Forms.TextBox()
        Me.btnConcepts = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtTotalConcepts = New System.Windows.Forms.TextBox()
        Me.Label2 = New IntegraMenuUserC.uscLabel()
        Me.grdPayment = New System.Windows.Forms.DataGrid()
        Me.DataGridTableStyle2 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.tabListDetail = New System.Windows.Forms.TabControl()
        Me.tabList = New System.Windows.Forms.TabPage()
        Me.pnlGrillaRecibos = New System.Windows.Forms.Panel()
        Me.dgrGrid = New System.Windows.Forms.DataGrid()
        Me.A = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTableStyle4 = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTableStyle5 = New System.Windows.Forms.DataGridTableStyle()
        Me.dgsCustomerPayedRC = New System.Windows.Forms.DataGridTableStyle()
        Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn21 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn22 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.dgtcTreasuryDocumentId = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
        Me.pnlBotones = New System.Windows.Forms.Panel()
        Me.btnAnullateRC = New IntegraMenuUserC.uscIntegraBoton()
        Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton()
        Me.chkOriginal = New System.Windows.Forms.CheckBox()
        Me.tabDetail = New System.Windows.Forms.TabPage()
        Me.grbDestinationAccounts = New System.Windows.Forms.GroupBox()
        Me.chkBox = New System.Windows.Forms.CheckBox()
        Me.lblTRM = New IntegraMenuUserC.uscLabel()
        Me.txtTRM = New System.Windows.Forms.TextBox()
        Me.lblCashTreassuryAccount = New IntegraMenuUserC.uscLabel()
        Me.lblTCAccountNumber = New IntegraMenuUserC.uscLabel()
        Me.cboTCAccountNumber = New System.Windows.Forms.ComboBox()
        Me.gbPayments = New System.Windows.Forms.GroupBox()
        Me.cboCreditCardClass = New System.Windows.Forms.ComboBox()
        Me.btnDelete = New IntegraMenuUserC.uscIntegraBoton()
        Me.txtCardNumber = New System.Windows.Forms.TextBox()
        Me.lblVoucher = New IntegraMenuUserC.uscLabel()
        Me.txtVoucher = New System.Windows.Forms.TextBox()
        Me.txtTotalPaymetMethods = New System.Windows.Forms.TextBox()
        Me.lblTotalPaymentAmount = New IntegraMenuUserC.uscLabel()
        Me.lblCards = New IntegraMenuUserC.uscLabel()
        Me.cmdAddPayment = New IntegraMenuUserC.uscIntegraBoton()
        Me.lblValue = New IntegraMenuUserC.uscLabel()
        Me.txtValueToPay = New System.Windows.Forms.TextBox()
        Me.lblPayment = New IntegraMenuUserC.uscLabel()
        Me.cboPaymentMethodS = New System.Windows.Forms.ComboBox()
        Me.lblTotal = New IntegraMenuUserC.uscLabel()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.Tabprint = New System.Windows.Forms.TabPage()
        Me.UscIntegraBoton1 = New IntegraMenuUserC.uscIntegraBoton()
        Me.btnExportar = New IntegraMenuUserC.uscIntegraBoton()
        Me.PrintViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Me.imgListToolBar = New System.Windows.Forms.ImageList(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.DsRolOpcion1 = New Rol.dsRolOpcion()
        Me.DsRolOpcion2 = New Rol.dsRolOpcion()
        Me.GroupBox3.SuspendLayout
        Me.grbBills.SuspendLayout
        CType(Me.dtGridInvoice,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.grdPayment,System.ComponentModel.ISupportInitialize).BeginInit
        Me.tabListDetail.SuspendLayout
        Me.tabList.SuspendLayout
        Me.pnlGrillaRecibos.SuspendLayout
        CType(Me.dgrGrid,System.ComponentModel.ISupportInitialize).BeginInit
        Me.pnlBotones.SuspendLayout
        Me.tabDetail.SuspendLayout
        Me.grbDestinationAccounts.SuspendLayout
        Me.gbPayments.SuspendLayout
        Me.Tabprint.SuspendLayout
        CType(Me.DsRolOpcion1,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DsRolOpcion2,System.ComponentModel.ISupportInitialize).BeginInit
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
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Controls.Add(Me.cboListCoins)
        Me.GroupBox3.Controls.Add(Me.lblRCDate)
        Me.GroupBox3.Controls.Add(Me.dtmDate)
        Me.GroupBox3.Controls.Add(Me.Label1)
        Me.GroupBox3.Controls.Add(Me.txtObservation)
        Me.GroupBox3.Controls.Add(Me.Label5)
        Me.GroupBox3.Controls.Add(Me.txtLastname)
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Controls.Add(Me.txtIdentification)
        Me.GroupBox3.Controls.Add(Me.lblCustomer)
        Me.GroupBox3.Controls.Add(Me.txtFirstName)
        Me.GroupBox3.Controls.Add(Me.cmdSearchCustomer)
        Me.GroupBox3.Location = New System.Drawing.Point(6, 2)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.GroupBox3.Size = New System.Drawing.Size(1736, 158)
        Me.GroupBox3.TabIndex = 10001
        Me.GroupBox3.TabStop = false
        '
        'Label6
        '
        Me.Label6.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label6.AutoSize = true
        Me.Label6.Location = New System.Drawing.Point(11, 112)
        Me.Label6.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(90, 26)
        Me.Label6.TabIndex = 1000018
        Me.Label6.Text = "Moneda"
        '
        'cboListCoins
        '
        Me.cboListCoins.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.cboListCoins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboListCoins.Location = New System.Drawing.Point(236, 110)
        Me.cboListCoins.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboListCoins.Name = "cboListCoins"
        Me.cboListCoins.Size = New System.Drawing.Size(95, 34)
        Me.cboListCoins.TabIndex = 6
        '
        'lblRCDate
        '
        Me.lblRCDate.AutoSize = true
        Me.lblRCDate.Location = New System.Drawing.Point(856, 18)
        Me.lblRCDate.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblRCDate.Name = "lblRCDate"
        Me.lblRCDate.Size = New System.Drawing.Size(78, 26)
        Me.lblRCDate.TabIndex = 66
        Me.lblRCDate.Text = "Fecha:"
        '
        'dtmDate
        '
        Me.dtmDate.Location = New System.Drawing.Point(971, 10)
        Me.dtmDate.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dtmDate.MaxDate = New Date(9998, 1, 1, 0, 0, 0, 0)
        Me.dtmDate.MinDate = New Date(1990, 1, 1, 0, 0, 0, 0)
        Me.dtmDate.Name = "dtmDate"
        Me.dtmDate.Size = New System.Drawing.Size(433, 32)
        Me.dtmDate.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(366, 112)
        Me.Label1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(140, 26)
        Me.Label1.TabIndex = 64
        Me.Label1.Text = "Observación:"
        '
        'txtObservation
        '
        Me.txtObservation.Location = New System.Drawing.Point(531, 112)
        Me.txtObservation.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtObservation.MaxLength = 90
        Me.txtObservation.Name = "txtObservation"
        Me.txtObservation.Size = New System.Drawing.Size(873, 32)
        Me.txtObservation.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(856, 64)
        Me.Label5.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(96, 26)
        Me.Label5.TabIndex = 62
        Me.Label5.Text = "Apellido:"
        '
        'txtLastname
        '
        Me.txtLastname.Enabled = false
        Me.txtLastname.Location = New System.Drawing.Point(971, 58)
        Me.txtLastname.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtLastname.MaxLength = 50
        Me.txtLastname.Name = "txtLastname"
        Me.txtLastname.Size = New System.Drawing.Size(433, 32)
        Me.txtLastname.TabIndex = 5
        Me.txtLastname.TabStop = false
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(11, 18)
        Me.Label4.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(145, 26)
        Me.Label4.TabIndex = 60
        Me.Label4.Text = "Identificación:"
        '
        'txtIdentification
        '
        Me.txtIdentification.Location = New System.Drawing.Point(236, 16)
        Me.txtIdentification.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtIdentification.MaxLength = 20
        Me.txtIdentification.Name = "txtIdentification"
        Me.txtIdentification.Size = New System.Drawing.Size(537, 32)
        Me.txtIdentification.TabIndex = 1
        '
        'lblCustomer
        '
        Me.lblCustomer.AutoSize = true
        Me.lblCustomer.Location = New System.Drawing.Point(11, 64)
        Me.lblCustomer.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblCustomer.Name = "lblCustomer"
        Me.lblCustomer.Size = New System.Drawing.Size(96, 26)
        Me.lblCustomer.TabIndex = 27
        Me.lblCustomer.Text = "Nombre:"
        '
        'txtFirstName
        '
        Me.txtFirstName.Enabled = false
        Me.txtFirstName.Location = New System.Drawing.Point(236, 62)
        Me.txtFirstName.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtFirstName.MaxLength = 50
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(604, 32)
        Me.txtFirstName.TabIndex = 4
        Me.txtFirstName.TabStop = false
        '
        'cmdSearchCustomer
        '
        Me.cmdSearchCustomer.Location = New System.Drawing.Point(791, 16)
        Me.cmdSearchCustomer.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdSearchCustomer.Name = "cmdSearchCustomer"
        Me.cmdSearchCustomer.Size = New System.Drawing.Size(52, 40)
        Me.cmdSearchCustomer.TabIndex = 2
        Me.cmdSearchCustomer.Text = "..."
        '
        'cboCashAccountNumber
        '
        Me.cboCashAccountNumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCashAccountNumber.Location = New System.Drawing.Point(20, 58)
        Me.cboCashAccountNumber.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboCashAccountNumber.Name = "cboCashAccountNumber"
        Me.cboCashAccountNumber.Size = New System.Drawing.Size(658, 34)
        Me.cboCashAccountNumber.TabIndex = 8
        '
        'grbBills
        '
        Me.grbBills.Controls.Add(Me.dtGridInvoice)
        Me.grbBills.Controls.Add(Me.btnBills)
        Me.grbBills.Controls.Add(Me.Label3)
        Me.grbBills.Controls.Add(Me.txtTotalBills)
        Me.grbBills.Controls.Add(Me.btnConcepts)
        Me.grbBills.Controls.Add(Me.txtTotalConcepts)
        Me.grbBills.Controls.Add(Me.Label2)
        Me.grbBills.Location = New System.Drawing.Point(9, 342)
        Me.grbBills.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbBills.Name = "grbBills"
        Me.grbBills.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbBills.Size = New System.Drawing.Size(1733, 260)
        Me.grbBills.TabIndex = 10003
        Me.grbBills.TabStop = false
        '
        'dtGridInvoice
        '
        Me.dtGridInvoice.CaptionText = "Factura Seleccionada"
        Me.dtGridInvoice.DataMember = ""
        Me.dtGridInvoice.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.dtGridInvoice.Location = New System.Drawing.Point(24, 24)
        Me.dtGridInvoice.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dtGridInvoice.Name = "dtGridInvoice"
        Me.dtGridInvoice.ReadOnly = true
        Me.dtGridInvoice.Size = New System.Drawing.Size(1207, 224)
        Me.dtGridInvoice.TabIndex = 11
        Me.dtGridInvoice.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
        Me.dtGridInvoice.TabStop = false
        '
        'DataGridTableStyle1
        '
        Me.DataGridTableStyle1.AllowSorting = false
        Me.DataGridTableStyle1.DataGrid = Me.dtGridInvoice
        Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5})
        Me.DataGridTableStyle1.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.DataGridTableStyle1.ReadOnly = true
        '
        'DataGridTextBoxColumn1
        '
        Me.DataGridTextBoxColumn1.Format = ""
        Me.DataGridTextBoxColumn1.FormatInfo = Nothing
        Me.DataGridTextBoxColumn1.HeaderText = "Número de Factura"
        Me.DataGridTextBoxColumn1.Width = 150
        '
        'DataGridTextBoxColumn2
        '
        Me.DataGridTextBoxColumn2.Alignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.DataGridTextBoxColumn2.Format = "###,###,###,###.00"
        Me.DataGridTextBoxColumn2.FormatInfo = Nothing
        Me.DataGridTextBoxColumn2.HeaderText = "Saldo"
        Me.DataGridTextBoxColumn2.Width = 150
        '
        'DataGridTextBoxColumn3
        '
        Me.DataGridTextBoxColumn3.Alignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.DataGridTextBoxColumn3.Format = "###,###,###,###.00"
        Me.DataGridTextBoxColumn3.FormatInfo = Nothing
        Me.DataGridTextBoxColumn3.HeaderText = "Valor Aplicado"
        Me.DataGridTextBoxColumn3.Width = 150
        '
        'DataGridTextBoxColumn4
        '
        Me.DataGridTextBoxColumn4.Format = ""
        Me.DataGridTextBoxColumn4.FormatInfo = Nothing
        Me.DataGridTextBoxColumn4.HeaderText = "E"
        Me.DataGridTextBoxColumn4.Width = 0
        '
        'DataGridTextBoxColumn5
        '
        Me.DataGridTextBoxColumn5.Format = ""
        Me.DataGridTextBoxColumn5.FormatInfo = Nothing
        Me.DataGridTextBoxColumn5.HeaderText = "T"
        Me.DataGridTextBoxColumn5.Width = 0
        '
        'btnBills
        '
        Me.btnBills.Location = New System.Drawing.Point(1467, 92)
        Me.btnBills.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.btnBills.Name = "btnBills"
        Me.btnBills.Size = New System.Drawing.Size(238, 42)
        Me.btnBills.TabIndex = 11
        Me.btnBills.Text = "Agregar Facturas"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(1237, 62)
        Me.Label3.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(155, 26)
        Me.Label3.TabIndex = 68
        Me.Label3.Text = "Total Facturas:"
        '
        'txtTotalBills
        '
        Me.txtTotalBills.Enabled = false
        Me.txtTotalBills.Location = New System.Drawing.Point(1244, 94)
        Me.txtTotalBills.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtTotalBills.Name = "txtTotalBills"
        Me.txtTotalBills.Size = New System.Drawing.Size(201, 32)
        Me.txtTotalBills.TabIndex = 12
        Me.txtTotalBills.TabStop = false
        Me.txtTotalBills.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnConcepts
        '
        Me.btnConcepts.Location = New System.Drawing.Point(1467, 144)
        Me.btnConcepts.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.btnConcepts.Name = "btnConcepts"
        Me.btnConcepts.Size = New System.Drawing.Size(240, 42)
        Me.btnConcepts.TabIndex = 12
        Me.btnConcepts.Text = "Agregar Conceptos"
        '
        'txtTotalConcepts
        '
        Me.txtTotalConcepts.Enabled = false
        Me.txtTotalConcepts.Location = New System.Drawing.Point(1244, 172)
        Me.txtTotalConcepts.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtTotalConcepts.Name = "txtTotalConcepts"
        Me.txtTotalConcepts.Size = New System.Drawing.Size(201, 32)
        Me.txtTotalConcepts.TabIndex = 14
        Me.txtTotalConcepts.TabStop = false
        Me.txtTotalConcepts.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(1237, 140)
        Me.Label2.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(175, 26)
        Me.Label2.TabIndex = 66
        Me.Label2.Text = "Total Conceptos:"
        '
        'grdPayment
        '
        Me.grdPayment.AllowNavigation = false
        Me.grdPayment.AllowSorting = false
        Me.grdPayment.CaptionVisible = false
        Me.grdPayment.DataMember = ""
        Me.grdPayment.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.grdPayment.Location = New System.Drawing.Point(878, 76)
        Me.grdPayment.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grdPayment.Name = "grdPayment"
        Me.grdPayment.Size = New System.Drawing.Size(843, 154)
        Me.grdPayment.TabIndex = 100090
        Me.grdPayment.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2})
        Me.grdPayment.TabStop = false
        '
        'DataGridTableStyle2
        '
        Me.DataGridTableStyle2.AllowSorting = false
        Me.DataGridTableStyle2.DataGrid = Me.grdPayment
        Me.DataGridTableStyle2.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn6})
        Me.DataGridTableStyle2.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn8
        '
        Me.DataGridTextBoxColumn8.Format = ""
        Me.DataGridTextBoxColumn8.FormatInfo = Nothing
        Me.DataGridTextBoxColumn8.HeaderText = "Número"
        Me.DataGridTextBoxColumn8.Width = 120
        '
        'DataGridTextBoxColumn7
        '
        Me.DataGridTextBoxColumn7.Format = "###,###,###,###.00"
        Me.DataGridTextBoxColumn7.FormatInfo = Nothing
        Me.DataGridTextBoxColumn7.HeaderText = "Valor"
        Me.DataGridTextBoxColumn7.Width = 85
        '
        'DataGridTextBoxColumn6
        '
        Me.DataGridTextBoxColumn6.Format = ""
        Me.DataGridTextBoxColumn6.FormatInfo = Nothing
        Me.DataGridTextBoxColumn6.HeaderText = "Tipo de Pago"
        Me.DataGridTextBoxColumn6.Width = 80
        '
        'tabListDetail
        '
        Me.tabListDetail.Controls.Add(Me.tabList)
        Me.tabListDetail.Controls.Add(Me.tabDetail)
        Me.tabListDetail.Controls.Add(Me.Tabprint)
        Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabListDetail.Location = New System.Drawing.Point(0, 59)
        Me.tabListDetail.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabListDetail.Name = "tabListDetail"
        Me.tabListDetail.SelectedIndex = 0
        Me.tabListDetail.Size = New System.Drawing.Size(2561, 1192)
        Me.tabListDetail.TabIndex = 3001
        Me.tabListDetail.TabStop = false
        '
        'tabList
        '
        Me.tabList.Controls.Add(Me.pnlGrillaRecibos)
        Me.tabList.Controls.Add(Me.pnlBotones)
        Me.tabList.Location = New System.Drawing.Point(8, 40)
        Me.tabList.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabList.Name = "tabList"
        Me.tabList.Size = New System.Drawing.Size(2545, 1144)
        Me.tabList.TabIndex = 1
        Me.tabList.Text = "Lista"
        '
        'pnlGrillaRecibos
        '
        Me.pnlGrillaRecibos.Controls.Add(Me.dgrGrid)
        Me.pnlGrillaRecibos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGrillaRecibos.Location = New System.Drawing.Point(0, 0)
        Me.pnlGrillaRecibos.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.pnlGrillaRecibos.Name = "pnlGrillaRecibos"
        Me.pnlGrillaRecibos.Size = New System.Drawing.Size(2545, 1086)
        Me.pnlGrillaRecibos.TabIndex = 5
        '
        'dgrGrid
        '
        Me.dgrGrid.CaptionText = "Recibos de Caja"
        Me.dgrGrid.DataMember = ""
        Me.dgrGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgrGrid.HeaderForeColor = System.Drawing.SystemColors.ControlText
        Me.dgrGrid.Location = New System.Drawing.Point(0, 0)
        Me.dgrGrid.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.dgrGrid.Name = "dgrGrid"
        Me.dgrGrid.Size = New System.Drawing.Size(2545, 1086)
        Me.dgrGrid.TabIndex = 0
        Me.dgrGrid.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.A, Me.DataGridTableStyle4, Me.DataGridTableStyle5, Me.dgsCustomerPayedRC})
        '
        'A
        '
        Me.A.DataGrid = Me.dgrGrid
        Me.A.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTableStyle4
        '
        Me.DataGridTableStyle4.DataGrid = Me.dgrGrid
        Me.DataGridTableStyle4.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTableStyle5
        '
        Me.DataGridTableStyle5.DataGrid = Me.dgrGrid
        Me.DataGridTableStyle5.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'dgsCustomerPayedRC
        '
        Me.dgsCustomerPayedRC.DataGrid = Me.dgrGrid
        Me.dgsCustomerPayedRC.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn10, Me.DataGridTextBoxColumn21, Me.DataGridTextBoxColumn22, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn11, Me.dgtcTreasuryDocumentId, Me.DataGridTextBoxColumn12})
        Me.dgsCustomerPayedRC.HeaderForeColor = System.Drawing.SystemColors.ControlText
        '
        'DataGridTextBoxColumn10
        '
        Me.DataGridTextBoxColumn10.Format = ""
        Me.DataGridTextBoxColumn10.FormatInfo = Nothing
        Me.DataGridTextBoxColumn10.HeaderText = "Fecha"
        Me.DataGridTextBoxColumn10.Width = 140
        '
        'DataGridTextBoxColumn21
        '
        Me.DataGridTextBoxColumn21.Alignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.DataGridTextBoxColumn21.Format = ""
        Me.DataGridTextBoxColumn21.FormatInfo = Nothing
        Me.DataGridTextBoxColumn21.HeaderText = "Número de Documento"
        Me.DataGridTextBoxColumn21.Width = 160
        '
        'DataGridTextBoxColumn22
        '
        Me.DataGridTextBoxColumn22.Alignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.DataGridTextBoxColumn22.Format = "###,###,###,###.00"
        Me.DataGridTextBoxColumn22.FormatInfo = Nothing
        Me.DataGridTextBoxColumn22.HeaderText = "Valor"
        Me.DataGridTextBoxColumn22.Width = 150
        '
        'DataGridTextBoxColumn9
        '
        Me.DataGridTextBoxColumn9.Alignment = System.Windows.Forms.HorizontalAlignment.Right
        Me.DataGridTextBoxColumn9.Format = ""
        Me.DataGridTextBoxColumn9.FormatInfo = Nothing
        Me.DataGridTextBoxColumn9.HeaderText = "Estado"
        Me.DataGridTextBoxColumn9.Width = 83
        '
        'DataGridTextBoxColumn11
        '
        Me.DataGridTextBoxColumn11.Format = ""
        Me.DataGridTextBoxColumn11.FormatInfo = Nothing
        Me.DataGridTextBoxColumn11.HeaderText = "Sucursal"
        Me.DataGridTextBoxColumn11.NullText = "N/D"
        Me.DataGridTextBoxColumn11.Width = 75
        '
        'dgtcTreasuryDocumentId
        '
        Me.dgtcTreasuryDocumentId.Format = ""
        Me.dgtcTreasuryDocumentId.FormatInfo = Nothing
        Me.dgtcTreasuryDocumentId.Width = 0
        '
        'DataGridTextBoxColumn12
        '
        Me.DataGridTextBoxColumn12.Format = ""
        Me.DataGridTextBoxColumn12.FormatInfo = Nothing
        Me.DataGridTextBoxColumn12.HeaderText = "ThID"
        Me.DataGridTextBoxColumn12.Width = 0
        '
        'pnlBotones
        '
        Me.pnlBotones.Controls.Add(Me.btnAnullateRC)
        Me.pnlBotones.Controls.Add(Me.cmdPrint)
        Me.pnlBotones.Controls.Add(Me.chkOriginal)
        Me.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlBotones.Location = New System.Drawing.Point(0, 1086)
        Me.pnlBotones.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.pnlBotones.Name = "pnlBotones"
        Me.pnlBotones.Size = New System.Drawing.Size(2545, 58)
        Me.pnlBotones.TabIndex = 4
        '
        'btnAnullateRC
        '
        Me.btnAnullateRC.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.btnAnullateRC.Location = New System.Drawing.Point(2342, 8)
        Me.btnAnullateRC.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.btnAnullateRC.Name = "btnAnullateRC"
        Me.btnAnullateRC.Size = New System.Drawing.Size(188, 44)
        Me.btnAnullateRC.TabIndex = 1
        Me.btnAnullateRC.Text = "Anular"
        '
        'cmdPrint
        '
        Me.cmdPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.cmdPrint.Image = CType(resources.GetObject("cmdPrint.Image"),System.Drawing.Image)
        Me.cmdPrint.Location = New System.Drawing.Point(2260, 8)
        Me.cmdPrint.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdPrint.Name = "cmdPrint"
        Me.cmdPrint.Size = New System.Drawing.Size(69, 44)
        Me.cmdPrint.TabIndex = 2
        '
        'chkOriginal
        '
        Me.chkOriginal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.chkOriginal.Checked = true
        Me.chkOriginal.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkOriginal.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.chkOriginal.Location = New System.Drawing.Point(1761, 8)
        Me.chkOriginal.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkOriginal.Name = "chkOriginal"
        Me.chkOriginal.Size = New System.Drawing.Size(485, 44)
        Me.chkOriginal.TabIndex = 3
        Me.chkOriginal.Text = "Imprimir documento sin marca COPIA "
        Me.chkOriginal.Visible = false
        '
        'tabDetail
        '
        Me.tabDetail.Controls.Add(Me.grbDestinationAccounts)
        Me.tabDetail.Controls.Add(Me.gbPayments)
        Me.tabDetail.Controls.Add(Me.lblTotal)
        Me.tabDetail.Controls.Add(Me.txtTotal)
        Me.tabDetail.Controls.Add(Me.GroupBox3)
        Me.tabDetail.Controls.Add(Me.grbBills)
        Me.tabDetail.Location = New System.Drawing.Point(8, 40)
        Me.tabDetail.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.tabDetail.Name = "tabDetail"
        Me.tabDetail.Size = New System.Drawing.Size(2545, 1144)
        Me.tabDetail.TabIndex = 0
        Me.tabDetail.Text = "Detalle"
        '
        'grbDestinationAccounts
        '
        Me.grbDestinationAccounts.Controls.Add(Me.chkBox)
        Me.grbDestinationAccounts.Controls.Add(Me.lblTRM)
        Me.grbDestinationAccounts.Controls.Add(Me.txtTRM)
        Me.grbDestinationAccounts.Controls.Add(Me.lblCashTreassuryAccount)
        Me.grbDestinationAccounts.Controls.Add(Me.cboCashAccountNumber)
        Me.grbDestinationAccounts.Controls.Add(Me.lblTCAccountNumber)
        Me.grbDestinationAccounts.Controls.Add(Me.cboTCAccountNumber)
        Me.grbDestinationAccounts.Location = New System.Drawing.Point(6, 158)
        Me.grbDestinationAccounts.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbDestinationAccounts.Name = "grbDestinationAccounts"
        Me.grbDestinationAccounts.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.grbDestinationAccounts.Size = New System.Drawing.Size(1736, 172)
        Me.grbDestinationAccounts.TabIndex = 10002
        Me.grbDestinationAccounts.TabStop = false
        '
        'chkBox
        '
        Me.chkBox.AutoSize = true
        Me.chkBox.Location = New System.Drawing.Point(936, 18)
        Me.chkBox.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.chkBox.Name = "chkBox"
        Me.chkBox.Size = New System.Drawing.Size(124, 30)
        Me.chkBox.TabIndex = 100014
        Me.chkBox.Text = "Habilitar"
        '
        'lblTRM
        '
        Me.lblTRM.AutoSize = true
        Me.lblTRM.Location = New System.Drawing.Point(1421, 22)
        Me.lblTRM.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblTRM.Name = "lblTRM"
        Me.lblTRM.Size = New System.Drawing.Size(64, 26)
        Me.lblTRM.TabIndex = 100013
        Me.lblTRM.Text = "TRM:"
        '
        'txtTRM
        '
        Me.txtTRM.Location = New System.Drawing.Point(1421, 60)
        Me.txtTRM.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtTRM.Name = "txtTRM"
        Me.txtTRM.Size = New System.Drawing.Size(171, 32)
        Me.txtTRM.TabIndex = 10
        Me.txtTRM.TabStop = false
        Me.txtTRM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblCashTreassuryAccount
        '
        Me.lblCashTreassuryAccount.AutoSize = true
        Me.lblCashTreassuryAccount.Location = New System.Drawing.Point(20, 20)
        Me.lblCashTreassuryAccount.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblCashTreassuryAccount.Name = "lblCashTreassuryAccount"
        Me.lblCashTreassuryAccount.Size = New System.Drawing.Size(63, 26)
        Me.lblCashTreassuryAccount.TabIndex = 56
        Me.lblCashTreassuryAccount.Text = "Caja:"
        '
        'lblTCAccountNumber
        '
        Me.lblTCAccountNumber.AutoSize = true
        Me.lblTCAccountNumber.Location = New System.Drawing.Point(696, 18)
        Me.lblTCAccountNumber.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblTCAccountNumber.Name = "lblTCAccountNumber"
        Me.lblTCAccountNumber.Size = New System.Drawing.Size(160, 26)
        Me.lblTCAccountNumber.TabIndex = 3006
        Me.lblTCAccountNumber.Text = "Cuenta Tarjeta:"
        '
        'cboTCAccountNumber
        '
        Me.cboTCAccountNumber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTCAccountNumber.Location = New System.Drawing.Point(696, 56)
        Me.cboTCAccountNumber.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboTCAccountNumber.Name = "cboTCAccountNumber"
        Me.cboTCAccountNumber.Size = New System.Drawing.Size(708, 34)
        Me.cboTCAccountNumber.TabIndex = 9
        Me.cboTCAccountNumber.TabStop = false
        '
        'gbPayments
        '
        Me.gbPayments.Controls.Add(Me.cboCreditCardClass)
        Me.gbPayments.Controls.Add(Me.btnDelete)
        Me.gbPayments.Controls.Add(Me.txtCardNumber)
        Me.gbPayments.Controls.Add(Me.lblVoucher)
        Me.gbPayments.Controls.Add(Me.txtVoucher)
        Me.gbPayments.Controls.Add(Me.txtTotalPaymetMethods)
        Me.gbPayments.Controls.Add(Me.lblTotalPaymentAmount)
        Me.gbPayments.Controls.Add(Me.lblCards)
        Me.gbPayments.Controls.Add(Me.cmdAddPayment)
        Me.gbPayments.Controls.Add(Me.lblValue)
        Me.gbPayments.Controls.Add(Me.txtValueToPay)
        Me.gbPayments.Controls.Add(Me.lblPayment)
        Me.gbPayments.Controls.Add(Me.grdPayment)
        Me.gbPayments.Controls.Add(Me.cboPaymentMethodS)
        Me.gbPayments.Location = New System.Drawing.Point(6, 606)
        Me.gbPayments.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.gbPayments.Name = "gbPayments"
        Me.gbPayments.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.gbPayments.Size = New System.Drawing.Size(1736, 318)
        Me.gbPayments.TabIndex = 10005
        Me.gbPayments.TabStop = false
        Me.gbPayments.Text = "Pagos"
        '
        'cboCreditCardClass
        '
        Me.cboCreditCardClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCreditCardClass.Location = New System.Drawing.Point(26, 184)
        Me.cboCreditCardClass.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboCreditCardClass.Name = "cboCreditCardClass"
        Me.cboCreditCardClass.Size = New System.Drawing.Size(266, 34)
        Me.cboCreditCardClass.TabIndex = 17
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Location = New System.Drawing.Point(1131, 256)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(134, 42)
        Me.btnDelete.TabIndex = 16
        Me.btnDelete.Text = "Quitar"
        '
        'txtCardNumber
        '
        Me.txtCardNumber.Location = New System.Drawing.Point(310, 184)
        Me.txtCardNumber.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtCardNumber.MaxLength = 20
        Me.txtCardNumber.Name = "txtCardNumber"
        Me.txtCardNumber.Size = New System.Drawing.Size(203, 32)
        Me.txtCardNumber.TabIndex = 18
        '
        'lblVoucher
        '
        Me.lblVoucher.AutoSize = true
        Me.lblVoucher.Location = New System.Drawing.Point(533, 148)
        Me.lblVoucher.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblVoucher.Name = "lblVoucher"
        Me.lblVoucher.Size = New System.Drawing.Size(93, 26)
        Me.lblVoucher.TabIndex = 74
        Me.lblVoucher.Text = "Voucher"
        '
        'txtVoucher
        '
        Me.txtVoucher.Location = New System.Drawing.Point(540, 184)
        Me.txtVoucher.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtVoucher.Name = "txtVoucher"
        Me.txtVoucher.Size = New System.Drawing.Size(279, 32)
        Me.txtVoucher.TabIndex = 19
        '
        'txtTotalPaymetMethods
        '
        Me.txtTotalPaymetMethods.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.txtTotalPaymetMethods.Enabled = false
        Me.txtTotalPaymetMethods.Location = New System.Drawing.Point(1514, 258)
        Me.txtTotalPaymetMethods.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtTotalPaymetMethods.Name = "txtTotalPaymetMethods"
        Me.txtTotalPaymetMethods.Size = New System.Drawing.Size(201, 32)
        Me.txtTotalPaymetMethods.TabIndex = 1000012
        Me.txtTotalPaymetMethods.TabStop = false
        Me.txtTotalPaymetMethods.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblTotalPaymentAmount
        '
        Me.lblTotalPaymentAmount.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.lblTotalPaymentAmount.AutoSize = true
        Me.lblTotalPaymentAmount.Location = New System.Drawing.Point(1428, 264)
        Me.lblTotalPaymentAmount.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblTotalPaymentAmount.Name = "lblTotalPaymentAmount"
        Me.lblTotalPaymentAmount.Size = New System.Drawing.Size(65, 26)
        Me.lblTotalPaymentAmount.TabIndex = 71
        Me.lblTotalPaymentAmount.Text = "Total:"
        '
        'lblCards
        '
        Me.lblCards.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblCards.AutoSize = true
        Me.lblCards.Location = New System.Drawing.Point(20, 148)
        Me.lblCards.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblCards.Name = "lblCards"
        Me.lblCards.Size = New System.Drawing.Size(78, 26)
        Me.lblCards.TabIndex = 7
        Me.lblCards.Text = "Tarjeta"
        '
        'cmdAddPayment
        '
        Me.cmdAddPayment.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.cmdAddPayment.Location = New System.Drawing.Point(982, 256)
        Me.cmdAddPayment.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cmdAddPayment.Name = "cmdAddPayment"
        Me.cmdAddPayment.Size = New System.Drawing.Size(136, 42)
        Me.cmdAddPayment.TabIndex = 15
        Me.cmdAddPayment.Text = "Agregar "
        '
        'lblValue
        '
        Me.lblValue.AutoSize = true
        Me.lblValue.Location = New System.Drawing.Point(533, 50)
        Me.lblValue.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblValue.Name = "lblValue"
        Me.lblValue.Size = New System.Drawing.Size(63, 26)
        Me.lblValue.TabIndex = 5
        Me.lblValue.Text = "Valor"
        '
        'txtValueToPay
        '
        Me.txtValueToPay.Location = New System.Drawing.Point(540, 86)
        Me.txtValueToPay.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtValueToPay.Name = "txtValueToPay"
        Me.txtValueToPay.Size = New System.Drawing.Size(279, 32)
        Me.txtValueToPay.TabIndex = 14
        Me.txtValueToPay.TabStop = false
        Me.txtValueToPay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblPayment
        '
        Me.lblPayment.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblPayment.AutoSize = true
        Me.lblPayment.Location = New System.Drawing.Point(20, 50)
        Me.lblPayment.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblPayment.Name = "lblPayment"
        Me.lblPayment.Size = New System.Drawing.Size(162, 26)
        Me.lblPayment.TabIndex = 2
        Me.lblPayment.Text = "Forma de Pago"
        '
        'cboPaymentMethodS
        '
        Me.cboPaymentMethodS.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.cboPaymentMethodS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPaymentMethodS.Location = New System.Drawing.Point(26, 86)
        Me.cboPaymentMethodS.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.cboPaymentMethodS.Name = "cboPaymentMethodS"
        Me.cboPaymentMethodS.Size = New System.Drawing.Size(487, 34)
        Me.cboPaymentMethodS.TabIndex = 13
        '
        'lblTotal
        '
        Me.lblTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.lblTotal.AutoSize = true
        Me.lblTotal.Location = New System.Drawing.Point(1606, -8652)
        Me.lblTotal.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(147, 26)
        Me.lblTotal.TabIndex = 64
        Me.lblTotal.Text = "Total a Pagar:"
        Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'txtTotal
        '
        Me.txtTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.txtTotal.Enabled = false
        Me.txtTotal.Location = New System.Drawing.Point(1779, -8658)
        Me.txtTotal.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(201, 32)
        Me.txtTotal.TabIndex = 1000013
        Me.txtTotal.TabStop = false
        Me.txtTotal.Text = "Moneda"
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Tabprint
        '
        Me.Tabprint.Controls.Add(Me.UscIntegraBoton1)
        Me.Tabprint.Controls.Add(Me.btnExportar)
        Me.Tabprint.Controls.Add(Me.PrintViewer)
        Me.Tabprint.Location = New System.Drawing.Point(8, 40)
        Me.Tabprint.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Tabprint.Name = "Tabprint"
        Me.Tabprint.Size = New System.Drawing.Size(2545, 1154)
        Me.Tabprint.TabIndex = 2
        Me.Tabprint.Text = "Vista de Impresión"
        '
        'UscIntegraBoton1
        '
        Me.UscIntegraBoton1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.UscIntegraBoton1.Image = CType(resources.GetObject("UscIntegraBoton1.Image"),System.Drawing.Image)
        Me.UscIntegraBoton1.Location = New System.Drawing.Point(1166, 6)
        Me.UscIntegraBoton1.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.UscIntegraBoton1.Name = "UscIntegraBoton1"
        Me.UscIntegraBoton1.Size = New System.Drawing.Size(69, 44)
        Me.UscIntegraBoton1.TabIndex = 10
        Me.UscIntegraBoton1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnExportar
        '
        Me.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnExportar.Image = CType(resources.GetObject("btnExportar.Image"),System.Drawing.Image)
        Me.btnExportar.Location = New System.Drawing.Point(1083, 6)
        Me.btnExportar.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.btnExportar.Name = "btnExportar"
        Me.btnExportar.Size = New System.Drawing.Size(69, 44)
        Me.btnExportar.TabIndex = 8
        '
        'PrintViewer
        '
        Me.PrintViewer.ActiveViewIndex = -1
        Me.PrintViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PrintViewer.Cursor = System.Windows.Forms.Cursors.Default
        Me.PrintViewer.DisplayBackgroundEdge = false
        Me.PrintViewer.DisplayToolbar = false
        Me.PrintViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PrintViewer.Location = New System.Drawing.Point(0, 0)
        Me.PrintViewer.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.PrintViewer.Name = "PrintViewer"
        Me.PrintViewer.SelectionFormula = ""
        Me.PrintViewer.ShowCloseButton = false
        Me.PrintViewer.ShowExportButton = false
        Me.PrintViewer.ShowGroupTreeButton = false
        Me.PrintViewer.ShowPrintButton = false
        Me.PrintViewer.ShowRefreshButton = false
        Me.PrintViewer.Size = New System.Drawing.Size(2545, 1154)
        Me.PrintViewer.TabIndex = 1
        '
        'imgListToolBar
        '
        Me.imgListToolBar.ImageStream = CType(resources.GetObject("imgListToolBar.ImageStream"),System.Windows.Forms.ImageListStreamer)
        Me.imgListToolBar.TransparentColor = System.Drawing.Color.Transparent
        Me.imgListToolBar.Images.SetKeyName(0, "")
        Me.imgListToolBar.Images.SetKeyName(1, "")
        Me.imgListToolBar.Images.SetKeyName(2, "")
        Me.imgListToolBar.Images.SetKeyName(3, "")
        Me.imgListToolBar.Images.SetKeyName(4, "")
        Me.imgListToolBar.Images.SetKeyName(5, "")
        Me.imgListToolBar.Images.SetKeyName(6, "")
        Me.imgListToolBar.Images.SetKeyName(7, "")
        Me.imgListToolBar.Images.SetKeyName(8, "")
        Me.imgListToolBar.Images.SetKeyName(9, "")
        Me.imgListToolBar.Images.SetKeyName(10, "")
        Me.imgListToolBar.Images.SetKeyName(11, "")
        '
        'Panel2
        '
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(944, 387)
        Me.Panel2.TabIndex = 5
        '
        'Panel1
        '
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 387)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(944, 28)
        Me.Panel1.TabIndex = 4
        '
        'DsRolOpcion1
        '
        Me.DsRolOpcion1.DataSetName = "dsRolOpcion"
        Me.DsRolOpcion1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'DsRolOpcion2
        '
        Me.DsRolOpcion2.DataSetName = "dsRolOpcion"
        Me.DsRolOpcion2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'frmRC
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(13!, 26!)
        Me.Controls.Add(Me.tabListDetail)
        Me.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Name = "frmRC"
        Me.Size = New System.Drawing.Size(2561, 1251)
        Me.Controls.SetChildIndex(Me.tabListDetail, 0)
        Me.GroupBox3.ResumeLayout(false)
        Me.GroupBox3.PerformLayout
        Me.grbBills.ResumeLayout(false)
        Me.grbBills.PerformLayout
        CType(Me.dtGridInvoice,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.grdPayment,System.ComponentModel.ISupportInitialize).EndInit
        Me.tabListDetail.ResumeLayout(false)
        Me.tabList.ResumeLayout(false)
        Me.pnlGrillaRecibos.ResumeLayout(false)
        CType(Me.dgrGrid,System.ComponentModel.ISupportInitialize).EndInit
        Me.pnlBotones.ResumeLayout(false)
        Me.tabDetail.ResumeLayout(false)
        Me.tabDetail.PerformLayout
        Me.grbDestinationAccounts.ResumeLayout(false)
        Me.grbDestinationAccounts.PerformLayout
        Me.gbPayments.ResumeLayout(false)
        Me.gbPayments.PerformLayout
        Me.Tabprint.ResumeLayout(false)
        CType(Me.DsRolOpcion1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DsRolOpcion2,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

#End Region

#Region "Variables"
		Private mdtTime As Date
        Private mdatSelectedDate As Date = Date.Today.AddDays(-1)
        Private mstrDefaultAccount As String
        Private mintItemNumber As Integer
        Private mintRowCount As Integer
        Private mintCustomerID As Integer = 0
        Private mintThirdPartyID As Integer = 0
        Private mintConceptID As Integer
        Private mstrVar As System.String
        Private mdecRCTotal As Decimal
        Private mintDocumentNumber As Integer
        Private mintTravelAgencyBrachId As Integer
        Private mdsDSRC As DataSet
        Private mstrRC As String
        Private mstrLocalCoin As String

        '******Sumas*****************
        Private mdecTotalBills As Decimal = 0.0
        Private mdecTotalConcepts As Decimal = 0.0
        Private mdecTotalPayment As Decimal = 0.0
        Private mdecValueToPay As Decimal = 0.0
        Private mdecRemainningPayment As Decimal

        Private mdecTotalBilling As Decimal

        '****Datasets****
        Private mdsInvoice As DataSet
        Private mdsPaymentDetail As DataSet
        Private mdsConcepts As DataSet
        Private mdsAccountMovement As DataSet
        Private mdsBalance As DataSet
        Private mdsInvoicewithBalance As DataSet
        Private mdsIssuedRC As DataSet

        Private bControlImp As Boolean 'Propiedad control impresión factura
        Private objParameters As Collection
        Const AnularRC = 254
        Private blnDelRC As Boolean
        Private mstrCoinIataCodeRC As String
        Private bManual As Boolean 'Propiedad indica impresión opción administrador
#End Region
#Region " Enumeradores"
        Public Enum TipoDepoistoEnum
            Anulado
            Aplicado
            Devuelto
        End Enum
#End Region

        Public Property impManual() As Boolean  ' add epiraneque
            Get
                Return bManual
            End Get
            Set(ByVal Value As Boolean)
                bManual = Value
            End Set
        End Property
        Public Property ControlImp() As Boolean  ' add epiraneque 13/09/2006
            Get
                Return bControlImp
            End Get
            Set(ByVal Value As Boolean)
                bControlImp = Value
            End Set
        End Property

        Private Sub frmPayBiilRC_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Me.dtmDate.Value = Date.Now
            'Me.dtmDate.MinDate = Date.Now.AddYears(-1)
            Me.dtmDate.MaxDate = New Date(Now.Year, Now.Month, Now.Day, 23, 59, 59, 999)
            Me.dtmDate.ShowUpDown = True
            mdtTime = Me.dtmDate.Value
            mstrLocalCoin = LoadLocalCoin()
            mstrDefaultAccount = DefaultAccount()
            Me.cboTCAccountNumber.Enabled = False
            Me.txtCardNumber.Enabled = False
            'NewItem()

            gTlbActivateNavigation()

            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

            gTlbSaveToolBarState(Me.Name)

            Call LoadCoins()

            Call LoadPaymentMethods()

            Me.tabListDetail.SelectedTab = Me.tabList
            Me.tabDetail.Enabled = False
            Me.PrintViewer.DisplayToolbar = True

            Dim oItem As Object

            For Each oItem In gcolPermission
                If oItem.code = AnularRC Then    'anulacion
                    blnDelRC = True
                End If
            Next
            'epiraneque, control impresión original factura 13/09/2006

            If ControlImp Then
                Me.chkOriginal.Visible = True
                Me.chkOriginal.Checked = True
                ' Se incluye validacion que no permita crear,anular facturas desde este modulo 09/01/2007
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
                gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)

                Call gTlbSaveToolBarState(Me.Name)

                btnAnullateRC.Enabled = False
                btnAnullateRC.Visible = False
            Else
                Me.chkOriginal.Visible = False
                Me.chkOriginal.Checked = False

                btnAnullateRC.Enabled = True
                btnAnullateRC.Visible = True
            End If
        End Sub

#Region "TOOLBAR"
        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.dgrGrid)

                Case 1 'Anterior
                    Call gPrevItem(Me.dgrGrid)

                Case 2 'Siguiente
                    Call gNextItem(Me.dgrGrid, mintRowCount)

                Case 3 'Ultimo
                    Call gLastItem(Me.dgrGrid, mintRowCount)

                Case 4 'Buscar  
                    Call Search()

                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    'gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)

                    'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    'gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    'gTlbSaveToolBarState(Me.Name)

                Case 5 'Nuevo
                    gTlbDeActivateNavigation()
                    Call NewItem()

                    Me.tabListDetail.SelectedTab = Me.tabDetail
                Case 6 'Editar
                    ''''Call EditItem()

                Case 7 'Grabar
                    If ValidateReadyToSave() = True And ComparePaymentsToTotal() = True Then
                        Call SaveItem()

                    Else
                        gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                        gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                        gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                        gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                        gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)

                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                        gTlbSaveToolBarState(Me.Name)
                    End If

                Case 8 'Deshacer
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                    gTlbSaveToolBarState(Me.Name)

                    Me.tabListDetail.SelectedTab = Me.tabList
                Case 9 'Delete
                    ' Call DeleteItem()
                Case 10 'Salir
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub
#End Region

        Private Sub txtIdentification_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIdentification.Leave
            Call LoadCustomer()
        End Sub

        Private Sub loadTRM(ByVal CoinIataCode As String)
            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparam1 As SqlClient.SqlParameter
            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objParameters = New Collection

            AddParameter("@trmDate", DbType.DateTime, dtmDate.Value.ToShortDateString, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchId", DbType.Int64, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@CoinIATACode", DbType.String, CoinIataCode, ParameterDirection.Input)
            AddParameter("@TRMVALUE", DbType.Double, 0, ParameterDirection.InputOutput)

            objDatabase.SPName = "sp_LOADTRMAdmin"

            If objDatabase.ExecuteSP(objParameters) Then
                Me.txtTRM.Text = objParameters.Item(objParameters.Count).Value
                Me.txtTRM.Text = Format(Val(Me.txtTRM.Text), "###,###,###.00")
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Sub

        Private Function DefaultAccount() As String
            Dim intBankID As Integer
            Dim strAccount As String

            Dim objTreasuryAccounts As New TreasuryAccounts.clsTreasuryAccounts
            Try
                objTreasuryAccounts.UdlFileName = gstrBackOfficeUDLName
                objTreasuryAccounts.AgencyBranchID = gintTravelAgencyBranchID
                With objTreasuryAccounts
                    .LoadDefault()
                    objTreasuryAccounts.UdlFileName = gstrBackOfficeUDLName
                    Return objTreasuryAccounts.BankID & "-" & objTreasuryAccounts.Number
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasuryAccounts = Nothing
            End Try
        End Function

        Private Function LoadCoins() As DataSet
            Dim objCoins As New Coins.ClsCoins
            Dim dsCoins As New DataSet

            Try
                objCoins.UdlFileName = gstrBackOfficeUDLName

                dsCoins = objCoins.List

                RemoveHandler cboListCoins.SelectedIndexChanged, AddressOf cboListCoins_SelectedIndexChanged

                Me.cboListCoins.DataSource = dsCoins.Tables(0)
                Me.cboListCoins.DisplayMember = "IATACODE"
                Me.cboListCoins.ValueMember = "IATACODE"
                Me.cboListCoins.SelectedValue = mstrLocalCoin

                AddHandler cboListCoins.SelectedIndexChanged, AddressOf cboListCoins_SelectedIndexChanged

                Return dsCoins
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objCoins = Nothing
            End Try
        End Function

        Private Sub Search()
            Dim dsRC As New DataSet
            Dim objNewForm As New frmSearhRC
            Dim blnSearchOK As Boolean = False

            Me.tabListDetail.SelectedTab = Me.tabList
            Me.tabList.Enabled = True
            Me.tabDetail.Enabled = False

            objNewForm.IssuedRC = dsRC
            objNewForm.ShowDialog()
            dsRC = objNewForm.IssuedRC
            If objNewForm.SearchOk = True Then
                Try
                    StylesIssuedRC(dsRC)
                Catch ex As Exception
                    MsgBox("¡Imposible realizar la búsqueda!")
                End Try
            End If
            objNewForm = Nothing
        End Sub

        Private Sub CustomerPayedRC()
            If mintThirdPartyID > 0 Then
                Dim objTreasury As New Treasury.clsRC
                Dim dsRC As New DataSet

                Try
                    objTreasury.UdlFileName = gstrBackOfficeUDLName
                    objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                    objTreasury.ThirdPartyID = mintThirdPartyID

                    dsRC = objTreasury.ListCustomerPayedRC()
                    StylesIssuedRC(dsRC)
                Catch ex As Exception
                    MessageBox.Show(ex.Message, "Error!!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Finally
                    objTreasury = Nothing
                End Try
            End If
        End Sub

        Private Function StylesIssuedRC(ByVal dsRC As DataSet)
            Me.dgrGrid.DataSource = dsRC.Tables(0)
            Me.dgrGrid.Refresh()
            mintRowCount = dsRC.Tables(0).Rows.Count - 1
            Me.dgrGrid.TableStyles(3).MappingName = dsRC.Tables(0).TableName
            Me.dgrGrid.TableStyles(3).GridColumnStyles(0).MappingName = "IssueDate"
            Me.dgrGrid.TableStyles(3).GridColumnStyles(1).MappingName = "DocumentNumber"
            Me.dgrGrid.TableStyles(3).GridColumnStyles(2).MappingName = "Amount"
            Me.dgrGrid.TableStyles(3).GridColumnStyles(3).MappingName = "State"
            Me.dgrGrid.TableStyles(3).GridColumnStyles(4).MappingName = "name"
            Me.dgrGrid.TableStyles(3).GridColumnStyles(5).MappingName = "Id"
            Me.dgrGrid.TableStyles(3).GridColumnStyles(6).MappingName = "ThId"

        End Function

        Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            'If mintCustomerID <> 0 Then
            '  Me.mdsBills = Nothing
            '  Call ListBillsToPay()
            'Else
            '  MsgBox("Debe seleccionar un cliente")
            'End If
        End Sub

        Private Sub EditItem()
            'If MsgBox("No se puede editar un recibo de caja. ¿Desea Ver el Detalle del recibo de caja?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
            Call mLoadRC()
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            Call gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            Call gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            Call gTlbSaveToolBarState(Me.Name)

            Me.GroupBox3.Enabled = False
            Me.gbPayments.Enabled = False
            Me.grbDestinationAccounts.Enabled = False
            Me.btnBills.Enabled = False
            Me.btnConcepts.Enabled = False
            Me.txtTotal.Enabled = False

            Me.tabDetail.Enabled = True
            Me.tabListDetail.SelectedTab = Me.tabDetail
            'End If
        End Sub

        Private Sub RCAnnulation()
            Dim intAnnullationRC As Integer = dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 2)
            If MsgBox("Se dispone a anular el recibo de caja número: " & intAnnullationRC.ToString & " ", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                If mintThirdPartyID <> 0 Then
                    Call CustomerPayedRC()
                End If
            End If
        End Sub

        Private Sub NewItem()
            Me.chkBox.Checked = False

            Me.tabDetail.Enabled = True
            Me.txtTRM.Text = "0.00"

            If mListAccountNumber(True) = False Then
                Exit Sub
            End If

            Call CreatePaymentMethods()
            Me.txtFirstName.Text = ""
            Me.txtIdentification.Text = ""
            Me.txtLastname.Text = ""

            Me.txtTotal.Text = "0.0"
            Me.txtTotalBills.Text = "0.0"
            Me.txtTotalConcepts.Text = "0.0"
            Me.txtValueToPay.Text = "0.0"
            Me.txtTotalPaymetMethods.Text = "0.0"
            Me.dtGridInvoice.DataSource = Nothing
            Me.grdPayment.DataSource = Nothing

            mintItemNumber = 0
            mintRowCount = 0
            mintCustomerID = 0
            mintThirdPartyID = 0
            mintConceptID = 0

            mdecRCTotal = 0
            mdecTotalBills = 0
            mdecTotalConcepts = 0
            mdecTotalPayment = 0
            mdecValueToPay = 0

            Me.GroupBox3.Enabled = True
            Me.gbPayments.Enabled = True
            Me.grbDestinationAccounts.Enabled = True
            Me.btnBills.Enabled = True
            Me.btnConcepts.Enabled = True
            ''Me.txtTotal.Enabled = True

            Me.lblCards.Visible = False
            lblVoucher.Visible = False
            Me.lblCards.Visible = False
            Me.txtVoucher.Enabled = False
            Me.cboCreditCardClass.Enabled = False
            Me.txtCardNumber.Enabled = False
            Me.txtObservation.Text = ""

            Me.dgrGrid.Refresh()
            Me.grdPayment.Refresh()

            gTlbActivateNavigation()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

            gTlbSaveToolBarState(Me.Name)

            mstrCoinIataCodeRC = cboListCoins.SelectedValue

            Call ListBasicTable("PaymentCardClasses")
            ' Modificacion Sandra R. 17052005 SearchCustomer()
            Call loadTRM("USD")
             Me.dtmDate.Value = Date.Now
        End Sub

        'Private Sub frmPayBiilRC_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmPayBiilRC_Leave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Leave
        '    Call gTlbSaveToolBarState(Me.Name)
        'End Sub

        Private Function mListAccountNumber(ByVal onlyActive As Boolean) As Boolean
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.CoinIATACode = cboListCoins.SelectedValue

                dsDataSet = objTreasury.ListCashBox(onlyActive)

                If IsNothing(dsDataSet) = False Then
                    Me.chkBox.Enabled = True
                    If dsDataSet.Tables(0).Rows.Count > 0 Then
                        'RemoveHandler cboCashAccountNumber.SelectedIndexChanged, AddressOf cboCashAccountNumber_SelectedIndexChanged ELKINO
                        Me.cboCashAccountNumber.Enabled = True
                        Me.cboCashAccountNumber.DataSource = dsDataSet.Tables(0)
                        Me.cboCashAccountNumber.DisplayMember = "BankAndNumber"
                        Me.cboCashAccountNumber.ValueMember = "BankIDAndNumber"
                        Me.cboCashAccountNumber.SelectedValue = mstrDefaultAccount
                        Me.AccountNumber = "Number"

                        'AddHandler cboCashAccountNumber.SelectedIndexChanged, AddressOf cboCashAccountNumber_SelectedIndexChanged

                        Me.cboCashAccountNumber.SelectedIndex = 0
                        Me.cboCashAccountNumber.SelectedIndex = 0
                    Else
                        MessageBox.Show("¡No hay cuentas de caja creadas para esa moneda o no hay cuenta por defecto!")
                        Me.cboCashAccountNumber.SelectedValue = -1
                        Me.cboCashAccountNumber.Enabled = False
                        Me.cboTCAccountNumber.SelectedValue = -1
                        Me.chkBox.Checked = False
                        Me.chkBox.Enabled = False
                        Return False
                    End If
                End If

                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.CoinIATACode = Me.cboListCoins.SelectedValue 'mstrLocalCoin
                dsDataSet = objTreasury.ListCreditCards()

                If IsNothing(dsDataSet) = False Then
                    If dsDataSet.Tables(0).Rows.Count > 0 Then
                        Me.cboTCAccountNumber.DataSource = dsDataSet.Tables(0)
                        Me.cboTCAccountNumber.DisplayMember = "BankAndNumber"
                        Me.cboTCAccountNumber.ValueMember = "BankIDAndNumber"
                    Else
                        MessageBox.Show("¡No hay cuentas de tarjetas creadas para esta cuenta!")
                        Me.cboTCAccountNumber.SelectedValue = -1
                        Me.chkBox.Checked = False
                        Me.chkBox.Enabled = False
                        Return False
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
            Return True
        End Function

        Private Function mListTCAccountNumber() As Boolean
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.CoinIATACode = cboListCoins.SelectedValue
                dsDataSet = objTreasury.ListCreditCards
                If IsNothing(dsDataSet) = False Then
                    If dsDataSet.Tables(0).Rows.Count > 0 Then
                        'RemoveHandler cboCashAccountNumber.SelectedIndexChanged, AddressOf cboCashAccountNumber_SelectedIndexChanged
                        Me.cboTCAccountNumber.DataSource = dsDataSet.Tables(0)
                        Me.cboTCAccountNumber.DisplayMember = "BankAndNumber"
                        Me.cboTCAccountNumber.ValueMember = "BankIDAndNumber"
                        'AddHandler cboCashAccountNumber.SelectedIndexChanged, AddressOf cboCashAccountNumber_SelectedIndexChanged
                        Return True
                    Else
                        MessageBox.Show("¡No hay cuentas de tarjeta  creadas en la moneda especificada!")
                        Return False
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
                Return False
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub AccountingDocumentNumber()
            Dim objTreasury As New Treasury.clsRC

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.AccountingDocumentID = 4
                mintDocumentNumber = objTreasury.LoadAccountingDocumentNumber.Tables(0).Rows(0).Item("DocumentNumber")
                mintTravelAgencyBrachId = gintTravelAgencyBranchID
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Sub

        Private Sub SaveItem()
            Me.AccountNumber = ReturnAccountNumber(cboCashAccountNumber.SelectedValue)

            If Not VerifyIfClosed(1) Then
                MsgBox("Esta Intentando Emitir un Recibo de Caja en la Fecha: " & Me.dtmDate.Text & " pero ya se realizó el cierre de caja para esta cuenta")
                'MsgBox("¡Ya se realizó el cierre de caja para esta cuenta en esta misma Fecha!")
            ElseIf ClosingContable(Me.dtmDate.Value) = False Then
                MsgBox("¡Ya se realizó el cierre Contable!")
            Else
                Dim objTreasury As New Treasury.clsRC
                Dim ImpOrg As Boolean

                ImpOrg = Me.chkOriginal.CheckState()
                Try
                    If Me.txtTRM.Enabled = True Then
                        If Len(Me.txtTRM.Text) > 0 Then
                            If IsNumeric(Me.txtTRM.Text) Then
                                If CDec(Me.txtTRM.Text) = 0 Then
                                    MessageBox.Show("Debe digitar la tasa de cambio", "Recibo de caja", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                End If
                            Else
                                MessageBox.Show("Debe digitar la tasa de cambio", "Recibo de caja", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            End If
                        Else
                            MessageBox.Show("Debe digitar la tasa de cambio", "Recibo de caja", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End If

                    ''''If VerifyIfClosed() = False Then
                    objTreasury.UdlFileName = gstrBackOfficeUDLName
                    objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                    objTreasury.ThirdPartyID = mintThirdPartyID
                    objTreasury.CompanyID = gintCompanyID

                    objTreasury.CashBankID = ReturnBankID(Me.cboCashAccountNumber.SelectedValue)
                    objTreasury.CashAccountNumber = ReturnAccountNumber(cboCashAccountNumber.SelectedValue)

                    If Me.cboTCAccountNumber.SelectedValue Is Nothing Then
                        objTreasury.TCBankID = 0
                        objTreasury.TCAccountNumber = ""
                    Else
                        objTreasury.TCBankID = ReturnBankID(Me.cboTCAccountNumber.SelectedValue)
                        objTreasury.TCAccountNumber = ReturnAccountNumber(Me.cboTCAccountNumber.SelectedValue)
                    End If

                    objTreasury.Observation = Me.txtObservation.Text
                    objTreasury.CoinIATACode = cboListCoins.SelectedValue 'Modificación 18052005 ReturnCoinIATACode(Me.cboCashAccountNumber.Text)
                    objTreasury.TRM = CType(Me.txtTRM.Text, Decimal)
                    objTreasury.RCDate = Me.dtmDate.Value

                    'AccountingDocumentID
                    objTreasury.AccountingDocumentID = 4
                    objTreasury.Value = mdecTotalPayment
                    objTreasury.TreasuryTransactionTypeID = 7 '**Recibo de Caja 
                    objTreasury.mdecTotalInvoices = Me.mdecTotalBills

                    'Datasets
                    objTreasury.PaymentDetail = mdsPaymentDetail
                    objTreasury.ConceptDataset = mdsConcepts
                    objTreasury.AccountMovement = mdsAccountMovement
                    objTreasury.Invoices = mdsInvoice
                    objTreasury.EnabledCreditCardAccount = Me.chkBox.CheckState
                    objTreasury.DocumentNumber = ""
                    ''''''''''''''''''''   
                    'add manuel, 
                    'verificamos si la numeración es manual
                    Dim blnNumeroManual As Boolean
                    Dim objAccountingDocuments As New AccountingDocuments.clsConsecutiveOfDocuments

                    objAccountingDocuments.UdlFileName = gstrBackOfficeUDLName
                    objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID
                    objAccountingDocuments.AccountingDocumentID = 4   '(RCaja)
                    objAccountingDocuments.TravelAgencyBranchID = gintTravelAgencyBranchID

                    Try
                        objAccountingDocuments.Load()
                        blnNumeroManual = objAccountingDocuments.Manual
                    Catch ex As Exception
                        MessageBox.Show("Imposible validar el documento", "Recibos de Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End Try

                    If blnNumeroManual Then
                        objTreasury.Manual = 1
                    Else
                        objTreasury.Manual = 0
                    End If

                    Dim strNumero As String = ""
                    If blnNumeroManual Then

                        Dim message, title, defaultValue As String

                        message = "Digite el número del Recibo"
                        title = "Número"
                        defaultValue = ""

                        strNumero = InputBox(message, title, defaultValue)

                        If Not IsNumeric(strNumero) Then  'que sea numerico
                            MsgBox("El número del recibo no puede contener caracteres")
                            Exit Sub
                        End If

                        If Len(strNumero) = 0 Then
                            MsgBox("Debe digitar el número del recibo")
                            Exit Sub
                        Else
                            Dim objDatabase As New DataBaseCompV2.clsDbOperation
                            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                            objDatabase.SPName = "sp_getNumero"
                            objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtNonQuery
                            objParameters = New Collection

                            AddParameter("@intTravelAgencyBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                            AddParameter("@strNumero", DbType.String, strNumero, ParameterDirection.Input)
                            AddParameter("@intDocumento", DbType.Int32, 4, ParameterDirection.Input)
                            AddParameter("@blbEncontro", DbType.Byte, 0, ParameterDirection.InputOutput)

                            If objDatabase.ExecuteSP(objParameters) Then

                                Dim intEsta As Integer

                                intEsta = objParameters.Item(4).value()

                                If intEsta = 1 Then

                                    MsgBox("El número ya existe")
                                    Exit Sub
                                End If
                            End If
                            objTreasury.DocumentNumber = strNumero
                        End If
                    End If
                    ''''''''''''''  
                    objTreasury.Save(gstrUsuario)
                    mintDocumentNumber = objTreasury.DocumentNumber

                    If MsgBox("El recibo número: " & mintDocumentNumber.ToString & " ha sido Guardado, desea imprimirlo?", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                        PrintReport(mintDocumentNumber, mintDocumentNumber, ImpOrg)
                    End If

                    CustomerPayedRC()
                    'Me.tabListDetail.SelectedTab = Me.tabList

                    Call RefrehsForm()

                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)

                    gTlbSaveToolBarState(Me.Name)
                    '''Else 
                    '''   MsgBox("¡Ya se realizó el cierre de caja para el día de hoy!")
                    '''Exit Sub
                    ''''End If 
                Catch ex As Exception
                    'If ex.Then Then
                    MessageBox.Show(ex.Message, Me.Text)
                    DeletepaymentFromGrid()
            Call PaymentTotalAmount()
            Call Totalice()
            Me.grdPayment.Refresh()
                Finally
                    objTreasury = Nothing
                End Try
            End If
        End Sub

        Private Function ClosingContable(ByVal dtDate As DateTime) As Boolean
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

        Private Sub RefrehsForm()
            CreatePaymentMethods()
            CreateConceptDataset()
            CreateInvoiceDataset()
            mCreateDataSetBalance()

            mdecRCTotal = 0.0
            mdecTotalBills = 0.0
            mdecTotalConcepts = 0.0
            mdecTotalPayment = 0.0
            mdecValueToPay = 0.0

            Me.cboPaymentMethodS.SelectedIndex = 0

            Me.txtTotal.Text = ""
            Me.txtTotalBills.Text = ""
            Me.txtTotalConcepts.Text = ""
            Me.txtValueToPay.Text = "0.0"
            Me.txtTotalPaymetMethods.Text = "0.0"

            Me.grdPayment.DataSource = mdsPaymentDetail.Tables(0)
            Me.grdPayment.Refresh()
            StylePayments()

            Me.dtGridInvoice.DataSource = mdsInvoice.Tables(0)
            Me.dtGridInvoice.Refresh()
            StyleInvoices()
        End Sub

        Private Function LoadReport()
            Dim objReport As New Treasury.clsTreasuryReports
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument

            Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
            rptReport.Load("..\Treasury\TreasuryReports\RC.rpt")
            tbCurrent = rptReport.Database.Tables(0)
            tbCurrent.SetDataSource(mdsDSRC.Tables(0))
            Dim objfrmReportView As frmReportView1
            objfrmReportView = New frmReportView1
            objfrmReportView.Source = rptReport
            objfrmReportView.EnableOnlyPdf = True
            objfrmReportView.Show()
            objfrmReportView = Nothing

            objReport = Nothing
        End Function

        Function LoadDataSetToFillReport()
            Dim objReport As New Treasury.clsRC

            objReport.UdlFileName = gstrBackOfficeUDLName
            objReport.DocumentNumber = CType(mstrRC, String)
            objReport.TravelAgencyBranchID = gintTravelAgencyBranchID
            mdsDSRC = objReport.ListRCToPrint

            objReport = Nothing
        End Function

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

        Function ReturnCoinIATACode(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intLen - 2, 3)
            Return strBankID
        End Function

        Private Sub cmdSearchCustomer_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdSearchCustomer.Click
            SearchCustomer()
        End Sub

        Public Function VerifyIfCustomerWihtBills(ByVal intThirdPartyID As Integer) As Boolean
            Dim blnVerify As Boolean = False
            Dim objCustomerRC As New Treasury.clsRC
            objCustomerRC.ThirdPartyID = intThirdPartyID
            objCustomerRC.TravelAgencyBranchID = gintTravelAgencyBranchID
            If cboListCoins.SelectedValue = "USD" Then
                objCustomerRC.CoinIATACode = ""
            Else
                'objCustomerRC.CoinIATACode = cboListCoins.SelectedValue
                objCustomerRC.CoinIATACode = ""
            End If

            objCustomerRC.UdlFileName = gstrBackOfficeUDLName
            objCustomerRC.LoadInvoicesWithBalance()

            If objCustomerRC.LoadInvoicesWithBalance.Tables(0).Rows.Count = 0 Then
                blnVerify = True
            End If

            Return blnVerify
        End Function

        Private Sub SearchCustomer()
            RefrehsForm()
            CustomerPayedRC()
            Dim objSearch As New frmCustomerSearch
            Try
                objSearch.SearchName = "Buscar Terceros"
                objSearch.ThirdPartyTypeID = 0
                objSearch.ShowDialog()

                If objSearch.OK = True Then
                    'mintCustomerID = objSearch.CustomerID
                    'objSearch.Customer.ID = mintCustomerID
                    'objSearch.Customer.ThirdParty.DocumentNumber = ""
                    objSearch.ThridParty.Load()
                    mintThirdPartyID = objSearch.ThridParty.ID
                    Me.txtFirstName.Text = objSearch.ThridParty.FirstName
                    Me.txtLastname.Text = objSearch.ThridParty.LastName
                    Me.txtIdentification.Text = objSearch.ThridParty.DocumentNumber

                    If mintThirdPartyID > 0 Then
                        'Me.mdsInvoice = Nothing
                        Call ListBillsToPay()
                    Else
                        MsgBox("Debe seleccionar un cliente")
                    End If
                Else
                    mintCustomerID = 0
                    Me.txtFirstName.Text = ""
                    Me.txtLastname.Text = ""
                    Me.txtIdentification.Text = ""
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Sub

        Private Function ListBillsToPay(Optional ByVal strName As String = "")
            Dim dsDataSet As New DataSet
            Dim intIndex As Integer
            Dim drRow As DataRow

            If mintThirdPartyID > 0 Then
                If IsNothing(mdsInvoice) = False Then
                    Me.dtGridInvoice.DataSource = mdsInvoice.Tables(0)
                    Me.dtGridInvoice.Refresh()
                    StyleInvoices()
                End If
            End If
        End Function

        Private Sub StyleInvoices()
            dtGridInvoice.DataSource = mdsInvoice.Tables(0)
            dtGridInvoice.Refresh()
            dtGridInvoice.TableStyles(0).MappingName = mdsInvoice.Tables(0).TableName
            dtGridInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
            dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
            If Me.cboListCoins.SelectedValue = "COP" Then
                dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "ValorAplicadoCOP"
            Else
                dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "ValorAplicadoUSD"
            End If
            dtGridInvoice.TableStyles(0).GridColumnStyles(3).MappingName = "TRMINVOICE"
        End Sub

#Region "DATASETS"
        Private Sub CreatePaymentMethods()
            Dim objPaymentMethods As New Treasury.clsCreateTreassuryDatasets
            mdsPaymentDetail = objPaymentMethods.CreatePaymentMethods
            objPaymentMethods = Nothing
        End Sub

        Private Sub CreateConceptDataset()
            Dim objConcepts As New Treasury.clsCreateTreassuryDatasets
            mdsConcepts = objConcepts.ConceptsDatasetAndTP
            objConcepts = Nothing
        End Sub

        Private Sub CreateInvoiceDataset()
            Dim objInvoice As New Treasury.clsCreateTreassuryDatasets
            mdsInvoice = objInvoice.CreateInvoiceDatasetRC
            mdsInvoicewithBalance = objInvoice.CreateInvoiceDatasetRC
            objInvoice = Nothing
        End Sub

        Private Sub mCreateDataSetBalance()
            Dim objBalance As New Treasury.clsCreateTreassuryDatasets
            mdsBalance = objBalance.CreateDataSetBalance
            objBalance = Nothing
        End Sub
#End Region

        Private Sub btnConcepts_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnConcepts.Click
            AddConcepts()
            Totalice()
        End Sub

        Private Sub AddConcepts()
            If mintThirdPartyID > 0 Then
                Dim objNewForm As New frmTreasuryConcepts
                objNewForm.Concepts = mdsConcepts
                objNewForm.ThirdPartyID = mintThirdPartyID
                objNewForm.AccountingDocumentID = 4
                objNewForm.ShowDialog()
                mdsConcepts = objNewForm.Concepts
                mdecTotalConcepts = objNewForm.Total
                objNewForm = Nothing
            Else
                MsgBox("¡Debe seleccionar un cliente!")
            End If
            Totalice()
        End Sub

        Private Sub LoadCustomer()
            Dim intoldTP As Integer = 0
            intoldTP = mintThirdPartyID
            Dim objThridParty As New ThirdParties.clsThirdParties
            If Len(txtIdentification.Text) > 0 Then
                Try
                    With objThridParty
                        .UdlFileName = gstrBackOfficeUDLName
                        .DocumentNumber = txtIdentification.Text
                        .DocumentTypeID = 0
                        .LoadByDocumentNumber()

                        mintThirdPartyID = .ID
                        Me.txtFirstName.Text = .FirstName
                        Me.txtLastname.Text = .LastName
                        Me.txtIdentification.Text = .DocumentNumber

                        If mintThirdPartyID > 0 Then
                            'Me.mdsInvoice = Nothing
                            If intoldTP <> mintThirdPartyID Then
                                Call RefrehsForm()
                                Call CustomerPayedRC()
                                Call ListBillsToPay()
                            End If
                        Else
                            MsgBox("No se encontro el cliente con documento: " & Me.txtIdentification.Text)
                        End If
                    End With
                Catch ex As Exception
                    Call RefrehsForm()
                    Call NewItem()
                    MessageBox.Show("Tercero no encontrado")
                Finally
                    objThridParty = Nothing
                End Try
            End If
        End Sub

        Private Sub LoadCustomery()
            Dim objCustomer As New Customer.clsCustomer
            If Len(txtIdentification.Text) > 2 Then
                Try
                    With objCustomer
                        .UdlFileName = gstrBackOfficeUDLName
                        .ThirdParty.TravelAgencyBranchID = gintTravelAgencyBranchID
                        '.ThirdParty.ThirdPartyTypeID = 1
                        .ThirdParty.DocumentNumber = txtIdentification.Text
                        .ThirdParty.FirstName = "%"
                        .ThirdParty.LastName = "%"
                        .Load()

                        txtIdentification.Text = objCustomer.ThirdParty.DocumentNumber
                        Me.txtFirstName.Text = objCustomer.ThirdParty.FirstName
                        Me.txtLastname.Text = objCustomer.ThirdParty.LastName
                        mintCustomerID = objCustomer.ID
                        mintThirdPartyID = objCustomer.ThirdPartyID

                        If mintCustomerID = 0 Then
                            MsgBox("Debe seleccionar un cliente")
                        Else
                        End If
                    End With
                Catch ex As Exception
                    Call RefrehsForm()
                    Call NewItem()
                    MessageBox.Show("Usuario no encontrado")
                End Try
            End If
        End Sub

        Private Sub cmdPrintInvoice_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            LoadDataSetToFillReport()
            LoadReport()
        End Sub

        Private Sub tabListDetail_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles tabListDetail.SelectedIndexChanged
            Call CustomerPayedRC()
        End Sub

        Private Function PrintReport(ByVal strInitialRC As String, ByVal strFinalRC As String, ByVal bOriginal As Boolean, Optional ByVal Report As String = "")
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim strReportPath As String
            Dim strReportName As String
            Dim objReportFormats As New ReportFormats.clsFormats
            Dim strMontoLetras As String
            Dim decAmount As Decimal
            Dim strCoin As String
            Dim decTRM As Decimal
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparameter As SqlClient.SqlParameter
            ' epiraneque  21/09/2006
            ' Ajuste para establecer conexión del reporte con la base de datos con seguridad
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim intPwd As Integer
            Try
                objReportFormats.UdlFileName = gstrBackOfficeUDLName
                objReportFormats.FormatTypeID = 2   'Recibo de Caja
                objReportFormats.DefaultReport = True
                objReportFormats.LoadReportFormats()

                With objReportFormats
                    strReportPath = .ReportPath
                    strReportName = .ReportName
                End With
            Catch ex As Exception
                MessageBox.Show("No se pudo cargar los datos del reporte", "Recibo de Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Function
            Finally
                objReportFormats = Nothing
            End Try

            If strReportName = "rcEstandar.rpt" Then
                Dim poneCopia As Integer
                poneCopia = 1

                If Me.chkOriginal.Checked Then
                    poneCopia = 1
                Else
                    poneCopia = 0
                End If

                Dim dsRC As DataSet
                Dim objDatabaseR As New DataBaseCompV2.clsDbOperation

                objDatabaseR.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabaseR.SPName = "SP_PrintRC"
                objDatabaseR.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection

                AddParameter("@InitialRC", DbType.String, strInitialRC, ParameterDirection.Input)
                AddParameter("@FinalRC", DbType.String, strFinalRC, ParameterDirection.Input)
                AddParameter("@BranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)

                If objDatabaseR.ExecuteSP(objParameters) Then
                    dsRC = objDatabaseR.Dataset
                    Dim rReport As New Integra_Report.Integra_report.ReportDocument
                    Dim rReport1 As New ReportDocument
                    Dim rReport2 As New ReportDocument
                    Dim tbCurrent As CrystalDecisions.CrystalReports.Engine.Table
                    Dim tbCurrent1 As CrystalDecisions.CrystalReports.Engine.Table
                    Dim tbCurrent2 As CrystalDecisions.CrystalReports.Engine.Table

                    rReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\rcEstandar.rpt")
                    'rReport.SetParameterValue("copin", poneCopia)
                    rReport.SetParameterValue("copin", poneCopia)

                    tbCurrent = rReport.Database.Tables(0)
                    tbCurrent.SetDataSource(dsRC.Tables(0))

                    rReport1 = rReport.OpenSubreport("Concepto")
                    tbCurrent1 = rReport1.Database.Tables(0)
                    tbCurrent1.SetDataSource(dsRC.Tables(1))

                    rReport2 = rReport.OpenSubreport("Pagos")
                    tbCurrent2 = rReport2.Database.Tables(0)
                    tbCurrent2.SetDataSource(dsRC.Tables(2))
                    Me.PrintViewer.ParameterFieldInfo = rReport.ParameterFields
                    Me.PrintViewer.ReportSource = rReport
                    Me.PrintViewer.DisplayToolbar = True
                    Me.tabListDetail.SelectedTab = Me.Tabprint
                End If
                ' copiar el printdocument aquí
                Exit Function
            End If

            Try
                objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objParameters = New Collection

                AddParameter("@DocumentNumber", DbType.String, strInitialRC, ParameterDirection.Input)
                AddTxParameterDec("@decAmount", System.Data.SqlDbType.Decimal, 0, ParameterDirection.Output, CType(18, Byte), CType(4, Byte))
                AddParameter("@strNameCoin", DbType.String, "xxxxxxxxxxxxxxxxxxxx", ParameterDirection.InputOutput)
                AddTxParameterDec("@TRM", System.Data.SqlDbType.Decimal, 0, ParameterDirection.Output, CType(18, Byte), CType(2, Byte))

                objDatabase.SPName = "sp_AmountforRC"

                If objDatabase.ExecuteSP(objParameters) Then
                    objparameter = objParameters.Item(2)
                    decAmount = objparameter.Value
                    objparameter = objParameters.Item(3)
                    strCoin = objparameter.Value
                    objparameter = objParameters.Item(4)
                    decTRM = objparameter.Value
                Else
                    Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
                    Return False
                End If

                strCoin = strCoin.ToUpper()
                strMontoLetras = ValorLetras(decAmount, strCoin)
                rptReport.Load(Directory.GetCurrentDirectory().ToString() & strReportPath & strReportName)
                'rptReport.SetDatabaseLogon(gstrDBUser, gstrDBPassword, gstrDBServerName, gstrDBName)
                'rptReport.Refresh()
                rptReport.SetParameterValue("@InitialRC", strInitialRC)
                rptReport.SetParameterValue("@FinalRC", strFinalRC)
                rptReport.SetParameterValue("@BranchID", gintTravelAgencyBranchID)

                'epiraneque Control de impresión recibo original o copia
                'If strReportName = "RCPanturismo.rpt" Then
                rptReport.SetParameterValue("@Original", bOriginal)
                rptReport.SetParameterValue("@Manual", Me.impManual)
                'End If
                '*******************************************************************************
                If strReportName.ToLower = "rc.rpt" Then
                    rptReport.SetParameterValue("@TRM", decTRM)
                End If
                ' epiraneque  21/09/2006
                ' Ajuste para establecer conexión del reporte con la base de datos con seguridad
                intPwd = Len(gstrDBPassword)
                If intPwd > 0 Then
                    For Each MyTable In rptReport.Database.Tables
                        myLogin = MyTable.LogOnInfo
                        myLogin.ConnectionInfo.Password = gstrDBPassword
                        myLogin.ConnectionInfo.UserID = gstrDBUser
                        MyTable.ApplyLogOnInfo(myLogin)
                    Next
                End If
                '*******************************************************************************
                PrintDocument(rptReport)
            Catch ex As Exception
                MessageBox.Show("Imposible Generar Reporte", "Recibo de Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Function

        Private Function PrintDocument(ByVal Report As ReportDocument)
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            Me.mintThirdPartyID = 0

            Me.PrintViewer.ReportSource = Report
            Me.PrintViewer.ParameterFieldInfo = Report.ParameterFields
            RemoveHandler tabListDetail.SelectedIndexChanged, AddressOf tabListDetail_SelectedIndexChanged
            Me.PrintViewer.DisplayToolbar = True
            Me.tabListDetail.SelectedTab = Me.Tabprint
            'AddHandler tabListDetail.SelectedIndexChanged, AddressOf tabListDetail_SelectedIndexChanged
            'Me.Refresh()
        End Function

#Region "PAYMENTS METHODS"
        Private Sub LoadPaymentMethods()
            Me.cboPaymentMethodS.Refresh()
            Me.cboPaymentMethodS.Items.Add("Seleccione una forma de pago")
            Me.cboPaymentMethodS.Items.Add("Tarjeta de Credito")            '1	Tarjeta de Credito(CC)
            Me.cboPaymentMethodS.Items.Add("Efectivo")                      '2  Efectivo(CA)
            Me.cboPaymentMethodS.Items.Add("Cheque")                        '3  Cheque(CH)
            Me.cboPaymentMethodS.SelectedIndex = 0
        End Sub

        Private Function ListCustomerCreditCards(Optional ByVal strName As String = "")
            'Dim objCards As New Treasury.clsMovements
            'Dim dsCustomerCards As New DataSet

            'Try
            '  objCards.UdlFileName = gstrBackOfficeUDLName
            '  objCards.CustomerID = mintCustomerID

            '  dsCustomerCards = objCards.ListCustomerCardsClassAndNumber
            '  Me.cboCustomerCreditCard.DataSource = dsCustomerCards.Tables(0)
            '  Me.cboCustomerCreditCard.DisplayMember = "ClassAndNumber"
            '  Me.cboCustomerCreditCard.ValueMember = "ID"

            'Catch ex As Exception
            '  MessageBox.Show(ex.Message, Me.Text)
            'Finally
            '  objCards = Nothing
            'End Try
        End Function

#End Region

        Private Sub cmdAddPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddPayment.Click
            If ValidatePayments() = True Then
                Call AddPaymentToGrid()
                Call PaymentTotalAmount()
                Call Totalice()
            End If
        End Sub

        Private Function ListBasicTable(ByVal strTableName As String) As DataSet
            Dim objBasicTables As New BasicTables.clsBasicTable
            Dim dsThirdParty As New DataSet

            Try
                objBasicTables.UdlFileName = "BackOffice.udl"
                objBasicTables.TableName = strTableName
                objBasicTables.Name = ""

                dsThirdParty = objBasicTables.List
                Me.cboCreditCardClass.DataSource = dsThirdParty.Tables(0)
                Me.cboCreditCardClass.DisplayMember = "Name"
                Me.cboCreditCardClass.ValueMember = "ID"

                Return dsThirdParty
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objBasicTables = Nothing
            End Try
        End Function

        Private Function AddPaymentToGrid()
            Dim intIndex As Integer
            Dim drRow As DataRow
            drRow = mdsPaymentDetail.Tables(0).NewRow
            drRow.Item(0) = Me.cboPaymentMethodS.SelectedIndex  'PaymentMethodID
            drRow.Item(1) = 0  'DocumentNumber()
            drRow.Item(2) = 4   'AccountingDocumentID()
            drRow.Item(3) = gintTravelAgencyBranchID 'AgencyBranchID()

            drRow.Item(5) = CType(Me.txtValueToPay.Text, Decimal) 'Amount    
            drRow.Item(6) = 0

            Select Case cboPaymentMethodS.SelectedIndex
                Case 1  'Credit Card 
                    drRow.Item(4) = Me.cboCreditCardClass.Text & "-" & Me.txtCardNumber.Text 'Number
                    drRow.Item(7) = Me.txtVoucher.Text  'AuthorizationCode()
                    drRow.Item(9) = Me.cboCreditCardClass.Text & "-" & Me.txtCardNumber.Text 'Number
                Case 2  'Cash
                    drRow.Item(4) = "Pago en Efectivo"  'Detail
                    drRow.Item(7) = "Efectivo"   'AuthorizationCode()
                    drRow.Item(9) = "Efectivo"  'Number
                Case 3  'Check  
                    drRow.Item(4) = Me.txtCardNumber.Text 'Detail
                    drRow.Item(7) = Me.txtVoucher.Text  'AuthorizationCode()
                    drRow.Item(9) = Me.txtCardNumber.Text 'Number
                Case Else
            End Select

            drRow.Item(8) = CType(Me.cboPaymentMethodS.SelectedItem, String)  'PaymentMethodName
            mdsPaymentDetail.Tables(0).Rows.Add(drRow)

            If mdsPaymentDetail.Tables(0).Rows.Count > 0 Then
                StylePayments()
            End If
        End Function

        Private Sub DeletepaymentFromGrid()
            If mdsPaymentDetail.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Métodos de Pago", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                Dim drInvoice As DataRow
                actRow1 = Me.grdPayment.CurrentCell.RowNumber
                mdsPaymentDetail.Tables(0).Rows.RemoveAt(actRow1)
                dtGridInvoice.Refresh()
            End If
        End Sub

        Private Sub StylePayments()
            Me.grdPayment.DataSource = mdsPaymentDetail.Tables("PaymentMethod")
            Me.grdPayment.TableStyles(0).MappingName = mdsPaymentDetail.Tables("PaymentMethod").TableName
            Me.grdPayment.TableStyles(0).GridColumnStyles(0).MappingName = "Number"
            Me.grdPayment.TableStyles(0).GridColumnStyles(1).MappingName = "Amount"
            Me.grdPayment.TableStyles(0).GridColumnStyles(2).MappingName = "PaymentMethodName"
        End Sub

        Private Function ValidateReadyToSave() As Boolean
            Dim blnValidate As Boolean = True

            If mintThirdPartyID > 0 Then
                If Me.txtTRM.Enabled = True Then
                    If CType(Me.txtTRM.Text, Decimal) = 0 Then
                        blnValidate = False
                        MsgBox("¡Debe digitar un valor para el TRM!", MsgBoxStyle.Exclamation)
                        Exit Function
                    End If
                End If

                If CType(Me.txtTotal.Text, Decimal) < 0 Then
                    blnValidate = False
                    MsgBox("¡Verifique las formas de pago!", MsgBoxStyle.Exclamation)
                    Exit Function
                End If

                If ComparePaymentsToTotal() = False Then
                    blnValidate = False
                    MsgBox("¡Debe digitar una cantidad!", MsgBoxStyle.Exclamation)
                    Exit Function
                End If

                '***valida si la moneda selecionada y la de la cuenta son iguales
                'If ReturnCoinIATACode(Me.cboTCAccountNumber.SelectedValue) <> Me.cboListCoins.SelectedValue Then
                '  blnValidate = False
                '  MsgBox("¡La  moneda de la cuenta de tarjetas no es la misma que la del recibo!", MsgBoxStyle.Exclamation)
                '  Exit Function
                'End If

                '***valida si la moneda selecionada y la de la cuenta son iguales

                If ReturnCoinIATACode(Me.cboCashAccountNumber.Text) <> Me.cboListCoins.SelectedValue Then
                    blnValidate = False
                    MsgBox("¡La moneda de la cuenta de caja no es la misma que la del recibo!", MsgBoxStyle.Exclamation)
                    Exit Function
                End If

                If Len(Me.txtTotal.Text) > 0 Then
                    If CDec(Me.txtTotal.Text) < 0 Then
                        blnValidate = False
                        MsgBox("¡No puede hacer un recibo con valor negativo!", MsgBoxStyle.Exclamation)
                        Exit Function
                    End If
                End If
            Else
                blnValidate = False
                MsgBox("¡Seleccione un cliente!", MsgBoxStyle.Exclamation)
                Exit Function
            End If

            If mdsPaymentDetail.Tables(0).Rows.Count = 0 Then

                blnValidate = False
                MsgBox("¡Falta forma de pago!", MsgBoxStyle.Exclamation)
                Exit Function

            End If
            Return blnValidate
        End Function

        Private Function ValidatePayments() As Boolean
            Dim blnValidate As Boolean = True

            If mintThirdPartyID > 0 Then
                If CDec(txtTotalBills.Text) = 0 And CDec(txtTotalConcepts.Text) = 0 Then
                    If CType(Me.txtValueToPay.Text, Decimal) = 0 Then
                        blnValidate = False
                        MsgBox("¡Verifique las formas de pago!")
                        Exit Function
                    End If
                End If

                If CDec(txtTotalBills.Text) = 0 And CDec(txtTotalConcepts.Text) < 0 Then
                    blnValidate = False
                    MsgBox("¡Verifique las formas de pago!")
                    Exit Function
                End If

                'txtValueToPay
                If CDec(txtValueToPay.Text) < 0 Then
                    blnValidate = False
                    MsgBox("¡Verifique las formas de pago!")
                    Exit Function
                End If

                If Len(Me.txtValueToPay.Text) = 0 Then
                    If ComparePaymentsToTotal() = True Then
                        blnValidate = False
                        MsgBox("¡Debe digitar una cantidad!")
                        Exit Function
                    End If
                End If 'txtValueToPay


                If CType(Me.txtValueToPay.Text, Decimal) > Format(Val(mdecRemainningPayment), "###,###,###.00") Then
                    MsgBox("¡El valor digitado supera el saldo!")
                    blnValidate = False
                    Exit Function
                End If

                If Me.txtCardNumber.Enabled = True Then
                    If Me.txtCardNumber.Text = "" Then
                        blnValidate = False
                        MsgBox("¡Digite el número del cheque!")
                        Exit Function
                    End If
                End If

                If Me.txtCardNumber.Enabled = True And cboPaymentMethodS.SelectedIndex = 1 Then
                    If Me.txtCardNumber.TextLength <> 4 Then
                        blnValidate = False
                        MsgBox("¡El número de tarjeta debe tener 4 digitos!")
                        Exit Function
                    End If
                End If


                If Me.cboPaymentMethodS.SelectedIndex = 0 Then
                    blnValidate = False
                    MsgBox("Seleccione una Forma de pago")
                    Exit Function
                End If
            Else
                blnValidate = False
                MsgBox("¡Seleccione un cliente!")
                Exit Function
            End If
            Return blnValidate
        End Function

#Region "TOTALS BILLS CONCEPTS AND PAYMENT METHODS"
        Private Sub TotalBills()
            Dim intIndex As Integer
            Dim decSumValueToPay As Decimal = 0.0
            For intIndex = 0 To mdsInvoice.Tables(0).Rows.Count - 1
                If cboListCoins.SelectedValue = "COP" Then
                    decSumValueToPay = decSumValueToPay + CType(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoCOP"), Decimal)
                Else
                    decSumValueToPay = decSumValueToPay + CType(mdsInvoice.Tables(0).Rows(intIndex).Item("ValorAplicadoUSD"), Decimal)
                End If
            Next

            Me.txtTotalBills.Text = decSumValueToPay.ToString
            mdecTotalBills = decSumValueToPay.ToString

        End Sub

        Private Sub PaymentTotalAmount()
            Dim intIndex As Integer
            Dim decTotalAmount As Decimal

            decTotalAmount = 0.0
            If mdsPaymentDetail.Tables(0).Rows.Count > 0 Then
                For intIndex = 0 To mdsPaymentDetail.Tables(0).Rows.Count - 1
                    decTotalAmount = decTotalAmount + mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Amount")
                Next
            End If

            '       mdecTotalPayment = Math.Round(decTotalAmount, gintDecimalPrecision)
            mdecTotalPayment = (decTotalAmount)
            Me.txtTotalPaymetMethods.Text = Format(decTotalAmount, "###,###,##0.00")
        End Sub

        Private Function ComparePaymentsToTotal() As Boolean
            Dim decCompare As Decimal
            Dim blnCompare As Boolean = True

            decCompare = Format(mdecValueToPay, "###,###,##0.00") - Format(mdecTotalPayment, "###,###,##0.00")
            'decCompare = Math.Round(mdecValueToPay, 2) - Math.Round(mdecTotalPayment, 2)

            Select Case decCompare
                Case Is > 0
                    MsgBox("Verifique el pago")
                    blnCompare = False

                Case Is < 0
                    MsgBox("Verifique el pago")
                    blnCompare = False

                Case Is = 0

                    blnCompare = True
            End Select

            'If blnCompare And mdsPaymentDetail.Tables(0).Rows.Count = 0 Then
            '    AddCeroPayment()
            'End If

            Return blnCompare
        End Function

        Private Function AddCeroPayment()
            Dim intIndex As Integer
            Dim drRow As DataRow
            drRow = mdsPaymentDetail.Tables(0).NewRow
            drRow.Item(0) = 2  'Cash by default
            drRow.Item(1) = 0  'DocumentNumber()
            drRow.Item(2) = 4   'AccountingDocumentID()
            drRow.Item(3) = gintTravelAgencyBranchID 'AgencyBranchID()

            drRow.Item(5) = 0 'Amount    
            drRow.Item(6) = 0


            drRow.Item(4) = "Pago en Efectivo"  'Detail
            drRow.Item(7) = "Efectivo"   'AuthorizationCode()
            drRow.Item(9) = "Efectivo"  'Number


            drRow.Item(8) = "Efectivo" 'PaymentMethodName
            mdsPaymentDetail.Tables(0).Rows.Add(drRow)

            If mdsPaymentDetail.Tables(0).Rows.Count > 0 Then
                StylePayments()
            End If
        End Function


        Private Sub Totalice()

            'mdecValueToPay = Math.Round(mdecTotalBills, gintDecimalPrecision) + Math.Round(mdecTotalConcepts, gintDecimalPrecision)
            mdecValueToPay = (mdecTotalBills) + (mdecTotalConcepts)
            'mdecRemainningPayment = Math.Round(mdecValueToPay, gintDecimalPrecision) - Math.Round(mdecTotalPayment, gintDecimalPrecision)
            mdecRemainningPayment = (mdecValueToPay) - (mdecTotalPayment)

            Me.txtTotalConcepts.Text = Format(mdecTotalConcepts, "###,###,##0.00")
            Me.txtTotalBills.Text = Format(mdecTotalBills, "###,###,##0.00")
            '***Este es el total a pagar*********************
            Me.txtTotal.Text = Format(mdecValueToPay, "###,###,##0.00")
            Me.txtValueToPay.Text = Format(mdecRemainningPayment, "###,###,##0.00")
        End Sub
#End Region

        Private Sub grdPayment_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles grdPayment.KeyPress
            PaymentTotalAmount()
        End Sub

        Private Sub btnBills_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBills.Click
            AddBill()
            Totalice()
        End Sub

        Private Sub AddBill()
            If mintThirdPartyID > 0 Then
                If VerifyIfCustomerWihtBills(mintThirdPartyID) = True Then
                    MsgBox("¡El Cliente seleccionado no tiene facturas pendientes de pago con la moneda seleccionada!")
                Else
                    If CDec(Me.txtTRM.Text) > 0 Then
                        Dim objNewForm As New frmCustomerBills
                        objNewForm.Invoice = mdsInvoice 'mdsInvoicewithBalance
                        objNewForm.InvoicewithBalance = mdsInvoicewithBalance
                        objNewForm.CustomerName = Me.txtFirstName.Text & " " & Me.txtLastname.Text
                        objNewForm.ThirdPartyID = mintThirdPartyID
                        objNewForm.mdatRCDate = Me.dtmDate.Value
                        objNewForm.CoinIataCode = Me.cboListCoins.Text
                        objNewForm.Customerid = mintCustomerID
                        objNewForm.TRM = CDec(Me.txtTRM.Text)
                        objNewForm.LocalCoinIataCode = mstrLocalCoin
                        objNewForm.ShowDialog()
                        mdsInvoice = objNewForm.Invoice
                        mdsInvoicewithBalance = objNewForm.InvoicewithBalance
                        Call ListBillsToPay()
                        Call TotalBills()
                        mdecTotalBilling = objNewForm.TotalBilling
                        txtTotalBills.Text = mdecTotalBilling.ToString
                        objNewForm = Nothing
                    Else
                        MessageBox.Show("Falta digitar la TRM", "Recibos de Caja", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If
            Else
                MsgBox("¡Debe seleccionar un cliente!")
            End If
        End Sub

        Private Sub txtVoucher_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtVoucher.TextChanged

        End Sub

        Private Sub btnAnullateRC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAnullateRC.Click
            If blnDelRC = False Then
                MessageBox.Show("No está autorizado para realizar esta operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            Else
                If Devolution() = True Then
                    SearchRCTopTen()
                End If
            End If
        End Sub

        Private Function SearchRCTopTen()
            Dim objSearch As New Treasury.clsRC
            Try
                objSearch.UdlFileName = gstrBackOfficeUDLName
                objSearch.ID = 3
                objSearch.TravelAgencyBranchID = gintTravelAgencyBranchID
                objSearch.DocumentNumber = 0
                objSearch.InitialDate = DateAdd(DateInterval.Day, -1, Date.Now)
                objSearch.FinalDate = DateAdd(DateInterval.Day, 1, Date.Now)

                If objSearch.SearchRC.Tables.Count > 0 Then
                    StylesIssuedRC(objSearch.SearchRC())
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objSearch = Nothing
            End Try
        End Function

        Private Function IsAnulledDeposit() As Boolean
            Dim blnIsAnulled As Boolean
            Dim mintDepositID As Integer = 0
            Dim strDocumentNumber As String = ""

            If IsNothing(dgrGrid.DataSource) = False Then
                mintDepositID = CType(dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 5), Integer)
                strDocumentNumber = CType(dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 1), String)
                If LoadThirdPartyDeposit(mintDepositID, strDocumentNumber, TipoDepoistoEnum.Anulado) Then
                    blnIsAnulled = True
                End If
            End If
            Return blnIsAnulled
        End Function

        Private Function IsAplicatedDeposit() As Boolean
            Dim blnIsAnulled As Boolean
            Dim mintDepositID As Integer = 0
            Dim strDocumentNumber As String = ""

            If IsNothing(dgrGrid.DataSource) = False Then
                mintDepositID = CType(dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 5), Integer)
                strDocumentNumber = CType(dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 1), String)
                If LoadThirdPartyDeposit(mintDepositID, strDocumentNumber, TipoDepoistoEnum.Aplicado) Then
                    blnIsAnulled = True
                End If
            End If
            Return blnIsAnulled
        End Function

        Private Function IsReturnedDeposit() As Boolean
            Dim blnIsAnulled As Boolean
            Dim mintDepositID As Integer = 0
            Dim strDocumentNumber As String = ""

            If IsNothing(dgrGrid.DataSource) = False Then
                mintDepositID = CType(dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 5), Integer)
                strDocumentNumber = CType(dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 1), String)
                If LoadThirdPartyDeposit(mintDepositID, strDocumentNumber, TipoDepoistoEnum.Devuelto) Then
                    blnIsAnulled = True
                End If
            End If
            Return blnIsAnulled
        End Function

        Private Function LoadThirdPartyDeposit(ByVal intDepositID As Integer, ByVal strDocument As String, ByVal TipoDeposito As TipoDepoistoEnum) As Boolean
            Dim blnResult As Boolean
            Dim objTreasury As New Treasury.Treasury.clsDeposits
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.ID = intDepositID
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID

                With objTreasury
                    Select Case TipoDeposito
                        Case TipoDepoistoEnum.Anulado
                            If .LoadDepositAnulled(intDepositID, strDocument, Treasury.Treasury.clsDeposits.TipoDepositoEnum.Anulado) Then
                                blnResult = True
                            End If
                        Case TipoDepoistoEnum.Aplicado
                            If .LoadDepositAnulled(intDepositID, strDocument, Treasury.Treasury.clsDeposits.TipoDepositoEnum.Aplicado) Then
                                blnResult = True
                            End If
                        Case TipoDepoistoEnum.Devuelto
                            If .LoadDepositAnulled(intDepositID, strDocument, Treasury.Treasury.clsDeposits.TipoDepositoEnum.Devuelto) Then
                                blnResult = True
                            End If
                    End Select
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try

            Return blnResult
        End Function

        Private Function Devolution() As Boolean
            Dim dtRCDate As DateTime
            dtRCDate = CType(dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 0), Date)

            Dim DateRC As New Date(Year(dtRCDate), Month(dtRCDate), DateAndTime.Day(dtRCDate))
            Dim DateToDay As New Date(Year(Today), Month(Today), DateAndTime.Day(Today))

            If DateDiff(DateInterval.Day, DateRC, DateToDay) > 0 Then
                MsgBox("!No puede anular un recibo anterior a la fecha¡")
                Return False
                Exit Function
            End If

            If ClosingContable(DateRC) = False Then
                MsgBox("¡Ya se realizó el cierre Contable!")
                Return False
                Exit Function
            End If
            'Modificacion: No permitir Anular un RC cuando se ha generado por un Deposito de cliente y este ha sido ANulado, Aplicado o Devuelto
            '              SOR Especial COL
            'Autor: Omar Rojas
            'Fecha: 29/03/2011
            If Not IsAnulledDeposit() Then
                If Not IsAplicatedDeposit() Then
                    If Not IsReturnedDeposit() Then
                        If CType(dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 3), String) = "Anulado" Then
                            MsgBox("¡El recibo ya se encuentra anulado!")
                            Return False
                            Exit Function
                        End If
                        If Not VerifyIfClosedCancellation(0, dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 1), dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 6)) Then
                            MsgBox("No se puede Anular el recibo de caja para el día " & CType(Me.mLoadRCForEdit.Item(0), TreasuryClassRC).DateRc & ". ¡Ya existe cierre de caja para la Cuenta " & CType(Me.mLoadRCForEdit.Item(0), TreasuryClassRC).Account, MsgBoxStyle.Exclamation)
                        Else
                            Dim objFrame As New frmAnularRC
                            objFrame.DocumentId = CType(dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 5), Integer)
                            objFrame.DocumentNumber = CType(dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 1), Integer)
                            objFrame.ShowDialog()
                            Return True
                        End If
                    Else
                        MsgBox("¡El Recibo de Caja no se puede anular, porque el Deposito de Cliente que lo genero esta Devuelto!")
                        Return False
                        Exit Function
                    End If
                Else
                    MsgBox("¡El Recibo de Caja no se puede anular, porque el Deposito de Cliente que lo genero esta Aplicado!")
                    Return False
                    Exit Function
                End If
            Else
                MsgBox("¡El Recibo de Caja no se puede anular, porque el Deposito de Cliente que lo genero esta Anulado!")
                Return False
                Exit Function
            End If
        End Function

        Private Sub chkEnableCreditCard_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            'If Me.chkEnableCreditCard.Checked = False Then
            '  Me.cboTCAccountNumber.Enabled = False
            'Else
            '  Me.cboTCAccountNumber.Enabled = True
            'End If
        End Sub

        Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
            DeletepaymentFromGrid()
            Call PaymentTotalAmount()
            Call Totalice()
            Me.grdPayment.Refresh()
        End Sub

#Region "TRM"
        Private Sub txtTRM_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTRM.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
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
#End Region
        Private Function VerifyIfClosedCancellation(Optional ByVal TreasuryAccountID As Integer = 0, Optional ByVal Document As String = "", Optional ByVal ThirdParties As Integer = 0) As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Try
                Dim intID As Integer
                Dim intIdexfOfSelectedItem As DataRowView = Me.cboCashAccountNumber.SelectedItem
                ' cboTCAccountNumber

                Try
                    With objTreasury
                        .UdlFileName = gstrBackOfficeUDLName
                        .AgencyBranchID = gintTravelAgencyBranchID
                        .AccountNumber = CType(Me.mLoadRCForEdit.Item(0), TreasuryClassRC).Account
                        .DateIssue = CType(Me.mLoadRCForEdit.Item(0), TreasuryClassRC).DateRc
                        If TreasuryAccountID <> 0 Then
                            intID = CInt(intIdexfOfSelectedItem.Item("TreasuryAccountsID"))
                            .TreasuryAccountsID = intID
                        Else
                            .TreasuryAccountsID = Me.ObtainAccountbyIDNew(Document, ThirdParties)
                        End If

                    End With

                    Return objTreasury.VerifyIFClosedNew()

                Catch ex As Exception
                    Return True
                End Try

            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function VerifyIfClosed(Optional ByVal TreasuryAccountID As Integer = 0, Optional ByVal Document As String = "", Optional ByVal ThirdParties As Integer = 0) As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Try
                Dim intID As Integer
                Dim intIdexfOfSelectedItem As DataRowView = Me.cboCashAccountNumber.SelectedItem
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = Me.AccountNumber
                    .DateIssue = Me.dtmDate.Value
                    If TreasuryAccountID <> 0 Then
                        intID = CInt(intIdexfOfSelectedItem.Item("TreasuryAccountsID"))
                        .TreasuryAccountsID = intID
                    Else
                        .TreasuryAccountsID = Me.ObtainAccountbyIDNew(Document, ThirdParties)
                    End If
                    ''---Me.cboCashAccountNumber.SelectedValue
                End With

                Return objTreasury.VerifyIFClosedNew()
            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try
        End Function
        Private Function ObtainAccountbyIDNew(ByVal Document As String, ByVal ThirdParties As Integer) As Integer
            Dim TreasuryAccountID As Integer
            Dim objTreasury As New Treasury.clsClosing
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .ThirdParty = ThirdParties
                    .DocumentNumber = Document
                End With
                Dim strCuenta As String = ""
                TreasuryAccountID = objTreasury.ObtainAccountbyIDNewRC(strCuenta)
                Me.AccountNumber = strCuenta
            Catch ex As Exception

            End Try
            Return TreasuryAccountID
        End Function
        Private Function ObtainDateofClosed() As DateTime
            Dim objTreasury As New Treasury.clsClosing
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = Me.AccountNumber
                    .DateIssue = Me.dtmDate.Value
                End With
                Return objTreasury.ObtainDateClosed
            Catch ex As Exception
                MsgBox(ex.ToString)
                Return New Date(1900, 1, 1)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function mLoadRCForEdit() As ArrayList
            Dim objTreasuryRC As Treasury.clsRC
            Dim dsRc As DataSet
            Dim strCuenta As String
            Dim intBankId As Integer
            Dim intIndex As Integer
            Dim decSumValueToPay As Decimal = 0.0
            Dim decTotalAmount As Decimal
            Dim arrDatosRC As New ArrayList
            Dim objTreasuryRCEdit As New TreasuryClassRC
            Try
                If mListAccountNumber(False) = False Then
                    Exit Function
                End If

                objTreasuryRC = New Treasury.clsRC

                With objTreasuryRC
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 5)
                    dsRc = .LoadRC()
                End With

                Me.txtIdentification.Text = dsRc.Tables(0).Rows(0).Item("Identificacion")
                Me.txtFirstName.Text = dsRc.Tables(0).Rows(0).Item("FirstName")
                Me.txtLastname.Text = dsRc.Tables(0).Rows(0).Item("LastName")

                If Not IsDBNull(dsRc.Tables(0).Rows(0).Item("Observation")) Then
                    Me.txtObservation.Text = dsRc.Tables(0).Rows(0).Item("Observation")
                Else
                    Me.txtObservation.Text = ""
                End If

                RemoveHandler dtmDate.ValueChanged, AddressOf dtmDate_ValueChanged
                Me.dtmDate.Value = dsRc.Tables(0).Rows(0).Item("IssueDate")
                AddHandler dtmDate.ValueChanged, AddressOf dtmDate_ValueChanged

                If Not IsDBNull(dsRc.Tables(0).Rows(0).Item("TRM")) Then
                    Me.txtTRM.Text = Format(CType(dsRc.Tables(0).Rows(0).Item("TRM"), Decimal), "###,###,###.00")
                Else
                    Me.txtTRM.Text = "0.00"
                End If

                Dim dv As New DataView(dsRc.Tables(0), "BankAccountTypeID = 3 Or BankAccountTypeID = 4", "", DataViewRowState.CurrentRows)

                If dv.Count > 0 Then
                    intBankId = dv.Item(0).Item("BankID")
                    strCuenta = dv.Item(0).Item("AccountNumber")
                    strCuenta = CType(intBankId, String) & "-" & strCuenta
                    Me.cboCashAccountNumber.SelectedValue = strCuenta
                    objTreasuryRCEdit.Account = ReturnAccountNumber(cboCashAccountNumber.SelectedValue)
                    objTreasuryRCEdit.DateRc = Me.dtmDate.Value
                    arrDatosRC.Add(objTreasuryRCEdit)
                End If
                Return arrDatosRC

                Dim DV1 As New DataView(dsRc.Tables(0), "BankAccountTypeID <> 3 Or BankAccountTypeID = 4", "", DataViewRowState.CurrentRows)

                If DV1.Count > 0 Then
                    'Me.chkEnableCreditCard.Checked = True
                    intBankId = DV1.Item(0).Item("BankID")
                    strCuenta = DV1.Item(0).Item("AccountNumber")
                    strCuenta = CType(intBankId, String) & "-" & strCuenta

                    Me.cboTCAccountNumber.SelectedValue = strCuenta
                End If

                'Facturas Canceladas
                dtGridInvoice.DataSource = Nothing

                If Not IsNothing(dsRc.Tables(1)) Then
                    dtGridInvoice.DataSource = dsRc.Tables(1)
                    dtGridInvoice.TableStyles(0).MappingName = dsRc.Tables(1).TableName
                    dtGridInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "ValorAplicado"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(3).MappingName = "TRMINVOICE"
                    dtGridInvoice.AllowNavigation = True

                    For intIndex = 0 To dsRc.Tables(1).Rows.Count - 1
                        decSumValueToPay = decSumValueToPay + CType(dsRc.Tables(1).Rows(intIndex).Item("ValorAplicado"), Decimal)
                    Next
                    Me.txtTotalBills.Text = decSumValueToPay.ToString
                    mdecTotalBills = decSumValueToPay.ToString

                    Me.txtTotalBills.Text = Format(mdecTotalBills, "###,###,##0.00")
                End If

                'Conceptos Asociados
                decSumValueToPay = 0.0

                If Not IsNothing(dsRc.Tables(3)) Then
                    For intIndex = 0 To dsRc.Tables(3).Rows.Count - 1
                        decSumValueToPay = decSumValueToPay + CType(dsRc.Tables(3).Rows(intIndex).Item("ConceptAmount"), Decimal)
                    Next
                    Me.txtTotalConcepts.Text = decSumValueToPay.ToString
                    mdecTotalBills = decSumValueToPay.ToString

                    Me.txtTotalConcepts.Text = Format(mdecTotalBills, "###,###,##0.00")
                End If

                'Forma de pago
                Me.grdPayment.DataSource = dsRc.Tables(2)
                Me.grdPayment.TableStyles(0).MappingName = dsRc.Tables(2).TableName
                Me.grdPayment.TableStyles(0).GridColumnStyles(0).MappingName = "Detail"
                Me.grdPayment.TableStyles(0).GridColumnStyles(1).MappingName = "Amount"
                Me.grdPayment.TableStyles(0).GridColumnStyles(2).MappingName = "PaymentMethodName"

                decTotalAmount = 0.0
                If dsRc.Tables(2).Rows.Count > 0 Then
                    For intIndex = 0 To dsRc.Tables(2).Rows.Count - 1
                        decTotalAmount = decTotalAmount + dsRc.Tables(2).Rows(intIndex).Item("Amount")
                    Next
                End If

                'mdecTotalPayment = Math.Round(decTotalAmount, gintDecimalPrecision)
                mdecTotalPayment = (decTotalAmount)
                Me.txtTotalPaymetMethods.Text = Format(decTotalAmount, "###,###,##0.00")

                Me.txtTotal.Text = Format(decTotalAmount, "###,###,##0.00")

                Me.tabDetail.Enabled = False
                'Me.tabListDetail.SelectedTab = Me.tabDetail
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK)
            End Try
        End Function

        Private Function mLoadRC()
            Dim objTreasuryRC As Treasury.clsRC
            Dim dsRc As DataSet
            Dim strCuenta As String
            Dim intBankId As Integer
            Dim intIndex As Integer
            Dim decSumValueToPay As Decimal = 0.0
            Dim decTotalAmount As Decimal

            Try
                If mListAccountNumber(False) = False Then
                    Exit Function
                End If

                objTreasuryRC = New Treasury.clsRC

                With objTreasuryRC
                    .UdlFileName = gstrBackOfficeUDLName
                    .ID = dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 5)
                    dsRc = .LoadRC()
                End With

                Me.txtIdentification.Text = dsRc.Tables(0).Rows(0).Item("Identificacion")
                Me.txtFirstName.Text = dsRc.Tables(0).Rows(0).Item("FirstName")
                Me.txtLastname.Text = dsRc.Tables(0).Rows(0).Item("LastName")

                If Not IsDBNull(dsRc.Tables(0).Rows(0).Item("Observation")) Then
                    Me.txtObservation.Text = dsRc.Tables(0).Rows(0).Item("Observation")
                Else
                    Me.txtObservation.Text = ""
                End If

                RemoveHandler dtmDate.ValueChanged, AddressOf dtmDate_ValueChanged
                Me.dtmDate.Value = dsRc.Tables(0).Rows(0).Item("IssueDate")
                AddHandler dtmDate.ValueChanged, AddressOf dtmDate_ValueChanged

                If Not IsDBNull(dsRc.Tables(0).Rows(0).Item("TRM")) Then
                    Me.txtTRM.Text = Format(CType(dsRc.Tables(0).Rows(0).Item("TRM"), Decimal), "###,###,###.00")
                Else
                    Me.txtTRM.Text = "0.00"
                End If

                Dim dv As New DataView(dsRc.Tables(0), "BankAccountTypeID = 3 Or BankAccountTypeID = 4", "", DataViewRowState.CurrentRows)

                If dv.Count > 0 Then
                    intBankId = dv.Item(0).Item("BankID")
                    strCuenta = dv.Item(0).Item("AccountNumber")
                    strCuenta = CType(intBankId, String) & "-" & strCuenta

                    'RemoveHandler cboCashAccountNumber.SelectedIndexChanged, AddressOf cboCashAccountNumber_SelectedIndexChanged
                    Me.cboCashAccountNumber.SelectedValue = strCuenta
                    'AddHandler cboCashAccountNumber.SelectedIndexChanged, AddressOf cboCashAccountNumber_SelectedIndexChanged
                End If

                Dim DV1 As New DataView(dsRc.Tables(0), "BankAccountTypeID <> 3 Or BankAccountTypeID = 4", "", DataViewRowState.CurrentRows)

                If DV1.Count > 0 Then
                    'Me.chkEnableCreditCard.Checked = True
                    intBankId = DV1.Item(0).Item("BankID")
                    strCuenta = DV1.Item(0).Item("AccountNumber")
                    strCuenta = CType(intBankId, String) & "-" & strCuenta

                    Me.cboTCAccountNumber.SelectedValue = strCuenta
                End If

                'Facturas Canceladas

                dtGridInvoice.DataSource = Nothing

                If Not IsNothing(dsRc.Tables(1)) Then
                    dtGridInvoice.DataSource = dsRc.Tables(1)
                    dtGridInvoice.TableStyles(0).MappingName = dsRc.Tables(1).TableName
                    dtGridInvoice.TableStyles(0).GridColumnStyles(0).MappingName = "InvoiceNumber"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(1).MappingName = "BalanceValue"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(2).MappingName = "ValorAplicado"
                    dtGridInvoice.TableStyles(0).GridColumnStyles(3).MappingName = "TRMINVOICE"
                    dtGridInvoice.AllowNavigation = True

                    For intIndex = 0 To dsRc.Tables(1).Rows.Count - 1
                        decSumValueToPay = decSumValueToPay + CType(dsRc.Tables(1).Rows(intIndex).Item("ValorAplicado"), Decimal)
                    Next
                    Me.txtTotalBills.Text = decSumValueToPay.ToString
                    mdecTotalBills = decSumValueToPay.ToString

                    Me.txtTotalBills.Text = Format(mdecTotalBills, "###,###,##0.00")
                End If

                'Conceptos Asociados
                decSumValueToPay = 0.0

                If Not IsNothing(dsRc.Tables(3)) Then
                    For intIndex = 0 To dsRc.Tables(3).Rows.Count - 1
                        decSumValueToPay = decSumValueToPay + CType(dsRc.Tables(3).Rows(intIndex).Item("ConceptAmount"), Decimal)
                    Next
                    Me.txtTotalConcepts.Text = decSumValueToPay.ToString
                    mdecTotalBills = decSumValueToPay.ToString

                    Me.txtTotalConcepts.Text = Format(mdecTotalBills, "###,###,##0.00")
                End If

                'Forma de pago
                Me.grdPayment.DataSource = dsRc.Tables(2)
                Me.grdPayment.TableStyles(0).MappingName = dsRc.Tables(2).TableName
                Me.grdPayment.TableStyles(0).GridColumnStyles(0).MappingName = "Detail"
                Me.grdPayment.TableStyles(0).GridColumnStyles(1).MappingName = "Amount"
                Me.grdPayment.TableStyles(0).GridColumnStyles(2).MappingName = "PaymentMethodName"

                decTotalAmount = 0.0
                If dsRc.Tables(2).Rows.Count > 0 Then
                    For intIndex = 0 To dsRc.Tables(2).Rows.Count - 1
                        decTotalAmount = decTotalAmount + dsRc.Tables(2).Rows(intIndex).Item("Amount")
                    Next
                End If

                'mdecTotalPayment = Math.Round(decTotalAmount, gintDecimalPrecision)
                mdecTotalPayment = (decTotalAmount)
                Me.txtTotalPaymetMethods.Text = Format(decTotalAmount, "###,###,##0.00")

                Me.txtTotal.Text = Format(decTotalAmount, "###,###,##0.00")

                Me.tabDetail.Enabled = False
                'Me.tabListDetail.SelectedTab = Me.tabDetail
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK)
            End Try
        End Function

        'Private Sub frmRC_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Function AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Function VerifyIfDateClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.InitialDate = Me.dtmDate.Value
                objTreasury.AccountNumber = Me.ReturnAccountNumber(Me.cboCashAccountNumber.Text)
                Return objTreasury.VerifyIFClosedByTime
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub dtmDate_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtmDate.ValueChanged
            If DateDiff(DateInterval.DayOfYear, Date.Today, Me.dtmDate.Value) < 0 Then
                Me.AccountNumber = ReturnAccountNumber(cboCashAccountNumber.SelectedValue)
                If Not VerifyIfClosed() Then
                    MsgBox("No se puede realizar el recibo de caja para el día" & "  " & Me.dtmDate.Text & "  " & ". ¡Ya existe cierre de caja o contable!", MsgBoxStyle.Exclamation)
                    SetNewDate()
                End If
            End If
            VerifyBillsDate()
        End Sub

        Private Function SetNewDate()
            RemoveHandler dtmDate.ValueChanged, AddressOf dtmDate_ValueChanged

            Me.dtmDate.Value = New DateTime(Year(Date.Today), Month(Date.Today), Microsoft.VisualBasic.DateAndTime.Day(Date.Today))
            Me.dtmDate.Refresh()

            If DateDiff(DateInterval.DayOfYear, Date.Today, Me.dtmDate.Value) < 0 Then
                SetNewDate()
            End If
            AddHandler dtmDate.ValueChanged, AddressOf dtmDate_ValueChanged
        End Function

        Private Sub dtmDate_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtmDate.TextChanged
            mdtTime = Me.dtmDate.Value
        End Sub

        Private Function VerifyBillsDate()
            If Not IsNothing(mdsInvoice) = True Then
                If mdsInvoice.Tables(0).Rows.Count > 0 Then
                    If MsgBox("¡Si cambia la fecha del recibo debe seleccionar de nuevo las facturas!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                        Call CreateInvoiceDataset()
                        Call mCreateDataSetBalance()
                        Call ListBillsToPay()

                        AddBill()
                    End If
                End If
            End If
        End Function

        Private Function AddTxParameterDec(ByVal Name As String, ByVal Type As System.Data.SqlDbType, ByVal size As Integer, ByVal Direction As Data.ParameterDirection,
                  ByVal Pres As Byte, ByVal Scale As Byte)

            Dim oParam As New SqlClient.SqlParameter(Name, Type, size)
            oParam.Precision = Pres
            oParam.Scale = Scale
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub cboListCoins_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboListCoins.SelectedIndexChanged
            Call mListAccountNumber(True)

            Call mValidateInvoiceAndConcepts()
        End Sub

        Private Sub mValidateInvoiceAndConcepts()
            Dim blnSi As Boolean

            If mstrCoinIataCodeRC <> Me.cboListCoins.SelectedValue Then

                If (mdsInvoicewithBalance IsNot Nothing) Then
                    If mdsInvoicewithBalance.Tables(0).Rows.Count > 0 Then
                        If MessageBox.Show("Al Realizar el cambio de moneda, se perderan las facturas selecionadas, Esta Seguro?", "Recibos de Caja", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                            blnSi = True
                        Else
                            Me.cboListCoins.SelectedValue = mstrCoinIataCodeRC
                        End If
                    End If
                End If

                If IsNumeric(Me.txtTotalConcepts.Text) Then
                    If CDec(Me.txtTotalConcepts.Text) > 0 Then
                        If MessageBox.Show("Al Realizar el cambio de moneda, se perderan los conceptos selecionadao, Esta Seguro?", "Recibos de Caja", MessageBoxButtons.YesNo, MessageBoxIcon.Information) = DialogResult.Yes Then
                            blnSi = True
                        Else
                            Me.cboListCoins.SelectedValue = mstrCoinIataCodeRC
                        End If
                    End If
                End If

                If blnSi = True Then
                    mdsPaymentDetail = Nothing
                    mdsConcepts = Nothing
                    mdsPaymentDetail = Nothing
                    mdsAccountMovement = Nothing
                    mdsInvoicewithBalance = Nothing

                    Call CreatePaymentMethods()
                    Call CreateConceptDataset()
                    Call CreateInvoiceDataset()

                    mstrCoinIataCodeRC = cboListCoins.SelectedValue
                    Me.txtTotalBills.Text = "0.00"
                    Me.txtTotalConcepts.Text = "0.00"
                    Me.txtTotalPaymetMethods.Text = "0.00"
                    Me.txtTotal.Text = "0.00"
                    Me.txtValueToPay.Text = "0.00"
                    Me.txtTotalPaymetMethods.Text = "0.00"

                    mdecTotalBills = 0
                    mdecTotalConcepts = 0
                    mdecRemainningPayment = 0
                    mdecTotalBilling = 0
                    mdecValueToPay = 0
                    mdecTotalPayment = 0

                    Me.dtGridInvoice.DataSource = Nothing
                    Me.grdPayment.DataSource = Nothing
                End If
            End If
        End Sub

        Private Sub cmdPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrint.Click
            'If Not IsNothing(dgrGrid.CurrentCell) Then
            'Call PrintReport(dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 1), dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 1))
            'End If

            Dim enResult As Windows.Forms.DialogResult
            Dim ofrmPrintRC As FrmPrintRCRange
            Dim RCId As Integer
            Dim RCNumber As String
            Dim dr() As DataRow
            Dim DocId As Integer
            Dim decMonto As Decimal
            Dim strIataCoin As String
            Dim dsRC As DataSet
            Dim ImpOrg As Boolean

            ImpOrg = Me.chkOriginal.CheckState
            If dgrGrid.VisibleRowCount > 0 Then
                enResult = MessageBox.Show("Desea imprimir un rango de recibos?" & vbNewLine & "En caso contrario se imprimirá el recibo actual", "Impresión recibos", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If enResult = DialogResult.Yes Then 'Rango de Datos
                    ofrmPrintRC = New FrmPrintRCRange
                    ofrmPrintRC.ShowDialog()

                    If ofrmPrintRC.Ok Then
                        PrintReport(ofrmPrintRC.InitialNumber, ofrmPrintRC.EndNumber, ImpOrg)
                        'PrintInvoice(ofrmPrintInvoice.InitialNumber, ofrmPrintInvoice.EndNumber, _
                        'ofrmPrintInvoice.Report, ofrmPrintInvoice.cboInvoiceFormat.SelectedValue, ofrmPrintInvoice.strSp)
                    End If
                Else 'Recibo Especifico
                    If Not IsNothing(dgrGrid.CurrentCell) Then
                        RCNumber = dgrGrid.Item(dgrGrid.CurrentCell.RowNumber, 1)
                        ofrmPrintRC = New FrmPrintRCRange

                        With ofrmPrintRC
                            .InitialNumber = RCNumber
                            .txtFromNumber.ReadOnly = True
                            .EndNumber = RCNumber
                            .txttoNumber.ReadOnly = True
                        End With

                        ofrmPrintRC.Refresh()
                        ofrmPrintRC.ShowDialog()

                        If ofrmPrintRC.Ok Then
                            Dim Report = ofrmPrintRC.Report
                            PrintReport(RCNumber, RCNumber, ImpOrg, Report)
                        End If
                    Else
                        MessageBox.Show("No se encontro el recibo seleccionado", "Impresion de recibos", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    End If
                End If
            End If
        End Sub

        Private Sub cboPaymentMethodS_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboPaymentMethodS.SelectedIndexChanged
            If mintThirdPartyID > 0 Then
                Select Case cboPaymentMethodS.SelectedIndex
                    Case 1  'Credit Card
                        Me.lblCards.Enabled = True
                        Me.lblCards.Text = "Tarjeta de Crédito(4 últimos digitos):"
                        Call ListCustomerCreditCards()
                        Me.txtVoucher.Enabled = True
                        Me.txtVoucher.Text = ""
                        Me.txtCardNumber.Text = ""
                        Me.txtCardNumber.Enabled = True
                        Me.cboCreditCardClass.Enabled = True

                        lblVoucher.Visible = True
                        lblVoucher.Text = "Voucher"

                    Case 2  'Cash
                        Me.lblCards.Visible = False
                        Me.txtVoucher.Enabled = False
                        Me.txtCardNumber.Enabled = False
                        lblVoucher.Visible = False
                        Me.cboCreditCardClass.Enabled = False
                        Me.txtVoucher.Text = ""
                        Me.txtCardNumber.Text = ""

                    Case 3  'Check
                        Me.lblCards.Visible = True
                        Me.lblCards.Text = "Número de Cheque:"
                        Me.txtVoucher.Enabled = True
                        Me.txtVoucher.Text = ""
                        lblVoucher.Visible = True
                        lblVoucher.Text = "Código:"
                        Me.txtCardNumber.Enabled = True
                        Me.txtCardNumber.Text = ""
                        Me.cboCreditCardClass.Enabled = False

                    Case Else
                        Me.lblCards.Visible = False
                        Me.txtVoucher.Enabled = False
                        lblVoucher.Visible = False
                        Me.lblCards.Visible = False
                        Me.txtCardNumber.Enabled = False
                        Me.cboCreditCardClass.Enabled = False
                End Select
            End If
        End Sub

        Private Sub chkBox_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles chkBox.CheckedChanged

            If Me.chkBox.Checked = False Then
                Me.cboTCAccountNumber.Enabled = False
                Me.cboCashAccountNumber.Enabled = True
            Else
                Me.cboTCAccountNumber.Enabled = True
                Me.cboCashAccountNumber.Enabled = False
            End If
        End Sub





        ' Function PrintDocument (SOBRECARGA)
        ' Obj: Enviar a cola de impresion el reporte bajo un papel definido  
        ' report: Reporte a imprimir
        ' Paper: nombre papel a imprimir predefinido en la impresora
        Private Function PrintDocument(ByVal report As ReportDocument, ByVal Paper As Object)
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            NamePaper = PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName

            Dim Print As New PrintToPrint
            'Print.End_.Value = report.FormatEngine.GetLastPageNumber(New CrystalDecisions.Shared.ReportPageRequestContext) - 1
            Print.End_.Value = 1
            Print.ShowDialog()

            If Print.Ok Then
                If NamePaper = Print.PaperDefault Then
                    report.PrintOptions.PrinterName = Print.PrintDefault
                    report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                Else
                    If MsgBox("No existe el papel definido para impresión, o este no esta como defecto " &
                        Chr(13) & "Puede que la impresion no coincida con el formato, Realmente desea imprimir al factura?", MsgBoxStyle.YesNo, "Papel No definido") = MsgBoxResult.Yes Then
                        report.PrintOptions.PrinterName = Print.PrintDefault
                        report.PrintToPrinter(Print.copias.Value, Print.Coll.Checked, Print.Init.Value, Print.End_.Value)
                    End If
                End If
            End If
        End Function

        ' Function GetPrint
        ' Obj: Obtener la impresora predeterminada en el SO 
        Private Function GetPrint() As String
            Dim pd As New PrintDocument
            Return pd.PrinterSettings.PrinterName
        End Function

        Private Sub dgrGrid_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgrGrid.DoubleClick
            If Not IsNothing(Me.dgrGrid.CurrentCell) Then
                EditItem()
            End If
        End Sub

        Private Function mClearRC()
            Dim objTreasuryRC As Treasury.clsRC
            Dim dsRc As DataSet
            Dim strCuenta As String
            Dim intBankId As Integer
            Dim intIndex As Integer
            Dim decSumValueToPay As Decimal = 0.0
            Dim decTotalAmount As Decimal

            Try
                Me.txtIdentification.Text = ""
                Me.txtFirstName.Text = ""
                Me.txtLastname.Text = ""
                Me.txtObservation.Text = ""
                Me.txtTRM.Text = "0.00"
                dtGridInvoice.DataSource = Nothing
                decSumValueToPay = 0.0
                Me.grdPayment.DataSource = Nothing
                decTotalAmount = 0.0
                mdecTotalPayment = (decTotalAmount)
                Me.txtTotalPaymetMethods.Text = ""
                Me.txtTotal.Text = ""
                Me.tabDetail.Enabled = False
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK)
            End Try
        End Function

        Private Sub dgrGrid_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgrGrid.Click
            mClearRC()
        End Sub
        Private Sub txtTRM_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTRM.Enter
            If txtTRM.Text.Trim().Equals("0") Or txtTRM.Text.Trim().Equals(".00") Or txtTRM.Text.Trim().Equals("0.00") Then
                txtTRM.Text = ""
            End If
        End Sub

        Private Sub txtTRM_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTRM.LostFocus
            If txtTRM.Text.Trim().Equals("") Then
                txtTRM.Text = "0.00"
            Else
                txtTRM.Text = Format(CDec(txtTRM.Text), "###,###,###.00") 'Modificacion rfa
            End If
        End Sub

        Private Sub txtValueToPay_Enter(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValueToPay.Enter
            If txtValueToPay.Text.Trim().Equals("0") Or txtValueToPay.Text.Trim().Equals(".00") Or txtValueToPay.Text.Trim().Equals("0.00") Then
                txtValueToPay.Text = ""
            End If
        End Sub

        Private Sub txtValueToPay_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValueToPay.LostFocus
            If txtValueToPay.Text.Trim().Equals("") Then
                txtValueToPay.Text = "0.00"
            Else
                txtValueToPay.Text = Format(CDec(txtValueToPay.Text), "###,###,###.00") 'Modificacion rfa
            End If
        End Sub

        Private Sub btnExportar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExportar.Click
            Dim _enableOnlyPdf As Boolean = True
            Try
                If (_enableOnlyPdf) Then
                    Dim rptSource As CrystalDecisions.CrystalReports.Engine.ReportDocument
                    rptSource = PrintViewer.ReportSource
                    rptSource.ExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat
                    PrintViewer.ReportSource = rptSource
                    Dim savePdfDialog As New SaveFileDialog
                    savePdfDialog.Filter = "Formato Pdf|*.pdf"
                    If (savePdfDialog.ShowDialog() = DialogResult.OK) And (savePdfDialog.FileName.Trim().Length <> 0) Then
                        Dim fileName As String = savePdfDialog.FileName
                        If (fileName.IndexOf("pdf") = -1) Then
                            fileName = fileName & ".pdf"
                        End If

                        rptSource.ExportToDisk(ExportFormatType.PortableDocFormat, fileName)
                        MessageBox.Show("Exportacion Completa", "Reportes", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If
                Else
                    Me.PrintViewer.ExportReport()
                End If
            Catch ex As Exception
                MessageBox.Show("Imposible Exportar Reporte", "Tesorería", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

        Private Sub dgrGrid_Navigate(sender As System.Object, ne As System.Windows.Forms.NavigateEventArgs) Handles dgrGrid.Navigate

        End Sub

        Private Sub UscIntegraBoton1_Click(sender As Object, e As EventArgs) Handles UscIntegraBoton1.Click
            Dim PaperDefault As New PrintDocument
            Dim NamePaper As String
            Me.PrintDocument(Me.PrintViewer.ReportSource, PaperDefault.PrinterSettings.DefaultPageSettings.PaperSize.PaperName)
        End Sub

        Private Sub PrintViewer_Load(sender As Object, e As EventArgs) Handles PrintViewer.Load

        End Sub
    End Class
End Namespace

