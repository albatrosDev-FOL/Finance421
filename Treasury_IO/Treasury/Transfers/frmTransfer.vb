Imports DB_Component_V2
Imports BackOffice.Backoffice
Imports TreasuryAccounts
Imports System.Windows.Forms
Imports System.IO

Namespace Treasury_IO
    Public Class frmTransfer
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
        Friend WithEvents dtgridList As System.Windows.Forms.DataGrid
        Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
        Friend WithEvents lblRCDate As IntegraMenuUserC.uscLabel
        Friend WithEvents dtmDate As System.Windows.Forms.DateTimePicker
        Friend WithEvents lblTRM As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTRM As System.Windows.Forms.TextBox
        Friend WithEvents Label2 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtObservation As System.Windows.Forms.TextBox
        Friend WithEvents Label1 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtDocumentNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblBAlanceOfDestination As IntegraMenuUserC.uscLabel
        Friend WithEvents lblBalanceOfSource As IntegraMenuUserC.uscLabel
        Friend WithEvents txtDestinyBalance As System.Windows.Forms.TextBox
        Friend WithEvents txtSourceBalance As System.Windows.Forms.TextBox
        Friend WithEvents lblValue As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValue As System.Windows.Forms.TextBox
        Friend WithEvents lblDestinationAccount As IntegraMenuUserC.uscLabel
        Friend WithEvents lblSourceAccount As IntegraMenuUserC.uscLabel
        Friend WithEvents cboDestinationAccount As System.Windows.Forms.ComboBox
        Friend WithEvents cboSourceAccount As System.Windows.Forms.ComboBox
        Friend WithEvents gbPayments As System.Windows.Forms.GroupBox
        Friend WithEvents lblCards As IntegraMenuUserC.uscLabel
        Friend WithEvents btnDelete As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents txtCheckNumber As System.Windows.Forms.TextBox
        Friend WithEvents lblVoucher As IntegraMenuUserC.uscLabel
        Friend WithEvents txtVoucher As System.Windows.Forms.TextBox
        Friend WithEvents cmdAddPayment As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents Label3 As IntegraMenuUserC.uscLabel
        Friend WithEvents txtValueToPay As System.Windows.Forms.TextBox
        Friend WithEvents lblPayment As IntegraMenuUserC.uscLabel
        Friend WithEvents cboPaymentMethodS As System.Windows.Forms.ComboBox
        Friend WithEvents lblTotalPaymentAmount As IntegraMenuUserC.uscLabel
        Friend WithEvents txtTotalPaymetMethods As System.Windows.Forms.TextBox
        Friend WithEvents grdPayment As System.Windows.Forms.DataGrid
        Friend WithEvents DataGridTableStyle1 As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn1 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn2 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn3 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn4 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn5 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn6 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn7 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn8 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn9 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn10 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTableStyle2General As System.Windows.Forms.DataGridTableStyle
        Friend WithEvents DataGridTextBoxColumn11 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn12 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn13 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn14 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents DataGridTextBoxColumn15 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents tabListDetail As System.Windows.Forms.TabControl
        Friend WithEvents tabList As System.Windows.Forms.TabPage
        Friend WithEvents tabDetail As System.Windows.Forms.TabPage
        Friend WithEvents btnAnullateRC As IntegraMenuUserC.uscIntegraBoton
        Friend WithEvents DataGridTextBoxColumn16 As System.Windows.Forms.DataGridTextBoxColumn
        Friend WithEvents cmdPrint As IntegraMenuUserC.uscIntegraBoton
        <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTransfer))
            Me.tabListDetail = New System.Windows.Forms.TabControl()
            Me.tabList = New System.Windows.Forms.TabPage()
            Me.cmdPrint = New IntegraMenuUserC.uscIntegraBoton()
            Me.btnAnullateRC = New IntegraMenuUserC.uscIntegraBoton()
            Me.dtgridList = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle2General = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn11 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn12 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn13 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn14 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn15 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn16 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.tabDetail = New System.Windows.Forms.TabPage()
            Me.gbPayments = New System.Windows.Forms.GroupBox()
            Me.grdPayment = New System.Windows.Forms.DataGrid()
            Me.DataGridTableStyle1 = New System.Windows.Forms.DataGridTableStyle()
            Me.DataGridTextBoxColumn1 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn2 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn3 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn4 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn5 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn6 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn7 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn8 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn9 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.DataGridTextBoxColumn10 = New System.Windows.Forms.DataGridTextBoxColumn()
            Me.lblCards = New IntegraMenuUserC.uscLabel()
            Me.btnDelete = New IntegraMenuUserC.uscIntegraBoton()
            Me.txtCheckNumber = New System.Windows.Forms.TextBox()
            Me.lblVoucher = New IntegraMenuUserC.uscLabel()
            Me.txtVoucher = New System.Windows.Forms.TextBox()
            Me.cmdAddPayment = New IntegraMenuUserC.uscIntegraBoton()
            Me.Label3 = New IntegraMenuUserC.uscLabel()
            Me.txtValueToPay = New System.Windows.Forms.TextBox()
            Me.lblPayment = New IntegraMenuUserC.uscLabel()
            Me.cboPaymentMethodS = New System.Windows.Forms.ComboBox()
            Me.txtTotalPaymetMethods = New System.Windows.Forms.TextBox()
            Me.lblTotalPaymentAmount = New IntegraMenuUserC.uscLabel()
            Me.GroupBox1 = New System.Windows.Forms.GroupBox()
            Me.lblTRM = New IntegraMenuUserC.uscLabel()
            Me.txtTRM = New System.Windows.Forms.TextBox()
            Me.Label2 = New IntegraMenuUserC.uscLabel()
            Me.txtObservation = New System.Windows.Forms.TextBox()
            Me.Label1 = New IntegraMenuUserC.uscLabel()
            Me.txtDocumentNumber = New System.Windows.Forms.TextBox()
            Me.lblBAlanceOfDestination = New IntegraMenuUserC.uscLabel()
            Me.lblBalanceOfSource = New IntegraMenuUserC.uscLabel()
            Me.txtDestinyBalance = New System.Windows.Forms.TextBox()
            Me.txtSourceBalance = New System.Windows.Forms.TextBox()
            Me.lblValue = New IntegraMenuUserC.uscLabel()
            Me.txtValue = New System.Windows.Forms.TextBox()
            Me.lblDestinationAccount = New IntegraMenuUserC.uscLabel()
            Me.lblSourceAccount = New IntegraMenuUserC.uscLabel()
            Me.cboDestinationAccount = New System.Windows.Forms.ComboBox()
            Me.cboSourceAccount = New System.Windows.Forms.ComboBox()
            Me.dtmDate = New System.Windows.Forms.DateTimePicker()
            Me.lblRCDate = New IntegraMenuUserC.uscLabel()
            Me.tabListDetail.SuspendLayout()
            Me.tabList.SuspendLayout()
            CType(Me.dtgridList, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.tabDetail.SuspendLayout()
            Me.gbPayments.SuspendLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox1.SuspendLayout()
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
            'tabListDetail
            '
            Me.tabListDetail.Controls.Add(Me.tabList)
            Me.tabListDetail.Controls.Add(Me.tabDetail)
            Me.tabListDetail.Dock = System.Windows.Forms.DockStyle.Fill
            Me.tabListDetail.Location = New System.Drawing.Point(0, 56)
            Me.tabListDetail.Name = "tabListDetail"
            Me.tabListDetail.SelectedIndex = 0
            Me.tabListDetail.Size = New System.Drawing.Size(816, 697)
            Me.tabListDetail.TabIndex = 0
            '
            'tabList
            '
            Me.tabList.Controls.Add(Me.cmdPrint)
            Me.tabList.Controls.Add(Me.btnAnullateRC)
            Me.tabList.Controls.Add(Me.dtgridList)
            Me.tabList.Location = New System.Drawing.Point(4, 22)
            Me.tabList.Name = "tabList"
            Me.tabList.Size = New System.Drawing.Size(808, 671)
            Me.tabList.TabIndex = 0
            Me.tabList.Text = "Lista"
            '
            'cmdPrint
            '
            Me.cmdPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.cmdPrint.Image = CType(resources.GetObject("cmdPrint.Image"), System.Drawing.Image)
            Me.cmdPrint.Location = New System.Drawing.Point(771, 629)
            Me.cmdPrint.Name = "cmdPrint"
            Me.cmdPrint.Size = New System.Drawing.Size(34, 31)
            Me.cmdPrint.TabIndex = 4
            '
            'btnAnullateRC
            '
            Me.btnAnullateRC.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.btnAnullateRC.Location = New System.Drawing.Point(669, 629)
            Me.btnAnullateRC.Name = "btnAnullateRC"
            Me.btnAnullateRC.Size = New System.Drawing.Size(96, 31)
            Me.btnAnullateRC.TabIndex = 3
            Me.btnAnullateRC.Text = "Anular"
            '
            'dtgridList
            '
            Me.dtgridList.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.dtgridList.DataMember = ""
            Me.dtgridList.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.dtgridList.Location = New System.Drawing.Point(3, 3)
            Me.dtgridList.Name = "dtgridList"
            Me.dtgridList.Size = New System.Drawing.Size(802, 620)
            Me.dtgridList.TabIndex = 0
            Me.dtgridList.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle2General})
            '
            'DataGridTableStyle2General
            '
            Me.DataGridTableStyle2General.DataGrid = Me.dtgridList
            Me.DataGridTableStyle2General.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn11, Me.DataGridTextBoxColumn12, Me.DataGridTextBoxColumn13, Me.DataGridTextBoxColumn14, Me.DataGridTextBoxColumn15, Me.DataGridTextBoxColumn16})
            Me.DataGridTableStyle2General.HeaderForeColor = System.Drawing.SystemColors.ControlText
            '
            'DataGridTextBoxColumn11
            '
            Me.DataGridTextBoxColumn11.Format = ""
            Me.DataGridTextBoxColumn11.FormatInfo = Nothing
            Me.DataGridTextBoxColumn11.HeaderText = "Registro"
            Me.DataGridTextBoxColumn11.ReadOnly = True
            Me.DataGridTextBoxColumn11.Width = 75
            '
            'DataGridTextBoxColumn12
            '
            Me.DataGridTextBoxColumn12.Format = ""
            Me.DataGridTextBoxColumn12.FormatInfo = Nothing
            Me.DataGridTextBoxColumn12.HeaderText = "No.Transferencia"
            Me.DataGridTextBoxColumn12.ReadOnly = True
            Me.DataGridTextBoxColumn12.Width = 120
            '
            'DataGridTextBoxColumn13
            '
            Me.DataGridTextBoxColumn13.Format = ""
            Me.DataGridTextBoxColumn13.FormatInfo = Nothing
            Me.DataGridTextBoxColumn13.HeaderText = "Fecha"
            Me.DataGridTextBoxColumn13.ReadOnly = True
            Me.DataGridTextBoxColumn13.Width = 120
            '
            'DataGridTextBoxColumn14
            '
            Me.DataGridTextBoxColumn14.Alignment = System.Windows.Forms.HorizontalAlignment.Right
            Me.DataGridTextBoxColumn14.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn14.FormatInfo = Nothing
            Me.DataGridTextBoxColumn14.HeaderText = "Valor"
            Me.DataGridTextBoxColumn14.ReadOnly = True
            Me.DataGridTextBoxColumn14.Width = 110
            '
            'DataGridTextBoxColumn15
            '
            Me.DataGridTextBoxColumn15.Format = ""
            Me.DataGridTextBoxColumn15.FormatInfo = Nothing
            Me.DataGridTextBoxColumn15.HeaderText = "Observaciones"
            Me.DataGridTextBoxColumn15.ReadOnly = True
            Me.DataGridTextBoxColumn15.Width = 140
            '
            'DataGridTextBoxColumn16
            '
            Me.DataGridTextBoxColumn16.Format = ""
            Me.DataGridTextBoxColumn16.FormatInfo = Nothing
            Me.DataGridTextBoxColumn16.HeaderText = "Estado"
            Me.DataGridTextBoxColumn16.Width = 80
            '
            'tabDetail
            '
            Me.tabDetail.Controls.Add(Me.gbPayments)
            Me.tabDetail.Controls.Add(Me.GroupBox1)
            Me.tabDetail.Location = New System.Drawing.Point(4, 22)
            Me.tabDetail.Name = "tabDetail"
            Me.tabDetail.Size = New System.Drawing.Size(808, 671)
            Me.tabDetail.TabIndex = 1
            Me.tabDetail.Text = "Detalle"
            '
            'gbPayments
            '
            Me.gbPayments.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.gbPayments.Controls.Add(Me.grdPayment)
            Me.gbPayments.Controls.Add(Me.lblCards)
            Me.gbPayments.Controls.Add(Me.btnDelete)
            Me.gbPayments.Controls.Add(Me.txtCheckNumber)
            Me.gbPayments.Controls.Add(Me.lblVoucher)
            Me.gbPayments.Controls.Add(Me.txtVoucher)
            Me.gbPayments.Controls.Add(Me.cmdAddPayment)
            Me.gbPayments.Controls.Add(Me.Label3)
            Me.gbPayments.Controls.Add(Me.txtValueToPay)
            Me.gbPayments.Controls.Add(Me.lblPayment)
            Me.gbPayments.Controls.Add(Me.cboPaymentMethodS)
            Me.gbPayments.Controls.Add(Me.txtTotalPaymetMethods)
            Me.gbPayments.Controls.Add(Me.lblTotalPaymentAmount)
            Me.gbPayments.Location = New System.Drawing.Point(4, 160)
            Me.gbPayments.Name = "gbPayments"
            Me.gbPayments.Size = New System.Drawing.Size(801, 193)
            Me.gbPayments.TabIndex = 10002
            Me.gbPayments.TabStop = False
            '
            'grdPayment
            '
            Me.grdPayment.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.grdPayment.DataMember = ""
            Me.grdPayment.HeaderForeColor = System.Drawing.SystemColors.ControlText
            Me.grdPayment.Location = New System.Drawing.Point(304, 15)
            Me.grdPayment.Name = "grdPayment"
            Me.grdPayment.ReadOnly = True
            Me.grdPayment.Size = New System.Drawing.Size(489, 146)
            Me.grdPayment.TabIndex = 10005
            Me.grdPayment.TableStyles.AddRange(New System.Windows.Forms.DataGridTableStyle() {Me.DataGridTableStyle1})
            Me.grdPayment.TabStop = False
            '
            'DataGridTableStyle1
            '
            Me.DataGridTableStyle1.DataGrid = Me.grdPayment
            Me.DataGridTableStyle1.GridColumnStyles.AddRange(New System.Windows.Forms.DataGridColumnStyle() {Me.DataGridTextBoxColumn1, Me.DataGridTextBoxColumn2, Me.DataGridTextBoxColumn3, Me.DataGridTextBoxColumn4, Me.DataGridTextBoxColumn5, Me.DataGridTextBoxColumn6, Me.DataGridTextBoxColumn7, Me.DataGridTextBoxColumn8, Me.DataGridTextBoxColumn9, Me.DataGridTextBoxColumn10})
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
            Me.DataGridTextBoxColumn2.Width = 0
            '
            'DataGridTextBoxColumn3
            '
            Me.DataGridTextBoxColumn3.Format = ""
            Me.DataGridTextBoxColumn3.FormatInfo = Nothing
            Me.DataGridTextBoxColumn3.Width = 0
            '
            'DataGridTextBoxColumn4
            '
            Me.DataGridTextBoxColumn4.Format = ""
            Me.DataGridTextBoxColumn4.FormatInfo = Nothing
            Me.DataGridTextBoxColumn4.HeaderText = "AgencyBranchId"
            Me.DataGridTextBoxColumn4.Width = 0
            '
            'DataGridTextBoxColumn5
            '
            Me.DataGridTextBoxColumn5.Format = ""
            Me.DataGridTextBoxColumn5.FormatInfo = Nothing
            Me.DataGridTextBoxColumn5.HeaderText = "Detail"
            Me.DataGridTextBoxColumn5.Width = 0
            '
            'DataGridTextBoxColumn6
            '
            Me.DataGridTextBoxColumn6.Format = "###,###,###.00"
            Me.DataGridTextBoxColumn6.FormatInfo = Nothing
            Me.DataGridTextBoxColumn6.HeaderText = "Valor"
            Me.DataGridTextBoxColumn6.Width = 75
            '
            'DataGridTextBoxColumn7
            '
            Me.DataGridTextBoxColumn7.Format = ""
            Me.DataGridTextBoxColumn7.FormatInfo = Nothing
            Me.DataGridTextBoxColumn7.HeaderText = "CustomerCardsId"
            Me.DataGridTextBoxColumn7.Width = 0
            '
            'DataGridTextBoxColumn8
            '
            Me.DataGridTextBoxColumn8.Format = ""
            Me.DataGridTextBoxColumn8.FormatInfo = Nothing
            Me.DataGridTextBoxColumn8.HeaderText = "Code"
            Me.DataGridTextBoxColumn8.Width = 0
            '
            'DataGridTextBoxColumn9
            '
            Me.DataGridTextBoxColumn9.Format = ""
            Me.DataGridTextBoxColumn9.FormatInfo = Nothing
            Me.DataGridTextBoxColumn9.HeaderText = "Tipo de Pago"
            Me.DataGridTextBoxColumn9.Width = 75
            '
            'DataGridTextBoxColumn10
            '
            Me.DataGridTextBoxColumn10.Format = ""
            Me.DataGridTextBoxColumn10.FormatInfo = Nothing
            Me.DataGridTextBoxColumn10.HeaderText = "Documento"
            Me.DataGridTextBoxColumn10.Width = 75
            '
            'lblCards
            '
            Me.lblCards.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblCards.AutoSize = True
            Me.lblCards.Location = New System.Drawing.Point(9, 58)
            Me.lblCards.Name = "lblCards"
            Me.lblCards.Size = New System.Drawing.Size(44, 13)
            Me.lblCards.TabIndex = 1000014
            Me.lblCards.Text = "Cheque"
            '
            'btnDelete
            '
            Me.btnDelete.Location = New System.Drawing.Point(220, 136)
            Me.btnDelete.Name = "btnDelete"
            Me.btnDelete.Size = New System.Drawing.Size(75, 21)
            Me.btnDelete.TabIndex = 12
            Me.btnDelete.Text = "Quitar"
            '
            'txtCheckNumber
            '
            Me.txtCheckNumber.Location = New System.Drawing.Point(8, 74)
            Me.txtCheckNumber.MaxLength = 20
            Me.txtCheckNumber.Name = "txtCheckNumber"
            Me.txtCheckNumber.Size = New System.Drawing.Size(176, 20)
            Me.txtCheckNumber.TabIndex = 9
            '
            'lblVoucher
            '
            Me.lblVoucher.AutoSize = True
            Me.lblVoucher.Location = New System.Drawing.Point(193, 58)
            Me.lblVoucher.Name = "lblVoucher"
            Me.lblVoucher.Size = New System.Drawing.Size(47, 13)
            Me.lblVoucher.TabIndex = 6666666
            Me.lblVoucher.Text = "Voucher"
            '
            'txtVoucher
            '
            Me.txtVoucher.Location = New System.Drawing.Point(194, 74)
            Me.txtVoucher.Name = "txtVoucher"
            Me.txtVoucher.Size = New System.Drawing.Size(101, 20)
            Me.txtVoucher.TabIndex = 10
            '
            'cmdAddPayment
            '
            Me.cmdAddPayment.Location = New System.Drawing.Point(220, 109)
            Me.cmdAddPayment.Name = "cmdAddPayment"
            Me.cmdAddPayment.Size = New System.Drawing.Size(75, 21)
            Me.cmdAddPayment.TabIndex = 11
            Me.cmdAddPayment.Text = "Agregar "
            '
            'Label3
            '
            Me.Label3.AutoSize = True
            Me.Label3.Location = New System.Drawing.Point(191, 13)
            Me.Label3.Name = "Label3"
            Me.Label3.Size = New System.Drawing.Size(31, 13)
            Me.Label3.TabIndex = 8888888
            Me.Label3.Text = "Valor"
            '
            'txtValueToPay
            '
            Me.txtValueToPay.Location = New System.Drawing.Point(194, 33)
            Me.txtValueToPay.Name = "txtValueToPay"
            Me.txtValueToPay.Size = New System.Drawing.Size(100, 20)
            Me.txtValueToPay.TabIndex = 8
            Me.txtValueToPay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblPayment
            '
            Me.lblPayment.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.lblPayment.AutoSize = True
            Me.lblPayment.Location = New System.Drawing.Point(9, 13)
            Me.lblPayment.Name = "lblPayment"
            Me.lblPayment.Size = New System.Drawing.Size(79, 13)
            Me.lblPayment.TabIndex = 99999999
            Me.lblPayment.Text = "Forma de Pago"
            '
            'cboPaymentMethodS
            '
            Me.cboPaymentMethodS.Anchor = System.Windows.Forms.AnchorStyles.Left
            Me.cboPaymentMethodS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboPaymentMethodS.Location = New System.Drawing.Point(9, 33)
            Me.cboPaymentMethodS.Name = "cboPaymentMethodS"
            Me.cboPaymentMethodS.Size = New System.Drawing.Size(178, 21)
            Me.cboPaymentMethodS.TabIndex = 7
            '
            'txtTotalPaymetMethods
            '
            Me.txtTotalPaymetMethods.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtTotalPaymetMethods.Enabled = False
            Me.txtTotalPaymetMethods.Location = New System.Drawing.Point(673, 163)
            Me.txtTotalPaymetMethods.Name = "txtTotalPaymetMethods"
            Me.txtTotalPaymetMethods.Size = New System.Drawing.Size(120, 20)
            Me.txtTotalPaymetMethods.TabIndex = 10007
            Me.txtTotalPaymetMethods.TabStop = False
            Me.txtTotalPaymetMethods.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblTotalPaymentAmount
            '
            Me.lblTotalPaymentAmount.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblTotalPaymentAmount.AutoSize = True
            Me.lblTotalPaymentAmount.Location = New System.Drawing.Point(633, 167)
            Me.lblTotalPaymentAmount.Name = "lblTotalPaymentAmount"
            Me.lblTotalPaymentAmount.Size = New System.Drawing.Size(34, 13)
            Me.lblTotalPaymentAmount.TabIndex = 33333337
            Me.lblTotalPaymentAmount.Text = "Total:"
            '
            'GroupBox1
            '
            Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox1.Controls.Add(Me.lblTRM)
            Me.GroupBox1.Controls.Add(Me.txtTRM)
            Me.GroupBox1.Controls.Add(Me.Label2)
            Me.GroupBox1.Controls.Add(Me.txtObservation)
            Me.GroupBox1.Controls.Add(Me.Label1)
            Me.GroupBox1.Controls.Add(Me.txtDocumentNumber)
            Me.GroupBox1.Controls.Add(Me.lblBAlanceOfDestination)
            Me.GroupBox1.Controls.Add(Me.lblBalanceOfSource)
            Me.GroupBox1.Controls.Add(Me.txtDestinyBalance)
            Me.GroupBox1.Controls.Add(Me.txtSourceBalance)
            Me.GroupBox1.Controls.Add(Me.lblValue)
            Me.GroupBox1.Controls.Add(Me.txtValue)
            Me.GroupBox1.Controls.Add(Me.lblDestinationAccount)
            Me.GroupBox1.Controls.Add(Me.lblSourceAccount)
            Me.GroupBox1.Controls.Add(Me.cboDestinationAccount)
            Me.GroupBox1.Controls.Add(Me.cboSourceAccount)
            Me.GroupBox1.Controls.Add(Me.dtmDate)
            Me.GroupBox1.Controls.Add(Me.lblRCDate)
            Me.GroupBox1.Location = New System.Drawing.Point(4, 2)
            Me.GroupBox1.Name = "GroupBox1"
            Me.GroupBox1.Size = New System.Drawing.Size(801, 156)
            Me.GroupBox1.TabIndex = 10001
            Me.GroupBox1.TabStop = False
            '
            'lblTRM
            '
            Me.lblTRM.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblTRM.AutoSize = True
            Me.lblTRM.Location = New System.Drawing.Point(408, 95)
            Me.lblTRM.Name = "lblTRM"
            Me.lblTRM.Size = New System.Drawing.Size(34, 13)
            Me.lblTRM.TabIndex = 100002
            Me.lblTRM.Text = "TRM:"
            '
            'txtTRM
            '
            Me.txtTRM.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtTRM.Location = New System.Drawing.Point(448, 90)
            Me.txtTRM.MaxLength = 12
            Me.txtTRM.Name = "txtTRM"
            Me.txtTRM.Size = New System.Drawing.Size(342, 20)
            Me.txtTRM.TabIndex = 4
            Me.txtTRM.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'Label2
            '
            Me.Label2.AutoSize = True
            Me.Label2.Location = New System.Drawing.Point(13, 100)
            Me.Label2.Name = "Label2"
            Me.Label2.Size = New System.Drawing.Size(70, 13)
            Me.Label2.TabIndex = 44
            Me.Label2.Text = "Observación:"
            '
            'txtObservation
            '
            Me.txtObservation.Location = New System.Drawing.Point(128, 95)
            Me.txtObservation.MaxLength = 90
            Me.txtObservation.Name = "txtObservation"
            Me.txtObservation.Size = New System.Drawing.Size(264, 20)
            Me.txtObservation.TabIndex = 3
            '
            'Label1
            '
            Me.Label1.AutoSize = True
            Me.Label1.Location = New System.Drawing.Point(13, 126)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(105, 13)
            Me.Label1.TabIndex = 42
            Me.Label1.Text = "Número Documento:"
            '
            'txtDocumentNumber
            '
            Me.txtDocumentNumber.Location = New System.Drawing.Point(128, 121)
            Me.txtDocumentNumber.MaxLength = 14
            Me.txtDocumentNumber.Name = "txtDocumentNumber"
            Me.txtDocumentNumber.Size = New System.Drawing.Size(112, 20)
            Me.txtDocumentNumber.TabIndex = 5
            '
            'lblBAlanceOfDestination
            '
            Me.lblBAlanceOfDestination.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblBAlanceOfDestination.AutoSize = True
            Me.lblBAlanceOfDestination.Location = New System.Drawing.Point(405, 71)
            Me.lblBAlanceOfDestination.Name = "lblBAlanceOfDestination"
            Me.lblBAlanceOfDestination.Size = New System.Drawing.Size(37, 13)
            Me.lblBAlanceOfDestination.TabIndex = 40
            Me.lblBAlanceOfDestination.Text = "Saldo:"
            '
            'lblBalanceOfSource
            '
            Me.lblBalanceOfSource.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblBalanceOfSource.AutoSize = True
            Me.lblBalanceOfSource.Location = New System.Drawing.Point(405, 41)
            Me.lblBalanceOfSource.Name = "lblBalanceOfSource"
            Me.lblBalanceOfSource.Size = New System.Drawing.Size(37, 13)
            Me.lblBalanceOfSource.TabIndex = 39
            Me.lblBalanceOfSource.Text = "Saldo:"
            '
            'txtDestinyBalance
            '
            Me.txtDestinyBalance.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtDestinyBalance.Location = New System.Drawing.Point(448, 64)
            Me.txtDestinyBalance.Name = "txtDestinyBalance"
            Me.txtDestinyBalance.ReadOnly = True
            Me.txtDestinyBalance.Size = New System.Drawing.Size(342, 20)
            Me.txtDestinyBalance.TabIndex = 10004
            Me.txtDestinyBalance.TabStop = False
            Me.txtDestinyBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'txtSourceBalance
            '
            Me.txtSourceBalance.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtSourceBalance.Location = New System.Drawing.Point(448, 38)
            Me.txtSourceBalance.Name = "txtSourceBalance"
            Me.txtSourceBalance.ReadOnly = True
            Me.txtSourceBalance.Size = New System.Drawing.Size(342, 20)
            Me.txtSourceBalance.TabIndex = 10003
            Me.txtSourceBalance.TabStop = False
            Me.txtSourceBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblValue
            '
            Me.lblValue.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.lblValue.AutoSize = True
            Me.lblValue.Location = New System.Drawing.Point(408, 121)
            Me.lblValue.Name = "lblValue"
            Me.lblValue.Size = New System.Drawing.Size(34, 13)
            Me.lblValue.TabIndex = 31
            Me.lblValue.Text = "Valor:"
            '
            'txtValue
            '
            Me.txtValue.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.txtValue.Location = New System.Drawing.Point(448, 116)
            Me.txtValue.MaxLength = 20
            Me.txtValue.Name = "txtValue"
            Me.txtValue.Size = New System.Drawing.Size(342, 20)
            Me.txtValue.TabIndex = 6
            Me.txtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
            '
            'lblDestinationAccount
            '
            Me.lblDestinationAccount.AutoSize = True
            Me.lblDestinationAccount.Location = New System.Drawing.Point(13, 74)
            Me.lblDestinationAccount.Name = "lblDestinationAccount"
            Me.lblDestinationAccount.Size = New System.Drawing.Size(98, 13)
            Me.lblDestinationAccount.TabIndex = 28
            Me.lblDestinationAccount.Text = "Cuenta de Destino:"
            '
            'lblSourceAccount
            '
            Me.lblSourceAccount.AutoSize = True
            Me.lblSourceAccount.Location = New System.Drawing.Point(13, 44)
            Me.lblSourceAccount.Name = "lblSourceAccount"
            Me.lblSourceAccount.Size = New System.Drawing.Size(93, 13)
            Me.lblSourceAccount.TabIndex = 27
            Me.lblSourceAccount.Text = "Cuenta de Origen:"
            '
            'cboDestinationAccount
            '
            Me.cboDestinationAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboDestinationAccount.Location = New System.Drawing.Point(128, 68)
            Me.cboDestinationAccount.Name = "cboDestinationAccount"
            Me.cboDestinationAccount.Size = New System.Drawing.Size(264, 21)
            Me.cboDestinationAccount.TabIndex = 2
            '
            'cboSourceAccount
            '
            Me.cboSourceAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.cboSourceAccount.Location = New System.Drawing.Point(128, 41)
            Me.cboSourceAccount.Name = "cboSourceAccount"
            Me.cboSourceAccount.Size = New System.Drawing.Size(264, 21)
            Me.cboSourceAccount.TabIndex = 1
            '
            'dtmDate
            '
            Me.dtmDate.Location = New System.Drawing.Point(128, 15)
            Me.dtmDate.Name = "dtmDate"
            Me.dtmDate.Size = New System.Drawing.Size(264, 20)
            Me.dtmDate.TabIndex = 0
            '
            'lblRCDate
            '
            Me.lblRCDate.AutoSize = True
            Me.lblRCDate.Location = New System.Drawing.Point(13, 17)
            Me.lblRCDate.Name = "lblRCDate"
            Me.lblRCDate.Size = New System.Drawing.Size(40, 13)
            Me.lblRCDate.TabIndex = 100006
            Me.lblRCDate.Text = "Fecha:"
            '
            'frmTransfer
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
            Me.Controls.Add(Me.tabListDetail)
            Me.Name = "frmTransfer"
            Me.Size = New System.Drawing.Size(816, 753)
            Me.Controls.SetChildIndex(Me.tabListDetail, 0)
            Me.tabListDetail.ResumeLayout(False)
            Me.tabList.ResumeLayout(False)
            CType(Me.dtgridList, System.ComponentModel.ISupportInitialize).EndInit()
            Me.tabDetail.ResumeLayout(False)
            Me.gbPayments.ResumeLayout(False)
            Me.gbPayments.PerformLayout()
            CType(Me.grdPayment, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox1.ResumeLayout(False)
            Me.GroupBox1.PerformLayout()
            Me.ResumeLayout(False)

        End Sub

#End Region

#Region "Variables"
        Dim dsTransfer As DataSet
        Dim dsTranserDeta As DataSet
        Private mstrDocumentNumber As String
        Private mdecRemainningPayment As Decimal
        Private mdecValueToPay As Decimal
        Private mdecTotalPayment As Decimal
        Private mdsPaymentDetail As DataSet
        Private mstrLocalCoin As String
        Private objParameters As Collection
        Private mintTransferID As Integer
        Private mstrTransferN As String
        Private mDate As Date
        Private intValue As Integer
        Private mdsTransferDeta As DataSet
        Private blnDelTransfer As Boolean
        Const AnularTransfer = 256
        Private AccountNumberOri As String
        Private AccountNumberDes As String
        Private Accountnumber As String
        Private CierreOri As Boolean
        Private CierreDes As Boolean
        Private mintRowCount As Integer
        Private datInitial As Date
        Private datInitial1 As Date
        Private objDatabase As DataBaseCompV2.clsDbOperation
        Private objDateOfClosing As CountableMovement.clDateOfClosing
#End Region

        Public Overrides Sub ToolBarClick(ByVal intButtomIndex As Integer)
            Select Case intButtomIndex
                Case 0 'Primero
                    Call gFirstitem(Me.dtgridList)
                Case 1 'Anterior
                    Call gPrevItem(Me.dtgridList)
                Case 2 'Siguiente
                    Call gNextItem(Me.dtgridList, mintRowCount)
                Case 3 'Ultimo
                    Call gLastItem(Me.dtgridList, mintRowCount)
                Case 4 ' Buscar
                    Call Search()
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                    gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                    gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)

                    gTlbSaveToolBarState(Me.Name)
                Case 5 'Nuevo
                    Call NewItem()
                Case 6 'Editar
                    Call EditItem()
                    Me.tabListDetail.SelectedTab = Me.tabDetail
                Case 7 'Grabar
                    Call SaveItem()
                Case 8 'Deshacer
                    'Me.tabListDetail.SelectedTab = Me.tabList
                    'Call UnddoItem()
                Case 9 'Borrar
                    'Call DeleteItem()
                Case 10 'Salir
                    ''frmPrin = Me.MdiParent
                    '' frmPrin.tlbPrincipal.Buttons(0).Enabled = True
                    RaiseEvent Desechar(Me.tagID)
                    Me.Dispose()
            End Select
        End Sub

        Public Property dsTransferDeta() As DataSet
            Get
                Return mdsTransferDeta
            End Get
            Set(ByVal Value As DataSet)
                mdsTransferDeta = Value
            End Set
        End Property

        Private Sub frmTransfer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
            Call LoadPaymentMethods()
            gTlbDeActivateNavigation()
            gTlbDeActivatedEdition()
            gTlbDeActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.DeleteButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)
            gTlbSaveToolBarState(Me.Name)

            Dim oItem As Object

            For Each oItem In gcolPermission
                If oItem.code = AnularTransfer Then    'anulacion
                    blnDelTransfer = True
                End If
            Next

            ' fecha de cierre
            objDatabase = New DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = gstrBackOfficeUDLName
            objDateOfClosing = New CountableMovement.clDateOfClosing
            objDateOfClosing.udlFile = gstrBackOfficeUDLName
            objDateOfClosing.CompanyID = gintCompanyID

            Dim intDay As Integer
            Dim intMonth As Integer
            Dim intYear As Integer
            objDateOfClosing.Load()
            intDay = objDateOfClosing.Day
            intMonth = objDateOfClosing.Month
            intYear = objDateOfClosing.Year
            objDateOfClosing = Nothing

            Dim datInitial As New Date(intYear, intMonth, intDay)
            datInitial = DateAdd(DateInterval.Day, 1, datInitial)
            datInitial1 = datInitial



            Me.dtmDate.Value = Date.Now
            Me.dtmDate.MaxDate = New Date(Now.Year, Now.Month, Now.Day, 23, 59, 59, 999)
            Me.dtmDate.ShowUpDown = True

        End Sub

        Private Function VerifyIfClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = Me.Accountnumber
                    .DateIssue = Me.dtmDate.Value
                End With
                Return objTreasury.VerifyIFClosed()

            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try
        End Function
        Private Function VerifyIfClosedSourceAccount(ByRef isBank As Integer, ByVal TipoCuentaEnum As Treasury.clsClosing.TipoCuentaEnum, Optional ByVal TreasuryAccountID As Integer = 0, Optional ByVal Document As String = "", Optional ByVal ID As Integer = 0) As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Dim intID As Integer
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    '.AccountNumber = Me.cboSourceAccount.Text
                    .AccountNumber = ReturnAccountNumber(Me.cboSourceAccount.Text)
                    .DateIssue = Me.dtmDate.Value
                    If TreasuryAccountID <> 0 Then
                        Select Case TipoCuentaEnum
                            Case TipoCuentaEnum.Destino
                                Dim intIdexfOfSelectedItem As DataRowView = Me.cboDestinationAccount.SelectedItem
                                intID = CInt(intIdexfOfSelectedItem.Item("TreasuryAccountsID"))
                            Case TipoCuentaEnum.Origen
                                Dim intIdexfOfSelectedItem As DataRowView = Me.cboSourceAccount.SelectedItem
                                intID = CInt(intIdexfOfSelectedItem.Item("TreasuryAccountsID"))
                        End Select
                        .TreasuryAccountsID = intID
                    Else
                        .TreasuryAccountsID = Me.ObtainAccountbyIDNew(Document, ID, TipoCuentaEnum)
                    End If
                End With
                'Return objTreasury.VerifyIFClosedForTransfer(isBank)
                Return objTreasury.VerifyIFClosedNew()
            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try
        End Function
        Private Function ObtainAccountbyIDNew(ByVal Document As String, ByVal ID As Integer, ByVal TipoCuentaEnum As Treasury.clsClosing.TipoCuentaEnum) As Integer
            Dim TreasuryAccountID As Integer
            Dim objTreasury As New Treasury.clsClosing
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .ThirdParty = ID
                    .DocumentNumber = Document
                End With
                Dim strCuenta As String = ""
                TreasuryAccountID = objTreasury.ObtainAccountbyIDNewTrans(strCuenta, TipoCuentaEnum)
                Me.Accountnumber = strCuenta
            Catch ex As Exception

            End Try
            Return TreasuryAccountID
        End Function
        Private Function VerifyIfClosedDestinationAccount(ByRef isBank As Integer) As Boolean
            Dim objTreasury As New Treasury.clsClosing
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    '.AccountNumber = Me.cboDestinationAccount.Text
                    .AccountNumber = ReturnAccountNumber(Me.cboDestinationAccount.Text)
                    .DateIssue = Me.dtmDate.Value

                End With
                Return objTreasury.VerifyIFClosedForTransfer(isBank)

            Catch ex As Exception
                MsgBox(ex.ToString)
                Return True
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub NewItem()
            cboSourceAccount.Enabled = True
            cboDestinationAccount.Enabled = True
            txtValue.Enabled = True
            txtDocumentNumber.Enabled = True
            dtmDate.Enabled = True
            cboPaymentMethodS.Enabled = True
            txtObservation.Enabled = True
            txtValue.Enabled = True
            txtDocumentNumber.Enabled = True
            dtmDate.Enabled = True
            txtValueToPay.Enabled = True
            txtCheckNumber.Enabled = False
            txtVoucher.Enabled = False
            cmdAddPayment.Enabled = True
            btnDelete.Enabled = True
            txtTRM.Enabled = True

            Call ListAccountNumberD(True)
            Call ListAccountNumberS(True)
            Call CreatePaymentMethods()

            Call StylePayments()
            Me.txtObservation.Text = ""
            Me.txtDocumentNumber.Text = ""
            Me.txtSourceBalance.Text = Format(VerifyAccountBalance(ReturnBankID(Me.cboSourceAccount.SelectedValue), ReturnAccountNumber(Me.cboSourceAccount.Text)), "###,###,###.00")
            Me.txtDestinyBalance.Text = Format(VerifyAccountBalance(ReturnBankID(Me.cboDestinationAccount.SelectedValue), ReturnAccountNumber(Me.cboDestinationAccount.Text)), "###,###,###.00")
            Me.txtValue.Text = "0.00"
            Me.txtTRM.Text = "0.00"

            Call loadTRM("USD")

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

            Me.tabListDetail.SelectedTab = Me.tabDetail
            Me.tabDetail.Enabled = True
        End Sub

        Private Sub loadTRM(ByVal CoinIataCode As String)
            Dim dsState As DataSet
            Dim objDatabase As New DataBaseCompV2.clsDbOperation
            Dim objparam1 As SqlClient.SqlParameter

            objDatabase = New DB_Component_V2.DataBaseCompV2.clsDbOperation
            objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
            objParameters = New Collection

            AddParameter("@trmDate", DbType.DateTime, dtmDate.Value.ToShortDateString, ParameterDirection.Input)
            AddParameter("@intTravelAgencyBranchId", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
            AddParameter("@CoinIATACode", DbType.String, CoinIataCode, ParameterDirection.Input)
            AddParameter("@TRMVALUE", DbType.Double, 0, ParameterDirection.InputOutput)

            objDatabase.SPName = "sp_LOADTRMAdmin"

            If objDatabase.ExecuteSP(objParameters) Then
                Me.txtTRM.Text = objParameters.Item(objParameters.Count).Value
                Me.txtTRM.Text = Format(CDec(Me.txtTRM.Text), "###,###,###.00")
            Else
                Throw New System.Exception(objDatabase.ErrorNumber.ToString + " " + objDatabase.ErrorDescription)
            End If
        End Sub

        Private Sub AddParameter(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Sub

        Private Sub Search()
            Dim dsDataset As New DataSet
            Dim objNewForm As New frmSearchTransfer
            objNewForm.Origen = 0
            Dim blnSearchOK As Boolean = False

            Me.tabListDetail.SelectedTab = Me.tabList
            Me.tabList.Enabled = True
            Me.tabDetail.Enabled = False

            objNewForm.ShowDialog()
            dsDataset = objNewForm.dsTransfer

            If objNewForm.SearchOk = True Then
                'Try
                StylesIssued(dsDataset)

                'Catch ex As Exception
                ' MsgBox("¡No se encontraron registros!" & ex.ToString)
                ' End Try
            End If
            objNewForm = Nothing
        End Sub

        Private Function SearchTopTen()
            Dim oTransfer As New Treasury.clsBankingTransfer
            Dim mdsTransfer As New DataSet
            Dim bosearch As Boolean
            oTransfer = New Treasury.clsBankingTransfer
            oTransfer.UdlFileName = gstrBackOfficeUDLName
            oTransfer.TravelAgencyBranchID = gintTravelAgencyBranchID
            StylesIssued(oTransfer.List(True))
        End Function

        Private Function StylesIssued(ByVal dsDataset As DataSet)
            Me.dtgridList.DataSource = dsDataset.Tables(0)
            Me.dtgridList.Refresh()
            mintRowCount = dsDataset.Tables(0).Rows.Count - 1
            dtgridList.TableStyles(0).MappingName = dsDataset.Tables(0).TableName

            dtgridList.TableStyles(0).GridColumnStyles(0).MappingName = "Id"
            dtgridList.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
            dtgridList.TableStyles(0).GridColumnStyles(2).MappingName = "TransferDate"
            dtgridList.TableStyles(0).GridColumnStyles(3).MappingName = "Value"
            dtgridList.TableStyles(0).GridColumnStyles(4).MappingName = "Observation"
            dtgridList.TableStyles(0).GridColumnStyles(5).MappingName = "State"
        End Function

        'Codigo copiado el formulario anterior
        Private Function ListAccountNumberD(ByVal onlyActive As Boolean)
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                RemoveHandler cboDestinationAccount.SelectedValueChanged, AddressOf cboDestinationAccount_SelectedValueChanged
                '''
                Dim objDatabase As New DataBaseCompV2.clsDbOperation
                objDatabase.UDLFile = System.Environment.SystemDirectory & "\DatabasesConnections\" & gstrBackOfficeUDLName
                objDatabase.SPName = "sp_ListTreasuryAccountsAndBanksTransfers"
                objDatabase.ResultType = DB_Component_V2.DataBaseCompV2.clsDbOperation.enResultType.rtDataset
                objParameters = New Collection
                AddParameteron("@intBranchID", DbType.Int32, gintTravelAgencyBranchID, ParameterDirection.Input)
                AddParameteron("@onlyActive", DbType.Boolean, onlyActive, ParameterDirection.Input)

                If objDatabase.ExecuteSP(objParameters) Then
                    'Dim dsDataSet As DataSet
                    dsDataSet = objDatabase.Dataset
                    Me.cboDestinationAccount.DataSource = dsDataSet.Tables(0)
                    Me.cboDestinationAccount.DisplayMember = "BankAndNumber"
                    Me.cboDestinationAccount.ValueMember = "BankIDAndNumber"
                Else
                    MsgBox("Error  " & objDatabase.ErrorNumber.ToString & objDatabase.ErrorDescription)
                End If

                AddHandler cboDestinationAccount.SelectedValueChanged, AddressOf cboDestinationAccount_SelectedValueChanged
            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function ListAccountNumberS(ByVal onlyActive As Boolean)
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim dsDataSet As New DataSet

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID

                RemoveHandler cboSourceAccount.SelectedValueChanged, AddressOf cboSourceAccount_SelectedValueChanged

                dsDataSet = objTreasury.ListNumberAndBankTransfer(onlyActive)
                Me.cboSourceAccount.DataSource = dsDataSet.Tables(0)
                Me.cboSourceAccount.DisplayMember = "BankAndNumber"
                Me.cboSourceAccount.ValueMember = "BankIDAndNumber"

                AddHandler cboSourceAccount.SelectedValueChanged, AddressOf cboSourceAccount_SelectedValueChanged

            Catch ex As Exception
                MessageBox.Show(ex.Message, Me.Text)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub LoadPaymentMethods()
            Me.cboPaymentMethodS.Refresh()
            Me.cboPaymentMethodS.Items.Add("Seleccione una forma de pago")
            Me.cboPaymentMethodS.Items.Add("Tarjeta de Credito")            '1  Tarjeta de Credito(CA)
            Me.cboPaymentMethodS.Items.Add("Efectivo")                      '2  Efectivo(CA)
            Me.cboPaymentMethodS.Items.Add("Cheque")                        '3  Cheque(CH)

            Me.cboPaymentMethodS.SelectedIndex = 0
        End Sub

        Private Sub CreatePaymentMethods()
            Dim objPaymentMethods As New Treasury.clsCreateTreassuryDatasets
            mdsPaymentDetail = objPaymentMethods.CreatePaymentMethods
            objPaymentMethods = Nothing
        End Sub

        Private Function VerifyAccountBalance(ByVal IntBankID As Integer, ByVal strAccount As String) As Decimal
            Dim objListTreasuryAccounts As TreasuryAccounts.clsTreasuryAccounts

            Try
                objListTreasuryAccounts = New TreasuryAccounts.clsTreasuryAccounts

                With objListTreasuryAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .Number = strAccount
                    .BankID = IntBankID
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .Load()
                End With

                Return objListTreasuryAccounts.Balance

            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListTreasuryAccounts = Nothing
            End Try
        End Function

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

        Private Function VerifyDocumentExistence() As Boolean
            Dim objWithdrawals As New Treasury.TreasuryWithdrawal
            Dim blnExists As Boolean = True

            Try
                If mValidate() = True Then
                    With objWithdrawals
                        .UdlFileName = gstrBackOfficeUDLName
                        .TravelAgencyBranchID = gintTravelAgencyBranchID
                        .AccountingDocumentID = 8
                        '.DocumentNumber = CInt(Me.txtTransactionNumber.Text)

                        blnExists = .VerifyIfDocumentExists
                    End With
                End If
                objWithdrawals = Nothing
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objWithdrawals = Nothing
            End Try
            Return blnExists
        End Function

        Private Function ReturnAccountNumber(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intLen = Len(strString)
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, intPos + 1, intLen - intPos)
            Return strBankID
        End Function

        Private Sub txtTransactionNumber_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtValue_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Function SumValor(ByVal Payments As DataSet) As Decimal
            Dim numrows = Payments.Tables(0).Rows.Count
            Dim i
            Dim total As Decimal
            For i = 0 To numrows - 1
                total = total + CType(Payments.Tables(0).Rows(i).Item(5), Decimal)
            Next
            Return total
        End Function

        Private Function mValidate() As Boolean
            mValidate = True
            Dim mintAccountType As Integer

            If Len(Me.txtDocumentNumber.Text) = 0 Then
                MessageBox.Show("Falta digitar el numero de la Transferencia", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If


            If Len(Me.txtValue.Text) = 0 Then
                MessageBox.Show("Falta digitar la cantidad a transferir", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Me.cboSourceAccount.Text = Me.cboDestinationAccount.Text Then
                MessageBox.Show("No puede realizar una transferencia a la misma cuenta", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            'Validar los montos
            If CType(Me.txtValue.Text, Decimal) <> SumValor(Me.mdsPaymentDetail) Then
                MessageBox.Show("El valor de la transferencia no coincide ", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            'Validación TRM
            If Not String.IsNullOrEmpty(txtTRM.Text) Then
                Dim decTRM As Decimal
                If Decimal.TryParse(txtTRM.Text, decTRM) Then
                    If decTRM <= 0 Then
                        MessageBox.Show("El valor de la TRM debe ser mayor a cero (0).", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        mValidate = False
                        Exit Function
                    End If
                Else
                    MessageBox.Show("El valor de la TRM sólo puede ser numérico.", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    mValidate = False
                    Exit Function
                End If
            Else
                MessageBox.Show("Por favor ingrese el valor de la TRM.", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If


            Try

                Dim objTreasuryAccounts As TreasuryAccounts.clsTreasuryAccounts
                objTreasuryAccounts = New TreasuryAccounts.clsTreasuryAccounts

                With objTreasuryAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .Number = ReturnAccountNumber(Me.cboSourceAccount.Text)
                    .BankID = ReturnBankID(Me.cboSourceAccount.SelectedValue)

                    .Load()

                    mintAccountType = .BankAccountTypeID
                End With



            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

            If CType(Me.txtSourceBalance.Text, Decimal) <= 0 And mintAccountType <> 2 Then
                MessageBox.Show("Cuenta de Origen sin saldo", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            Try
                Dim objTransfer As Treasury.clsBankingTransfer
                objTransfer = New Treasury.clsBankingTransfer

                With objTransfer
                    .UdlFileName = gstrBackOfficeUDLName
                    .TravelAgencyBranchID = gintTravelAgencyBranchID
                    .DocumentNumber = Me.txtDocumentNumber.Text
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

            If mCoinIataCode() = False Then
                MessageBox.Show("Monedas de las Cuentas Diferentes no se pueden Realizar la Transferencia", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If

            If Me.grdPayment.DataSource.Rows.Count <= 0 Then
                MessageBox.Show("Falta Ingresar las formas de pago", "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                mValidate = False
                Exit Function
            End If
            Return mValidate
        End Function

        Private Function mCoinIataCode() As Boolean
            Dim objListTreasuryAccounts As TreasuryAccounts.clsTreasuryAccounts
            Dim strCoinOrigen As String
            Dim strCoinDestino As String

            'Moneda Cuenta Origen
            Try
                objListTreasuryAccounts = New TreasuryAccounts.clsTreasuryAccounts

                With objListTreasuryAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .Number = ReturnAccountNumber(Me.cboSourceAccount.Text)
                    .BankID = ReturnBankID(Me.cboSourceAccount.SelectedValue)
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .Load()

                    strCoinOrigen = .CoinIATACode
                End With
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListTreasuryAccounts = Nothing
            End Try

            'Moneda Cuenta Destino
            Try
                objListTreasuryAccounts = New TreasuryAccounts.clsTreasuryAccounts
                With objListTreasuryAccounts
                    .UdlFileName = gstrBackOfficeUDLName
                    .Number = ReturnAccountNumber(Me.cboDestinationAccount.Text)
                    .BankID = ReturnBankID(Me.cboDestinationAccount.SelectedValue)
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .Load()
                    strCoinDestino = .CoinIATACode
                End With


            Catch ex As Exception
                MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                objListTreasuryAccounts = Nothing
            End Try

            If UCase(strCoinDestino) = UCase(strCoinOrigen) Then
                Return True
                Exit Function
            Else
                Return False
                Exit Function
            End If
        End Function

        Function ReturnBankID(ByVal strString As String) As String
            Dim intPos As Integer
            Dim intLen As Integer
            Dim strBankID As String
            intPos = InStr(strString, "-")
            strBankID = Mid(strString, 1, intPos - 1)
            Return strBankID
        End Function

        Private Function AddParameteron(ByVal Name As String, ByVal Type As DbType, ByVal Value As String, ByVal Direction As Data.ParameterDirection)
            Dim oParam = New SqlClient.SqlParameter

            oParam.ParameterName = Name
            oParam.DbType = Type
            oParam.Value = Value
            oParam.Direction = Direction
            objParameters.Add(oParam)
        End Function

        Private Sub cboDestinationAccount_SelectedValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Me.txtDestinyBalance.Text = Format(VerifyAccountBalance(ReturnBankID(Me.cboDestinationAccount.SelectedValue), ReturnAccountNumber(Me.cboDestinationAccount.Text)), "###,###,###.00")
            'Call loadTRM()
        End Sub

        Private Sub cboSourceAccount_SelectedValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Me.txtSourceBalance.Text = Format(VerifyAccountBalance(ReturnBankID(Me.cboSourceAccount.SelectedValue), ReturnAccountNumber(Me.cboSourceAccount.Text)), "###,###,###.00")
        End Sub

        Private Sub cmdAddPayment_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdAddPayment.Click
            gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
            If ValidatePayments() = True Then
                Call AddPaymentToGrid()
                Call PaymentTotalAmount()
                Call Totalice()
            End If
        End Sub

        Private Function ValidatePayments() As Boolean
            Dim blnValidate As Boolean = True
            If Len(Me.txtValueToPay.Text) > 0 Then
                If CType(Me.txtValueToPay.Text, Decimal) <= 0 Then
                    If ComparePaymentsToTotal() = True Then
                        blnValidate = False
                        MsgBox("¡Verifique las formas de pago!")
                        Exit Function
                    End If
                End If
            Else
                blnValidate = False
                MsgBox("¡Verifique las formas de pago!")
                Exit Function
            End If

            If Len(Me.txtValue.Text) > 0 Then
                If CDec(Me.txtValue.Text) <= 0 Then
                    blnValidate = False
                    MsgBox("¡Debe digitar una cantidad!")
                    Exit Function
                End If
            End If

            If CType(Me.txtValueToPay.Text, Decimal) > mdecRemainningPayment Then
                MsgBox("¡El valor digitado supera el saldo!")
                blnValidate = False
                Exit Function
            End If

            If Me.txtCheckNumber.Enabled = True Then
                If Me.txtCheckNumber.Text = "" Then
                    blnValidate = False
                    MsgBox("¡Digite el número del cheque!")
                    Exit Function
                End If
            End If

            If Me.txtCheckNumber.Enabled = True And cboPaymentMethodS.SelectedIndex = 1 Then
                If Me.txtCheckNumber.TextLength <> 4 Then
                    blnValidate = False
                    MsgBox("¡El número de la tarjeta debe tener 4 digitos!")
                    Exit Function
                End If
            End If

            If Me.cboPaymentMethodS.SelectedIndex = 0 Then
                blnValidate = False
                MsgBox("Seleccione una Forma de pago")
                Exit Function
            End If
            Return blnValidate
        End Function

        Private Function AddPaymentToGrid()
            Dim intIndex As Integer
            Dim drRow As DataRow
            Dim decChashVal As Decimal = 0   'AddToCash()

            drRow = mdsPaymentDetail.Tables(0).NewRow
            drRow.Item(0) = Me.cboPaymentMethodS.SelectedIndex  'PaymentMethodID
            drRow.Item(1) = 0  'DocumentNumber()
            drRow.Item(2) = 8   'AccountingDocumentID()
            drRow.Item(3) = gintTravelAgencyBranchID 'AgencyBranchID()

            drRow.Item(5) = decChashVal + CType(Me.txtValueToPay.Text, Decimal) 'Amount    
            drRow.Item(6) = 0

            Select Case cboPaymentMethodS.SelectedIndex

                Case 1  'Tarjeta 
                    drRow.Item(4) = Me.txtCheckNumber.Text 'Number
                    drRow.Item(7) = Me.txtVoucher.Text  'AuthorizationCode()
                    drRow.Item(9) = Me.txtCheckNumber.Text 'Number

                Case 2  'Cash
                    drRow.Item(4) = "Transferencia en Efectivo"  'Detail
                    drRow.Item(7) = "Efectivo"   'AuthorizationCode()
                    drRow.Item(9) = "Efectivo"  'Number
                Case 3  'Check  
                    drRow.Item(4) = Me.txtCheckNumber.Text 'Number
                    drRow.Item(7) = Me.txtVoucher.Text  'AuthorizationCode()
                    drRow.Item(9) = Me.txtCheckNumber.Text 'Number
                Case Else
            End Select

            drRow.Item(8) = CType(Me.cboPaymentMethodS.SelectedItem, String)  'PaymentMethodName
            mdsPaymentDetail.Tables(0).Rows.Add(drRow)

            If mdsPaymentDetail.Tables(0).Rows.Count > 0 Then
                Call StylePayments()
            End If
        End Function

        Private Sub PaymentTotalAmount()
            Dim intIndex As Integer
            Dim decTotalAmount As Decimal

            decTotalAmount = 0.0
            If mdsPaymentDetail.Tables(0).Rows.Count > 0 Then
                For intIndex = 0 To mdsPaymentDetail.Tables(0).Rows.Count - 1
                    decTotalAmount = decTotalAmount + mdsPaymentDetail.Tables(0).Rows(intIndex).Item("Amount")
                Next
            End If

            mdecTotalPayment = Math.Round(decTotalAmount, gintDecimalPrecision)
            Me.txtTotalPaymetMethods.Text = Format(decTotalAmount, "###,###,###.00")
        End Sub

        Private Sub Totalice()
            mdecValueToPay = CDec(Me.txtValue.Text)
            mdecRemainningPayment = Math.Round(mdecValueToPay, gintDecimalPrecision) - Math.Round(mdecTotalPayment, gintDecimalPrecision)
            '***Este es el total a pagar*********************
            'Me.txtTotal.Text = Format(mdecValueToPay, "###,###,##0.00")
            Me.txtValueToPay.Text = Format(mdecRemainningPayment, "###,###,###.00")
        End Sub

        Private Sub DeletepaymentFromGrid()
            If mdsPaymentDetail.Tables(0).Rows.Count = 0 Then
                MessageBox.Show("No hay mas información en la lista", "Métodos de Pago", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim actRow1 As Integer
                Dim drInvoice As DataRow
                actRow1 = Me.grdPayment.CurrentCell.RowNumber
                mdsPaymentDetail.Tables(0).Rows.RemoveAt(actRow1)
                Me.grdPayment.Refresh()
            End If
        End Sub

        Private Function ComparePaymentsToTotal() As Boolean
            Dim decCompare As Decimal
            Dim blnCompare As Boolean = True

            decCompare = Math.Round(mdecValueToPay, 2) - Math.Round(mdecTotalPayment, 2)

            Select Case decCompare
                Case Is > 0
                    MsgBox("Verifique el pago")
                    'Me.lblValidate.Text = "¡El total de medios de pago es menor que el total a pagar!"
                    blnCompare = False

                Case Is < 0
                    MsgBox("Verifique el pago")
                    'Me.lblValidate.Text = "¡El total de pagos es mayor al total a pagar!"
                    blnCompare = False

                Case Is = 0
                    blnCompare = True
            End Select

            Return blnCompare
        End Function

        Private Sub cboPaymentMethodS_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboPaymentMethodS.SelectedIndexChanged
            Select Case cboPaymentMethodS.SelectedIndex

                Case 1  'Tarjeta de credito
                    Me.lblCards.Enabled = True
                    Me.lblCards.Text = "Número de Tarjeta:(4 últimos digitos)"
                    Me.txtVoucher.Enabled = True
                    Me.txtVoucher.Text = ""
                    lblVoucher.Enabled = True
                    lblVoucher.Text = "Voucher:"
                    Me.txtCheckNumber.Enabled = True
                    Me.txtValueToPay.Enabled = True
                    Me.txtValueToPay.Enabled = True
                    Me.cmdAddPayment.Enabled = True

                Case 2  'Cash
                    Me.lblCards.Enabled = False
                    Me.txtVoucher.Enabled = False
                    Me.txtCheckNumber.Enabled = False
                    lblVoucher.Enabled = False
                    Me.txtValueToPay.Enabled = True
                    Me.txtValueToPay.Enabled = True
                    Me.cmdAddPayment.Enabled = True

                Case 3  'Check
                    Me.lblCards.Enabled = True
                    Me.lblCards.Text = "Número de Cheque:"
                    Me.txtVoucher.Enabled = True
                    Me.txtVoucher.Text = ""
                    lblVoucher.Enabled = True
                    lblVoucher.Text = "Código:"
                    Me.txtCheckNumber.Enabled = True
                    Me.txtValueToPay.Enabled = True
                    Me.txtValueToPay.Enabled = True
                    Me.cmdAddPayment.Enabled = True
                Case Else
                    Me.lblCards.Enabled = True
                    Me.txtVoucher.Enabled = False
                    lblVoucher.Enabled = False
                    Me.lblCards.Enabled = True
                    Me.txtCheckNumber.Enabled = False
                    Me.txtValueToPay.Enabled = False
                    Me.cmdAddPayment.Enabled = True
            End Select
        End Sub

        Private Sub StylePayments()
            Me.grdPayment.DataSource = mdsPaymentDetail.Tables("PaymentMethod")
            Me.grdPayment.TableStyles(0).MappingName = mdsPaymentDetail.Tables("PaymentMethod").TableName
            Me.grdPayment.TableStyles(0).GridColumnStyles(0).MappingName = "PaymentMethodID"
            Me.grdPayment.TableStyles(0).GridColumnStyles(1).MappingName = "DocumentNumber"
            Me.grdPayment.TableStyles(0).GridColumnStyles(2).MappingName = "AccountingDocumentID"
            Me.grdPayment.TableStyles(0).GridColumnStyles(3).MappingName = "AgencyBranchID"
            Me.grdPayment.TableStyles(0).GridColumnStyles(4).MappingName = "Detail"
            Me.grdPayment.TableStyles(0).GridColumnStyles(5).MappingName = "Amount"
            Me.grdPayment.TableStyles(0).GridColumnStyles(6).MappingName = "CustomerCardsID"
            Me.grdPayment.TableStyles(0).GridColumnStyles(7).MappingName = "AuthorizationCode"
            Me.grdPayment.TableStyles(0).GridColumnStyles(8).MappingName = "PaymentMethodName"
            Me.grdPayment.TableStyles(0).GridColumnStyles(9).MappingName = "Number"
        End Sub

        Private Sub txtValue_LostFocus1(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtValue.LostFocus
            txtValue.Text = Format(Val(txtValue.Text), "###,###,###.00") 'Modificacion rfa
            If Len(Me.txtValue.Text) > 0 Then
                Me.txtValueToPay.Text = Me.txtValue.Text
                mdecRemainningPayment = CDec(Me.txtValue.Text)
            End If
        End Sub

        Private Sub txtValue_KeyPress1(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValue.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtValueToPay_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtValueToPay.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtTRM_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTRM.KeyPress
            Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
            KeyAscii = CShort(gSingleNumbers(KeyAscii))
            If KeyAscii = 0 Then
                e.Handled = True
            End If
        End Sub

        Private Sub txtTRM_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtTRM.LostFocus
            Try
                Dim decTRM As Decimal
                If Not String.IsNullOrEmpty(txtTRM.Text) Then
                    If Decimal.TryParse(txtTRM.Text, decTRM) Then
                        If decTRM > 0 Then
                            txtTRM.Text = Format(CDec(txtTRM.Text), "###,###,###.00") 'Modificacion rfa
                        Else
                            Throw New Exception("El valor de la TRM debe ser mayor a cero (0).")
                        End If
                    Else
                        Throw New Exception("El valor de la TRM sólo puede ser numérico.")
                    End If
                Else
                    Throw New Exception("Por favor ingrese el valor de la TRM.")
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message)
            End Try
        End Sub

        Private Sub LoadTRM()
            Dim objTreasury As New TreasuryAccounts.clsTreasuryAccounts
            Dim strCoinIATACode As String
            Me.txtTRM.Enabled = False
            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.BankID = ReturnBankID(Me.cboDestinationAccount.SelectedValue)
                objTreasury.Number = ReturnAccountNumber(Me.cboDestinationAccount.SelectedValue)
                objTreasury.LoadAccountCoin()
                strCoinIATACode = objTreasury.CoinIATACode

            Catch ex As Exception
                MsgBox("!No se pudo cargar la moneda de la cuenta¡")
            End Try

            If mstrLocalCoin = strCoinIATACode Then
                Me.txtTRM.Enabled = False
                Me.txtTRM.Text = "0.00"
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
                        Me.txtTRM.Text = "0.00"
                    End If

                Catch ex As Exception
                    MsgBox(ex.Message) '"!No se pudo cargar el TRM para hoy¡"
                Finally
                    objTreasury = Nothing
                End Try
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

        'Private Sub frmTransfer_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Activated
        '    Call gTlbRestoreToolBarState(Me.Name)
        'End Sub

        'Private Sub frmTransfer_Deactivate(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Deactivate
        '    Call gTlbActivateNavigation()
        '    Call gTlbActivatedEdition()
        'End Sub

        Private Function VerifyIfDateClosed() As Boolean
            Dim objTreasury As New Treasury.clsClosing

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.AgencyBranchID = gintTravelAgencyBranchID
                objTreasury.InitialDate = Me.dtmDate.Value
                objTreasury.AccountNumber = Me.ReturnAccountNumber(Me.cboSourceAccount.Text)

                Return objTreasury.VerifyIFClosedByTime
            Catch ex As Exception
                MsgBox(ex.ToString)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub mLoadTransfer()
            cboSourceAccount.Enabled = False
            cboDestinationAccount.Enabled = False
            txtValue.Enabled = False
            txtDocumentNumber.Enabled = False
            dtmDate.Enabled = False
            cboPaymentMethodS.Enabled = False
            txtObservation.Enabled = False
            txtValue.Enabled = False
            dtmDate.Enabled = False
            txtValueToPay.Enabled = False
            txtCheckNumber.Enabled = False
            txtVoucher.Enabled = False
            cmdAddPayment.Enabled = False
            btnDelete.Enabled = False
            txtTRM.Enabled = False

            Call ListAccountNumberD(False)
            Call ListAccountNumberS(False)

            Dim objTransferDeta As New Treasury.clsBankingTransfer
            objTransferDeta.UdlFileName = gstrBackOfficeUDLName
            objTransferDeta.TransferID = mintTransferID
            dsTransferDeta = objTransferDeta.LoadTransferDetail
            Me.tabListDetail.SelectedTab = Me.tabDetail
            If dsTransferDeta.Tables(0).Rows.Count > 0 Then
                If Not IsDBNull(dsTransferDeta.Tables(0).Rows(0).Item("Observation")) Then txtObservation.Text = dsTransferDeta.Tables(0).Rows(0).Item("Observation")
                txtValue.Text = Format(dsTransferDeta.Tables(0).Rows(0).Item("Value"), "###,###,###.00")
                txtDocumentNumber.Text = dsTransferDeta.Tables(0).Rows(0).Item("DocumentNumber")
                dtmDate.Text = dsTransferDeta.Tables(0).Rows(0).Item("TransferDate")
                txtValueToPay.Text = Format(dsTransferDeta.Tables(0).Rows(0).Item("Value"), "###,###,###.00")

                cboDestinationAccount.DropDownStyle = ComboBoxStyle.DropDown
                cboSourceAccount.DropDownStyle = ComboBoxStyle.DropDown
                cboPaymentMethodS.DropDownStyle = ComboBoxStyle.DropDown
                cboPaymentMethodS.Text = dsTransferDeta.Tables(0).Rows(0).Item("Ncuenta")

                If dsTransferDeta.Tables(0).Rows(0).Item("sign") = "-" Then
                    cboSourceAccount.Text = dsTransferDeta.Tables(0).Rows(0).Item("Cuenta") + "-" + dsTransferDeta.Tables(0).Rows(0).Item("AccountNumber")
                End If

                If dsTransferDeta.Tables(0).Rows(1).Item("sign") = "+" Then
                    cboDestinationAccount.Text = dsTransferDeta.Tables(0).Rows(1).Item("Cuenta") + "-" + dsTransferDeta.Tables(0).Rows(1).Item("AccountNumber")
                End If

            End If
            '''
            ''MODIFICACION
            ''FECHA:07/06/2005
            ''PROPOSITO: CARGAR FORMAS DE PAGO DE LA TRANSFERENCIA
            If dsTransferDeta.Tables(1).Rows.Count > 0 Then
                grdPayment.DataSource = dsTransferDeta.Tables(1)
                Me.grdPayment.TableStyles(0).MappingName = dsTransferDeta.Tables(1).TableName
                Me.grdPayment.TableStyles(0).GridColumnStyles(0).MappingName = "PaymentMethodID"
                Me.grdPayment.TableStyles(0).GridColumnStyles(5).MappingName = "Amount"
                Me.grdPayment.TableStyles(0).GridColumnStyles(7).MappingName = "AuthorizationCode"
                Me.grdPayment.TableStyles(0).GridColumnStyles(8).MappingName = "Name"
            End If
        End Sub

        Private Sub dtgridList_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles dtgridList.DoubleClick
            If Not IsNothing(Me.dtgridList.CurrentCell) Then
                mintTransferID = Me.dtgridList.Item(Me.dtgridList.CurrentCell.RowNumber, 0)
                Call mLoadTransfer()
            End If
        End Sub

        Private Function EditItem()
            If Not IsNothing(Me.dtgridList.CurrentCell) Then
                mintTransferID = Me.dtgridList.Item(Me.dtgridList.CurrentCell.RowNumber, 0)
                Call mLoadTransfer()
            End If
        End Function

        Private Sub cmdSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
            Call SaveItem()
        End Sub
        Private Function ObtainDateofClosed(ByVal AccountNumberDate As String) As DateTime
            Dim objTreasury As New Treasury.clsClosing
            Try
                With objTreasury
                    .UdlFileName = gstrBackOfficeUDLName
                    .AgencyBranchID = gintTravelAgencyBranchID
                    .AccountNumber = AccountNumberDate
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
        Private Sub SaveItem()
            If Me.dtmDate.Value < datInitial1 Then
                MessageBox.Show("La fecha debe ser mayor al cierre contable",
                           "Tranferencias", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Me.dtmDate.Focus()
                Exit Sub
            End If



            Dim objBankingTransfer As Treasury.clsBankingTransfer
            Dim isBank As Integer
            'If Not VerifyIfClosed() Then
            '    MsgBox("¡Ya se realizó el cierre Contable!")
            'Else
            If Me.VerifyIfClosedSourceAccount(isBank, Treasury.clsClosing.TipoCuentaEnum.Origen, 1) Then
                If Me.VerifyIfClosedSourceAccount(isBank, Treasury.clsClosing.TipoCuentaEnum.Destino, 1) Then
                    Try
                        If mValidate() = True Then
                            objBankingTransfer = New Treasury.clsBankingTransfer

                            With objBankingTransfer
                                .Observation = Me.txtObservation.Text
                                .SourceAccountNumber = ReturnAccountNumber(Me.cboSourceAccount.Text)
                                .SourceBankID = ReturnBankID(Me.cboSourceAccount.SelectedValue)
                                .DocumentNumber = Me.txtDocumentNumber.Text
                                .DestinationAccountNumber = ReturnAccountNumber(Me.cboDestinationAccount.Text)
                                .DestinationBankID = ReturnBankID(Me.cboDestinationAccount.SelectedValue)
                                .Amount = CType(Me.txtValue.Text, Decimal)
                                .TravelAgencyBranchID = gintTravelAgencyBranchID
                                .TravelAgencyID = gintTravelAgencyID
                                .CompanyID = gintCompanyID
                                .ThirdPartyID = 0
                                .PaymentDetail = mdsPaymentDetail
                                .UdlFileName = gstrBackOfficeUDLName
                                .TRM = CType(Me.txtTRM.Text, Decimal)
                                .TransferDate = Me.dtmDate.Value

                                If MsgBox("¡Esta Seguro que desea realizar la transferencia!", MsgBoxStyle.YesNo) = MsgBoxResult.Yes Then
                                    If .Save(gstrUsuario) = True Then
                                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.FirstButton)
                                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.LastButton)
                                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.PreviousButton)
                                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NextButton)
                                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SearchButton)
                                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.NewButton)
                                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.EditButton)
                                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.UndoButton)
                                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.SaveButton)
                                        gTlbActivateButton(IntegraMenuUserC.ucIntegraBase.enButtons.CloseButton)

                                        Call gTlbSaveToolBarState(Me.Name)

                                        SearchTopTen()
                                        Me.tabListDetail.SelectedTab = Me.tabList
                                    End If
                                End If
                            End With
                        End If
                    Catch ex As Exception
                        MessageBox.Show(ex.Message, "Error!!", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Finally
                        objBankingTransfer = Nothing
                    End Try
                Else
                    If isBank = 0 Then
                        MsgBox("Esta Intentando Transferir a la cuenta Destino " & Me.ReturnAccountNumber(Me.cboDestinationAccount.Text) & " en la fecha: " & Me.dtmDate.Text & " pero ya se realizó el cierre de caja para esta cuenta.")
                    Else
                        MsgBox("Esta Intentando Transferir a la cuenta Bancaria " & Me.ReturnAccountNumber(Me.cboSourceAccount.Text) & " en la fecha: " & dtmDate.Text & " pero existe un cierre Contable posterior")
                    End If
                End If
            Else
                If isBank = 0 Then
                    MsgBox("Esta Intentando Transferir de la cuenta Origen " & Me.ReturnAccountNumber(Me.cboSourceAccount.Text) & " en la fecha: " & dtmDate.Text & " pero ya se realizó el cierre de caja para esta cuenta.")
                Else
                    MsgBox("Esta Intentando Transferir de la cuenta Bancaria " & Me.ReturnAccountNumber(Me.cboSourceAccount.Text) & " en la fecha: " & dtmDate.Text & " pero existe un cierre Contable posterior")
                End If

            End If
            'End If
        End Sub

        Private Sub btnAnullateRC_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAnullateRC.Click
            If blnDelTransfer = False Then
                MessageBox.Show("No está autorizado para realizar esta operación", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            Else
                If ValidarAnulacion() = True Then
                    If MsgBox("¿Está seguro que desea realizar la anulación?", MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then
                        SaveAnulation(CType(dtgridList.Item(dtgridList.CurrentCell.RowNumber, 0), Integer))
                    End If
                End If
            End If
        End Sub

        Private Function ValidarAnulacion() As Boolean
            Dim dtRCDate As DateTime
            dtRCDate = CType(dtgridList.Item(dtgridList.CurrentCell.RowNumber, 2), Date)

            Dim DateRC As New Date(Year(dtRCDate), Month(dtRCDate), DateAndTime.Day(dtRCDate))
            Dim DateToDay As New Date(Year(Today), Month(Today), DateAndTime.Day(Today))

            If DateDiff(DateInterval.Day, DateRC, DateToDay) > 0 Then
                MsgBox("!No puede anular una transferencia anterior a la fecha¡")
                Return False
                Exit Function
            End If

            If DateDiff(DateInterval.Day, DateRC, datInitial1) >= 0 Then
                MsgBox("!No puede anular una transferencia hay cierre contable¡")
                Return False
                Exit Function
            End If

            If CType(dtgridList.Item(dtgridList.CurrentCell.RowNumber, 5), String) = "Anulado" Then
                MsgBox("¡La transferencia ya se encuentra anulada!")
                Return False
                Exit Function
            End If

            'If VerifyIfClosed1(CInt(dtgridList.Item(dtgridList.CurrentCell.RowNumber, 0))) = True Then
            Dim intIsBank As Integer = 0
            If Not VerifyIfClosedSourceAccount(intIsBank, Treasury.clsClosing.TipoCuentaEnum.Origen, 0, dtgridList.Item(dtgridList.CurrentCell.RowNumber, 1), dtgridList.Item(dtgridList.CurrentCell.RowNumber, 0)) Then
                MsgBox("¡Ya se realizó el cierre de tesoreria para Cuenta Origen!")
                Return False
                Exit Function
            End If
            If Not VerifyIfClosedSourceAccount(intIsBank, Treasury.clsClosing.TipoCuentaEnum.Destino, 0, dtgridList.Item(dtgridList.CurrentCell.RowNumber, 1), dtgridList.Item(dtgridList.CurrentCell.RowNumber, 0)) Then
                MsgBox("¡Ya se realizó el cierre de tesoreria para Cuenta Destino!")
                Return False
                Exit Function
            End If
            Return True
        End Function

        Private Function VerifyIfClosed1(ByVal intDocumentNumber As Integer) As Boolean
            Dim objTreasury As New Treasury.clsBankingTransfer

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.ID = intDocumentNumber

                If objTreasury.ValidacionCierre() = True Then
                    Return True
                Else
                    Return False
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Function SaveAnulation(ByVal intDocumentNumber)
            Dim objTreasury As New Treasury.clsBankingTransfer

            Try
                objTreasury.UdlFileName = gstrBackOfficeUDLName
                objTreasury.TravelAgencyBranchID = gintTravelAgencyBranchID
                objTreasury.ID = intDocumentNumber

                If objTreasury.Anulate(gstrUsuario) = True Then
                    MsgBox("¡La transferencia  se anuló exitosamente!")
                    SearchTopTen()
                    Me.tabListDetail.SelectedTab = Me.tabList
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                objTreasury = Nothing
            End Try
        End Function

        Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
            Call DeletepaymentFromGrid()
            Call PaymentTotalAmount()
            Call Totalice()

            Me.grdPayment.Refresh()
        End Sub

        Private Sub cboDestinationAccount_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboDestinationAccount.SelectedIndexChanged
            Me.txtObservation.Text = cboDestinationAccount.Text
        End Sub

        Private Sub cmdPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdPrint.Click
            Dim rptReport As New Integra_Report.Integra_report.ReportDocument
            Dim oCrParam As New CrystalDecisions.Shared.ParameterField
            Dim objfrmReportView As frmReportView
            Dim intTransferID As Integer
            Dim MyTable As CrystalDecisions.CrystalReports.Engine.Table
            Dim myLogin As CrystalDecisions.Shared.TableLogOnInfo

            Try
                If Not IsNothing(Me.dtgridList.DataSource) Then
                    If Me.dtgridList.DataSource.Rows.Count > 0 Then
                        intTransferID = Me.dtgridList.Item(Me.dtgridList.CurrentCell.RowNumber, 0)
                        rptReport.Load(Directory.GetCurrentDirectory().ToString() & "\Reports" & "\Treasury\rptTransfer.rpt")
                        rptReport.SetParameterValue("@Id", intTransferID)
                        For Each MyTable In rptReport.Database.Tables
                            myLogin = MyTable.LogOnInfo
                            myLogin.ConnectionInfo.Password = gstrDBPassword
                            myLogin.ConnectionInfo.UserID = gstrDBUser
                            'myLogin.ConnectionInfo.DatabaseName = gstrDBName 'Si se quiere colocar el nombre de la base de datos
                            'myLogin.ConnectionInfo.ServerName = gstrDBServerName  'Si se quiere colocar el nombre del servidor 
                            MyTable.ApplyLogOnInfo(myLogin)
                        Next
                        objfrmReportView = New frmReportView
                        objfrmReportView.Source = rptReport
                        objfrmReportView.Text = "Transferencia"
                        objfrmReportView.Show()
                    End If
                End If
            Catch ex As Exception
                MessageBox.Show(ex.Message, "Transferencias", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Try
        End Sub

        Private Sub cboSourceAccount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboSourceAccount.LostFocus
            'Me.Accountnumber = ReturnAccountNumber(Me.cboSourceAccount.Text)
            'Dim isBank As Integer
            'If Not VerifyIfClosedSourceAccount(isBank) Then
            '    If isBank = 0 Then
            '        MsgBox("¡Ya se realizó el cierre de caja de la cuenta Origen!")
            '    Else
            '        MsgBox("¡Ya se realizó el cierre contable!")
            '    End If
            'End If
        End Sub

        Private Sub cboDestinationAccount_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cboDestinationAccount.LostFocus
            Me.Accountnumber = ReturnAccountNumber(Me.cboDestinationAccount.Text)
            Dim isBank As Integer
            If Not VerifyIfClosedDestinationAccount(isBank) Then
                If isBank = 0 Then
                    MsgBox("¡Ya se realizó el cierre de caja de la cuenta Destino!")
                Else
                    MsgBox("¡Ya se realizó el cierre contable!")
                End If
            End If
        End Sub



        Private Sub GroupBox1_Enter(sender As System.Object, e As System.EventArgs) Handles GroupBox1.Enter

        End Sub

    End Class

End Namespace
